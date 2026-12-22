using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.PurchaseRequisitionOrders.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Departments;
using MXERP.Domain.PurchaseRequisitionOrders;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.Exceptions;

namespace MXERP.Infrastructure.PurchaseRequisitionOrders;

/// <summary>
/// 申购单查询服务，统一从 <see cref="PurchaseRequisitionOrderSummary" /> 投影响应。
/// </summary>
/// <remarks>
/// 流水号筛选需要在同部门、同月的单号集合中计算序号位置，因此保留内存匹配。
/// </remarks>
[ScopedService]
public sealed class PurchaseRequisitionOrderQueryService : IPurchaseRequisitionOrderQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 分页列表投影：不加载申购项集合和审计日志，保留列表需要的工作流状态。
    /// </summary>
    private readonly TypeAdapterConfig _pageMapsterConfig = TypeAdapterConfig.GlobalSettings.Fork(
        fork =>
        {
            fork.ForType<PurchaseRequisitionOrderSummary, PurchaseRequisitionOrderDto>()
                .Ignore(dest => dest.PurchaseRequisitionOrderItems)
                .Ignore(dest => dest.AuditLogs);
        }
    );

    /// <summary>
    /// 构造器
    /// </summary>
    public PurchaseRequisitionOrderQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<PurchaseRequisitionOrderDto?> GetByIdOrNumberAsync(
        long? id,
        string? number,
        CancellationToken cancellationToken = default
    )
    {
        if (id is null && number.IsNullOrWhiteSpace())
        {
            return null;
        }
        IQueryable<PurchaseRequisitionOrderSummary> queryable =
            _context.PurchaseRequisitionOrderSummary;
        if (id is not null && !number.IsNullOrWhiteSpace())
        {
            queryable = queryable.Where(x =>
                x.PurchaseRequisitionOrder.Id == id.Value
                || x.PurchaseRequisitionOrder.Number == number
            );
        }
        else if (id is not null)
        {
            queryable = queryable.Where(x => x.PurchaseRequisitionOrder.Id == id.Value);
        }
        else
        {
            queryable = queryable.Where(x => x.PurchaseRequisitionOrder.Number == number);
        }

        return await queryable
            .ProjectToType<PurchaseRequisitionOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<PurchaseRequisitionOrderDto>> GetListByIdsAsync(
        IEnumerable<long> ids,
        CancellationToken cancellationToken = default
    )
    {
        List<long> idList = ids.Distinct().ToList();
        if (idList.Count == 0)
        {
            return [];
        }

        return await _context
            .PurchaseRequisitionOrderSummary.Where(x =>
                idList.Contains(x.PurchaseRequisitionOrder.Id)
            )
            .ProjectToType<PurchaseRequisitionOrderDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<PurchaseRequisitionOrderItemDto>> GetItemListAsync(
        long id,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .PurchaseRequisitionOrderItemSummary.Where(x =>
                x.PurchaseRequisitionOrderItem.PurchaseRequisitionOrderId == id
            )
            .OrderBy(x => x.PurchaseRequisitionOrderItem.Id)
            .ProjectToType<PurchaseRequisitionOrderItemDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<PurchaseRequisitionOrderDto>> GetPageAsync(
        GetPagePurchaseRequisitionOrdersQuery query,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<PurchaseRequisitionOrderSummary> queryable =
            _context.PurchaseRequisitionOrderSummary;

        queryable = queryable.WhereIf(
            !query.Number.IsNullOrWhiteSpace(),
            x => x.PurchaseRequisitionOrder.Number.Contains(query.Number!)
        );
        queryable = queryable.WhereIf(
            query.DepartmentId is > 0,
            x => x.PurchaseRequisitionOrder.DepartmentId == query.DepartmentId!.Value
        );
        queryable = queryable.WhereIf(
            query.CompanyId is > 0,
            x => x.PurchaseRequisitionOrder.CompanyId == query.CompanyId!.Value
        );
        queryable = queryable.WhereIf(
            query.SpuId is > 0,
            x =>
                x.PurchaseRequisitionOrder.PurchaseRequisitionOrderItems.Any(item =>
                    item.SpuId == query.SpuId!.Value
                )
        );
        queryable = queryable.WhereIf(
            !query.Creator.IsNullOrWhiteSpace(),
            x => x.PurchaseRequisitionOrder.Creator.Contains(query.Creator!)
        );
        queryable = queryable.WhereIf(
            query.CreationTimeStart is not null,
            x => x.PurchaseRequisitionOrder.CreationTime >= query.CreationTimeStart!.Value
        );
        queryable = queryable.WhereIf(
            query.CreationTimeEnd is not null,
            x => x.PurchaseRequisitionOrder.CreationTime <= query.CreationTimeEnd!.Value
        );

        queryable = !query.Status.IsNullOrWhiteSpace()
            ? queryable.Where(x => x.PurchaseRequisitionOrder.Status == query.Status)
            : queryable.Where(x =>
                x.PurchaseRequisitionOrder.Status
                != nameof(PurchaseRequisitionOrderStatusEnum.Canceled)
            );

        if (!query.SerialNumber.IsNullOrWhiteSpace())
        {
            queryable = await ApplySerialNumberFilterAsync(
                queryable,
                query.SerialNumber!,
                cancellationToken
            );
        }

        long totalCount = await queryable.LongCountAsync(cancellationToken);
        List<PurchaseRequisitionOrderDto> list = await queryable
            .OrderByDescending(x => x.PurchaseRequisitionOrder.CreationTime)
            .PageBy(query)
            .ProjectToType<PurchaseRequisitionOrderDto>(_pageMapsterConfig)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<PurchaseRequisitionOrderDto>(totalCount, list);
    }

    /// <summary>
    /// 按流水号中的部门、年月和序号筛选申购单。
    /// </summary>
    private async Task<IQueryable<PurchaseRequisitionOrderSummary>> ApplySerialNumberFilterAsync(
        IQueryable<PurchaseRequisitionOrderSummary> queryable,
        string serialNumber,
        CancellationToken cancellationToken
    )
    {
        SerialNumberParts parts = ParseSerialNumber(serialNumber);
        List<long> departmentIds = await _context
            .Department.Where(x => (x.NumberCode ?? string.Empty) == parts.DepartmentNumberCode)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        if (departmentIds.Count == 0)
        {
            return queryable.Where(x => false);
        }

        queryable = queryable
            .Where(x => departmentIds.Contains(x.PurchaseRequisitionOrder.DepartmentId))
            .Where(x =>
                x.PurchaseRequisitionOrder.CreationTime.Year == parts.Year
                && x.PurchaseRequisitionOrder.CreationTime.Month == parts.Month
            );

        List<PurchaseRequisitionOrderSequenceRow> rows = await queryable
            .Where(x =>
                x.PurchaseRequisitionOrder.Status
                != nameof(PurchaseRequisitionOrderStatusEnum.Canceled)
            )
            .Select(x => new PurchaseRequisitionOrderSequenceRow
            {
                Id = x.PurchaseRequisitionOrder.Id,
                DepartmentId = x.PurchaseRequisitionOrder.DepartmentId,
                Number = x.PurchaseRequisitionOrder.Number,
            })
            .ToListAsync(cancellationToken);

        Dictionary<long, List<PurchaseRequisitionOrderSequenceRow>> groups = rows.GroupBy(x =>
                x.DepartmentId
            )
            .ToDictionary(
                g => g.Key,
                g => g.OrderBy(x => x.Number, StringComparer.Ordinal).ToList()
            );

        List<long> matchedIds = [];
        foreach (PurchaseRequisitionOrderSequenceRow row in rows)
        {
            int sequence = groups[row.DepartmentId].FindIndex(x => x.Id == row.Id) + 1;
            if (sequence == parts.Sequence)
            {
                matchedIds.Add(row.Id);
            }
        }

        return queryable.Where(x => matchedIds.Contains(x.PurchaseRequisitionOrder.Id));
    }

    /// <summary>
    /// 解析流水号：部门数字编码 + 年月序号。
    /// </summary>
    private static SerialNumberParts ParseSerialNumber(string serialNumber)
    {
        try
        {
            string[] parts = serialNumber.Split('-');
            if (parts.Length != 2)
            {
                throw new UserFriendlyException("请输入正确的流水号,不支持模糊筛选!");
            }

            string number = parts[1];
            string yyyyMM = "20" + number.Substring(0, 4);

            return new SerialNumberParts
            {
                DepartmentNumberCode = parts[0],
                Year = int.Parse(yyyyMM.Substring(0, 4)),
                Month = int.Parse(yyyyMM.Substring(4)),
                Sequence = int.Parse(number.Substring(4)),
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
    /// 流水号解析结果。
    /// </summary>
    private sealed class SerialNumberParts
    {
        /// <summary>
        /// 部门编号代码
        /// </summary>
        public string DepartmentNumberCode { get; set; } = string.Empty;

        /// <summary>
        /// 年份
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// 月份
        /// </summary>
        public int Month { get; set; }

        /// <summary>
        /// 流水号
        /// </summary>
        public int Sequence { get; set; }
    }

    /// <summary>
    /// 申购单序号行。
    /// </summary>
    private sealed class PurchaseRequisitionOrderSequenceRow
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 部门Id
        /// </summary>
        public long DepartmentId { get; set; }

        /// <summary>
        /// 申购单号
        /// </summary>
        public string Number { get; set; } = string.Empty;
    }
}
