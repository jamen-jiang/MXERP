using System.Globalization;
using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.AuditLogs.Queries;
using MXERP.Application.PurchaseRequisitionOrders.Queries;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Companies;
using MXERP.Domain.Departments;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.PurchaseRequisitionOrders;
using MXERP.Domain.Spus;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Works;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.Exceptions;

namespace MXERP.Infrastructure.PurchaseRequisitionOrders;

/// <summary>
/// 申购单查询服务
/// </summary>
/// <remarks>
/// 对应 Java 侧 PurchaseRequisitionOrderQueryServiceImpl + PurchaseRequisitionOrderQueryMapper.xml。
/// 流水号(SerialNumber)与待出库批次数量(PendingLeaveStockQty)在 Java 里是相关子查询,
/// LINQ 无法翻译, 这里改在内存里补齐。
/// </remarks>
[Dependency(ServiceLifetime.Scoped)]
public sealed class PurchaseRequisitionOrderQueryService : IPurchaseRequisitionOrderQueryService
{
    private readonly IReadOnlyRepository<PurchaseRequisitionOrder> _purchaseRequisitionOrders;
    private readonly IReadOnlyRepository<PurchaseRequisitionOrderItem> _purchaseRequisitionOrderItems;
    private readonly IReadOnlyRepository<Department> _departments;
    private readonly IReadOnlyRepository<Company> _companies;
    private readonly IReadOnlyRepository<Spu> _spus;
    private readonly IReadOnlyRepository<Supplier> _suppliers;
    private readonly IReadOnlyRepository<LeaveStockBatch> _leaveStockBatches;
    private readonly IReadOnlyRepository<LeaveStockBatchItem> _leaveStockBatchItems;
    private readonly IReadOnlyRepository<Work> _works;
    private readonly IReadOnlyRepository<WorkLog> _workLogs;
    private readonly IAuditLogQueryService _auditLogQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="purchaseRequisitionOrders">申购单仓储</param>
    /// <param name="purchaseRequisitionOrderItems">申购单项仓储</param>
    /// <param name="departments">部门仓储</param>
    /// <param name="companies">公司仓储</param>
    /// <param name="spus">产品仓储</param>
    /// <param name="suppliers">供应商仓储</param>
    /// <param name="leaveStockBatches">出库批次仓储</param>
    /// <param name="leaveStockBatchItems">出库批次项仓储</param>
    /// <param name="works">工作流仓储</param>
    /// <param name="workLogs">工作流日志仓储</param>
    /// <param name="auditLogQueryService">审计日志查询服务</param>
    public PurchaseRequisitionOrderQueryService(
        IReadOnlyRepository<PurchaseRequisitionOrder> purchaseRequisitionOrders,
        IReadOnlyRepository<PurchaseRequisitionOrderItem> purchaseRequisitionOrderItems,
        IReadOnlyRepository<Department> departments,
        IReadOnlyRepository<Company> companies,
        IReadOnlyRepository<Spu> spus,
        IReadOnlyRepository<Supplier> suppliers,
        IReadOnlyRepository<LeaveStockBatch> leaveStockBatches,
        IReadOnlyRepository<LeaveStockBatchItem> leaveStockBatchItems,
        IReadOnlyRepository<Work> works,
        IReadOnlyRepository<WorkLog> workLogs,
        IAuditLogQueryService auditLogQueryService)
    {
        _purchaseRequisitionOrders = purchaseRequisitionOrders;
        _purchaseRequisitionOrderItems = purchaseRequisitionOrderItems;
        _departments = departments;
        _companies = companies;
        _spus = spus;
        _suppliers = suppliers;
        _leaveStockBatches = leaveStockBatches;
        _leaveStockBatchItems = leaveStockBatchItems;
        _works = works;
        _workLogs = workLogs;
        _auditLogQueryService = auditLogQueryService;
    }

    /// <inheritdoc />
    public async Task<PurchaseRequisitionOrderDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<PurchaseRequisitionOrder> queryable = await _purchaseRequisitionOrders.GetQueryableAsync();
        IQueryable<PurchaseRequisitionOrderJoinShape> joined = await ProjectAsync(queryable.Where(x => x.Id == id));

        PurchaseRequisitionOrderDto? dto = await joined
            .ProjectToType<PurchaseRequisitionOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is not null)
        {
            await FillDetailsAsync([dto], cancellationToken);
        }

        return dto;
    }

    /// <inheritdoc />
    public async Task<List<PurchaseRequisitionOrderDto>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default)
    {
        List<long> orderIds = ids.Distinct().ToList();
        if (orderIds.Count == 0)
        {
            return [];
        }

        IQueryable<PurchaseRequisitionOrder> queryable = await _purchaseRequisitionOrders.GetQueryableAsync();
        IQueryable<PurchaseRequisitionOrderJoinShape> joined = await ProjectAsync(queryable.Where(x => orderIds.Contains(x.Id)));

        List<PurchaseRequisitionOrderDto> list = await joined
            .ProjectToType<PurchaseRequisitionOrderDto>()
            .ToListAsync(cancellationToken);

        await FillDetailsAsync(list, cancellationToken);

        return list;
    }

    /// <inheritdoc />
    public async Task<List<PurchaseRequisitionOrderItemDto>> GetItemListAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<PurchaseRequisitionOrderItem> queryable = await _purchaseRequisitionOrderItems.GetQueryableAsync();
        IQueryable<PurchaseRequisitionOrderItemJoinShape> joined = await BuildItemQueryAsync(
            queryable.Where(x => x.PurchaseRequisitionOrderId == id));

        return await joined
            .ProjectToType<PurchaseRequisitionOrderItemDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<PurchaseRequisitionOrderDto>> GetPageAsync(
        GetPagePurchaseRequisitionOrdersQuery query,
        CancellationToken cancellationToken = default)
    {
        IQueryable<PurchaseRequisitionOrder> queryable = await _purchaseRequisitionOrders.GetQueryableAsync();

        queryable = queryable.WhereIf(!query.Number.IsNullOrWhiteSpace(), x => x.Number.Contains(query.Number!));
        queryable = queryable.WhereIf(query.DepartmentId is > 0, x => x.DepartmentId == query.DepartmentId!.Value);
        queryable = queryable.WhereIf(query.CompanyId is > 0, x => x.CompanyId == query.CompanyId!.Value);
        queryable = queryable.WhereIf(query.SpuId is > 0, x => x.PurchaseRequisitionOrderItems.Any(item => item.SpuId == query.SpuId!.Value));
        queryable = queryable.WhereIf(!query.CreatedByName.IsNullOrWhiteSpace(), x => x.Creator.Contains(query.CreatedByName!));
        queryable = queryable.WhereIf(query.CreatedOnStart is not null, x => x.CreationTime >= query.CreatedOnStart!.Value);
        queryable = queryable.WhereIf(query.CreatedOnEnd is not null, x => x.CreationTime <= query.CreatedOnEnd!.Value);

        if (!query.Status.IsNullOrWhiteSpace())
        {
            queryable = queryable.Where(x => x.Status == query.Status);
        }
        else
        {
            queryable = queryable.Where(x => x.Status != nameof(PurchaseRequisitionOrderStatusEnum.Canceled));
        }

        if (!query.SerialNumber.IsNullOrWhiteSpace())
        {
            queryable = await ApplySerialNumberFilterAsync(queryable, query.SerialNumber!, cancellationToken);
        }

        long totalCount = await queryable.LongCountAsync(cancellationToken);

        IQueryable<PurchaseRequisitionOrderJoinShape> joined = await ProjectAsync(queryable);
        List<PurchaseRequisitionOrderDto> list = await joined
            .OrderByDescending(x => x.PurchaseRequisitionOrder.CreationTime)
            .PageBy(query)
            .ProjectToType<PurchaseRequisitionOrderDto>()
            .ToListAsync(cancellationToken);

        await FillDetailsAsync(list, cancellationToken);

        return new PagedResultDto<PurchaseRequisitionOrderDto>(totalCount, list);
    }

    /// <summary>
    /// 按流水号过滤: 部门编码 + 年月 + 序号
    /// </summary>
    /// <param name="queryable">申购单查询</param>
    /// <param name="serialNumber">流水号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>过滤后的查询</returns>
    private async Task<IQueryable<PurchaseRequisitionOrder>> ApplySerialNumberFilterAsync(
        IQueryable<PurchaseRequisitionOrder> queryable,
        string serialNumber,
        CancellationToken cancellationToken)
    {
        SerialNumberParts parts = ParseSerialNumber(serialNumber);

        IQueryable<Department> departments = await _departments.GetQueryableAsync();
        List<long> departmentIds = await departments
            .Where(x => (x.NumberCode ?? string.Empty) == parts.DepartmentNumberCode)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        if (departmentIds.Count == 0)
        {
            return queryable.Where(x => false);
        }

        queryable = queryable.Where(x => departmentIds.Contains(x.DepartmentId));
        queryable = queryable.Where(x => x.CreationTime.Year == parts.Year && x.CreationTime.Month == parts.Month);

        // 序号: 同部门 + 同月内, 按单号排序后自身的位置(排除已取消)
        List<PurchaseRequisitionOrderSequenceRow> rows = await queryable
            .Where(x => x.Status != nameof(PurchaseRequisitionOrderStatusEnum.Canceled))
            .Select(x => new PurchaseRequisitionOrderSequenceRow { Id = x.Id, DepartmentId = x.DepartmentId, Number = x.Number })
            .ToListAsync(cancellationToken);

        Dictionary<long, List<PurchaseRequisitionOrderSequenceRow>> groups = rows
            .GroupBy(x => x.DepartmentId)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.Number, StringComparer.Ordinal).ToList());

        List<long> matchedIds = [];
        foreach (PurchaseRequisitionOrderSequenceRow row in rows)
        {
            List<PurchaseRequisitionOrderSequenceRow> group = groups[row.DepartmentId];
            int sequence = group.FindIndex(x => x.Id == row.Id) + 1;
            if (sequence == parts.Sequence)
            {
                matchedIds.Add(row.Id);
            }
        }

        return queryable.Where(x => matchedIds.Contains(x.Id));
    }

    /// <summary>
    /// 解析流水号: 与 Java 侧 PurchaseRequisitionOrderQueryServiceImpl.parseSerialNumber 一致(只有两段)
    /// </summary>
    /// <param name="serialNumber">流水号</param>
    /// <returns>解析结果</returns>
    private static SerialNumberParts ParseSerialNumber(string serialNumber)
    {
        try
        {
            string[] strs = serialNumber.Split('-');
            if (strs.Length != 2)
            {
                throw new UserFriendlyException("请输入正确的流水号,不支持模糊筛选!");
            }

            string departmentNumberCode = strs[0];
            string number = strs[1];

            string yyyyMM = "20" + number.Substring(0, 4);
            int year = int.Parse(yyyyMM.Substring(0, 4));
            int month = int.Parse(yyyyMM.Substring(4));
            int sequence = int.Parse(number.Substring(4));

            return new SerialNumberParts
            {
                DepartmentNumberCode = departmentNumberCode,
                Year = year,
                Month = month,
                Sequence = sequence,
            };
        }
        catch (BusinessException)
        {
            throw;
        }
        catch (Exception)
        {
            throw new UserFriendlyException("请输入正确的流水号,不支持模糊筛选!");
        }
    }

    /// <summary>
    /// 连表投影: 申购单 + 部门 + 公司
    /// </summary>
    /// <param name="queryable">申购单查询</param>
    /// <returns>连表查询</returns>
    private async Task<IQueryable<PurchaseRequisitionOrderJoinShape>> ProjectAsync(IQueryable<PurchaseRequisitionOrder> queryable)
    {
        IQueryable<Department> departments = await _departments.GetQueryableAsync();
        IQueryable<Company> companies = await _companies.GetQueryableAsync();

        return from purchaseRequisitionOrder in queryable
               join department in departments on purchaseRequisitionOrder.DepartmentId equals department.Id into departmentGroup
               from department in departmentGroup.DefaultIfEmpty()
               join company in companies on purchaseRequisitionOrder.CompanyId equals company.Id into companyGroup
               from company in companyGroup.DefaultIfEmpty()
               select new PurchaseRequisitionOrderJoinShape
               {
                   PurchaseRequisitionOrder = purchaseRequisitionOrder,
                   Department = department,
                   Company = company,
               };
    }

    /// <summary>
    /// 连表投影: 申购单项 + 产品 + 供应商 + 仓库 + 单位
    /// </summary>
    /// <param name="queryable">申购单项查询</param>
    /// <returns>连表查询</returns>
    private async Task<IQueryable<PurchaseRequisitionOrderItemJoinShape>> BuildItemQueryAsync(IQueryable<PurchaseRequisitionOrderItem> queryable)
    {
        IQueryable<Spu> spus = await _spus.GetQueryableAsync();
        IQueryable<Supplier> suppliers = await _suppliers.GetQueryableAsync();

        return from item in queryable
               join spu in spus on item.SpuId equals spu.Id into spuGroup
               from spu in spuGroup.DefaultIfEmpty()
               join supplier in suppliers on (spu == null ? 0L : spu.SupplierId) equals supplier.Id into supplierGroup
               from supplier in supplierGroup.DefaultIfEmpty()
               orderby item.Id
               select new PurchaseRequisitionOrderItemJoinShape
               {
                   Item = item,
                   Spu = spu,
                   Supplier = supplier,
               };
    }

    /// <summary>
    /// 回填明细: 申购单项 + 流水号 + 待出库批次数量 + 工作流 + 审计日志
    /// </summary>
    /// <param name="list">申购单列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillDetailsAsync(List<PurchaseRequisitionOrderDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> orderIds = list.Select(x => x.Id).ToList();

        IQueryable<PurchaseRequisitionOrderItem> itemQueryable = await _purchaseRequisitionOrderItems.GetQueryableAsync();
        IQueryable<PurchaseRequisitionOrderItemJoinShape> joinedItems = await BuildItemQueryAsync(
            itemQueryable.Where(x => x.PurchaseRequisitionOrderId != null && orderIds.Contains(x.PurchaseRequisitionOrderId.Value)));

        List<PurchaseRequisitionOrderItemDto> items = await joinedItems
            .ProjectToType<PurchaseRequisitionOrderItemDto>()
            .ToListAsync(cancellationToken);

        ILookup<long, PurchaseRequisitionOrderItemDto> itemLookup = items.ToLookup(x => x.PurchaseRequisitionOrderId);

        Dictionary<long, double> pendingLeaveStockQty = await GetPendingLeaveStockQtyAsync(orderIds, cancellationToken);
        Dictionary<long, PurchaseRequisitionOrderWorkDto> works = await GetWorksAsync(orderIds, cancellationToken);

        await FillSerialNumbersAsync(list, cancellationToken);

        foreach (PurchaseRequisitionOrderDto dto in list)
        {
            dto.PurchaseRequisitionOrderItems = itemLookup[dto.Id].ToList();
            dto.PendingLeaveStockQty = pendingLeaveStockQty.TryGetValue(dto.Id, out double qty) ? qty : 0d;
            dto.Work = works.TryGetValue(dto.Id, out PurchaseRequisitionOrderWorkDto? work) ? work : null;
            dto.AuditLogs = await _auditLogQueryService.GetListByAggregateAsync(nameof(PurchaseRequisitionOrder), dto.Id, cancellationToken);
        }
    }

    /// <summary>
    /// 统计待出库批次数量: 状态为待出库的出库批次项数量合计
    /// </summary>
    /// <param name="orderIds">申购单Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>申购单Id → 数量</returns>
    private async Task<Dictionary<long, double>> GetPendingLeaveStockQtyAsync(List<long> orderIds, CancellationToken cancellationToken)
    {
        IQueryable<LeaveStockBatch> batchQueryable = await _leaveStockBatches.GetQueryableAsync();
        List<BatchRelationRow> batches = await batchQueryable
            .Where(x => x.RelationType == nameof(BusinessOrderTypeEnum.PurchaseRequisitionOrder)
                && orderIds.Contains(x.RelationId)
                && x.Status == nameof(LeaveStockBatchStatusEnum.Pending))
            .Select(x => new BatchRelationRow { Id = x.Id, RelationId = x.RelationId })
            .ToListAsync(cancellationToken);

        if (batches.Count == 0)
        {
            return [];
        }

        List<long> batchIds = batches.Select(x => x.Id).ToList();

        IQueryable<LeaveStockBatchItem> itemQueryable = await _leaveStockBatchItems.GetQueryableAsync();
        List<BatchQtyRow> batchQtys = await itemQueryable
            .Where(x => x.LeaveStockBatchId != null && batchIds.Contains(x.LeaveStockBatchId.Value))
            .GroupBy(x => x.LeaveStockBatchId!.Value)
            .Select(g => new BatchQtyRow { BatchId = g.Key, Qty = g.Sum(x => x.Qty) })
            .ToListAsync(cancellationToken);

        Dictionary<long, double> batchQtyLookup = batchQtys.ToDictionary(x => x.BatchId, x => x.Qty);

        Dictionary<long, double> result = [];
        foreach (BatchRelationRow batch in batches)
        {
            double qty = batchQtyLookup.TryGetValue(batch.Id, out double value) ? value : 0d;
            result[batch.RelationId] = result.TryGetValue(batch.RelationId, out double current) ? current + qty : qty;
        }

        return result;
    }

    /// <summary>
    /// 查询工作流与任务日志
    /// </summary>
    /// <param name="orderIds">申购单Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>申购单Id → 工作流</returns>
    private async Task<Dictionary<long, PurchaseRequisitionOrderWorkDto>> GetWorksAsync(List<long> orderIds, CancellationToken cancellationToken)
    {
        IQueryable<Work> workQueryable = await _works.GetQueryableAsync();
        List<Work> works = await workQueryable
            .Where(x => x.BusinessType == nameof(BusinessOrderTypeEnum.PurchaseRequisitionOrder) && orderIds.Contains(x.BusinessId))
            .ToListAsync(cancellationToken);

        if (works.Count == 0)
        {
            return [];
        }

        List<long> workIds = works.Select(x => x.Id).ToList();

        IQueryable<WorkLog> workLogQueryable = await _workLogs.GetQueryableAsync();
        List<WorkLog> workLogs = await workLogQueryable
            .Where(x => x.WorkId != null && workIds.Contains(x.WorkId.Value))
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);

        ILookup<long, WorkLog> workLogLookup = workLogs.ToLookup(x => x.WorkId!.Value);

        Dictionary<long, PurchaseRequisitionOrderWorkDto> result = [];
        foreach (Work work in works)
        {
            result[work.BusinessId] = new PurchaseRequisitionOrderWorkDto
            {
                Id = work.Id,
                WorkflowId = work.WorkflowId,
                Name = work.Name,
                BusinessType = work.BusinessType,
                BusinessId = work.BusinessId,
                BusinessNumber = work.BusinessNumber,
                CurrentTask = work.CurrentTask,
                CurrentTaskAssigner = work.CurrentTaskAssigner,
                Status = work.Status,
                FinishedTime = work.FinishedTime,
                WorkLogs = workLogLookup[work.Id]
                    .Select(log => new PurchaseRequisitionOrderWorkLogDto
                    {
                        Id = log.Id,
                        WorkId = log.WorkId,
                        TaskName = log.TaskName,
                        HandlerId = log.HandlerId,
                        Handler = log.Handler,
                        Status = log.Status,
                        Remark = log.Remark,
                        HandledTime = log.HandledTime,
                    })
                    .ToList(),
            };
        }

        return result;
    }

    /// <summary>
    /// 回填流水号: 部门编码 + 年月 + 序号
    /// </summary>
    /// <param name="list">申购单列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillSerialNumbersAsync(List<PurchaseRequisitionOrderDto> list, CancellationToken cancellationToken)
    {
        List<long> departmentIds = list.Select(x => x.DepartmentId).Distinct().ToList();

        IQueryable<Department> departmentQueryable = await _departments.GetQueryableAsync();
        Dictionary<long, string> numberCodes = await departmentQueryable
            .Where(x => departmentIds.Contains(x.Id))
            .Select(x => new { x.Id, x.NumberCode })
            .ToDictionaryAsync(x => x.Id, x => x.NumberCode ?? string.Empty, cancellationToken);

        IQueryable<PurchaseRequisitionOrder> queryable = await _purchaseRequisitionOrders.GetQueryableAsync();

        List<PurchaseRequisitionOrderSequenceRow> rows = await queryable
            .Where(x => departmentIds.Contains(x.DepartmentId) && x.Status != nameof(PurchaseRequisitionOrderStatusEnum.Canceled))
            .Select(x => new PurchaseRequisitionOrderSequenceRow
            {
                Id = x.Id,
                DepartmentId = x.DepartmentId,
                Number = x.Number,
                Year = x.CreationTime.Year,
                Month = x.CreationTime.Month,
            })
            .ToListAsync(cancellationToken);

        Dictionary<(long, int, int), List<PurchaseRequisitionOrderSequenceRow>> groups = rows
            .GroupBy(x => (x.DepartmentId, x.Year, x.Month))
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.Number, StringComparer.Ordinal).ToList());

        foreach (PurchaseRequisitionOrderDto dto in list)
        {
            string numberCode = numberCodes.TryGetValue(dto.DepartmentId, out string? code) ? code : string.Empty;
            string datePart = dto.CreationTime.ToString("yyMM", CultureInfo.InvariantCulture);

            int sequence = 1;
            if (groups.TryGetValue((dto.DepartmentId, dto.CreationTime.Year, dto.CreationTime.Month), out List<PurchaseRequisitionOrderSequenceRow>? group))
            {
                int index = group.FindIndex(x => x.Id == dto.Id);
                sequence = index < 0 ? group.Count + 1 : index + 1;
            }

            string sequencePart = sequence.ToString(CultureInfo.InvariantCulture).PadLeft(3, '0');
            if (sequencePart.Length > 3)
            {
                sequencePart = sequencePart[^3..];
            }

            dto.SerialNumber = numberCode + "-" + datePart + sequencePart;
        }
    }

    /// <summary>
    /// 流水号解析结果
    /// </summary>
    private sealed class SerialNumberParts
    {
        /// <summary>
        /// 部门编码
        /// </summary>
        public string DepartmentNumberCode { get; set; } = string.Empty;

        /// <summary>
        /// 年
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// 月
        /// </summary>
        public int Month { get; set; }

        /// <summary>
        /// 序号
        /// </summary>
        public int Sequence { get; set; }
    }

    /// <summary>
    /// 申购单序号行
    /// </summary>
    private sealed class PurchaseRequisitionOrderSequenceRow
    {
        /// <summary>
        /// 申购单Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 部门Id
        /// </summary>
        public long DepartmentId { get; set; }

        /// <summary>
        /// 单号
        /// </summary>
        public string Number { get; set; } = string.Empty;

        /// <summary>
        /// 年
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// 月
        /// </summary>
        public int Month { get; set; }
    }

    /// <summary>
    /// 出库批次关联行
    /// </summary>
    private sealed class BatchRelationRow
    {
        /// <summary>
        /// 出库批次Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 关联业务Id
        /// </summary>
        public long RelationId { get; set; }
    }

    /// <summary>
    /// 出库批次数量行
    /// </summary>
    private sealed class BatchQtyRow
    {
        /// <summary>
        /// 出库批次Id
        /// </summary>
        public long BatchId { get; set; }

        /// <summary>
        /// 数量合计
        /// </summary>
        public double Qty { get; set; }
    }
}
