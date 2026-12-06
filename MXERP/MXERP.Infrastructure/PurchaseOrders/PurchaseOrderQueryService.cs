using System.Globalization;
using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.AuditLogs.Queries;
using MXERP.Application.PurchaseOrders.Queries;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Companies;
using MXERP.Domain.Positions;
using MXERP.Domain.PurchaseOrders;
using MXERP.Domain.Spus;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Units;
using MXERP.Domain.Warehouses;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.Exceptions;

namespace MXERP.Infrastructure.PurchaseOrders;

/// <summary>
/// 采购单查询服务: 对应 Java 侧 PurchaseOrderQueryServiceImpl + PurchaseOrderQueryMapper.xml
/// </summary>
/// <remarks>
/// 与 Java 的两处差异:
/// <para>1. 流水号里的序号在 Java 是相关子查询(<c>CurrentSeqExpr</c>), LINQ 无法翻译, 这里改成取同
/// 公司 + 同产品类型 + 同月的单号集合后在内存里算位置。</para>
/// <para>2. <c>SkuItems</c> / <c>RelationNumber</c> 在 Java 是 STRING_AGG 子查询, 这里同样在内存里拼。</para>
/// </remarks>
[Dependency(ServiceLifetime.Scoped)]
public sealed class PurchaseOrderQueryService : IPurchaseOrderQueryService
{
    private readonly IReadOnlyRepository<PurchaseOrder> _purchaseOrders;
    private readonly IReadOnlyRepository<PurchaseOrderItem> _purchaseOrderItems;
    private readonly IReadOnlyRepository<PurchaseOrderRelation> _purchaseOrderRelations;
    private readonly IReadOnlyRepository<Position> _positions;
    private readonly IReadOnlyRepository<Company> _companies;
    private readonly IReadOnlyRepository<Supplier> _suppliers;
    private readonly IReadOnlyRepository<Spu> _spus;
    private readonly IReadOnlyRepository<Warehouse> _warehouses;
    private readonly IReadOnlyRepository<Unit> _units;
    private readonly IAuditLogQueryService _auditLogQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="purchaseOrders">采购单仓储</param>
    /// <param name="purchaseOrderItems">采购单项仓储</param>
    /// <param name="purchaseOrderRelations">采购单关联仓储</param>
    /// <param name="positions">仓位仓储</param>
    /// <param name="companies">公司仓储</param>
    /// <param name="suppliers">供应商仓储</param>
    /// <param name="spus">产品仓储</param>
    /// <param name="warehouses">仓库仓储</param>
    /// <param name="units">单位仓储</param>
    /// <param name="auditLogQueryService">审计日志查询服务</param>
    public PurchaseOrderQueryService(
        IReadOnlyRepository<PurchaseOrder> purchaseOrders,
        IReadOnlyRepository<PurchaseOrderItem> purchaseOrderItems,
        IReadOnlyRepository<PurchaseOrderRelation> purchaseOrderRelations,
        IReadOnlyRepository<Position> positions,
        IReadOnlyRepository<Company> companies,
        IReadOnlyRepository<Supplier> suppliers,
        IReadOnlyRepository<Spu> spus,
        IReadOnlyRepository<Warehouse> warehouses,
        IReadOnlyRepository<Unit> units,
        IAuditLogQueryService auditLogQueryService)
    {
        _purchaseOrders = purchaseOrders;
        _purchaseOrderItems = purchaseOrderItems;
        _purchaseOrderRelations = purchaseOrderRelations;
        _positions = positions;
        _companies = companies;
        _suppliers = suppliers;
        _spus = spus;
        _warehouses = warehouses;
        _units = units;
        _auditLogQueryService = auditLogQueryService;
    }

    /// <inheritdoc />
    public async Task<PurchaseOrderDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<PurchaseOrder> queryable = await _purchaseOrders.GetQueryableAsync();
        IQueryable<PurchaseOrderJoinShape> joined = await ProjectAsync(queryable);

        PurchaseOrderDto? dto = await joined
            .Where(x => x.PurchaseOrder.Id == id)
            .ProjectToType<PurchaseOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
        {
            return null;
        }

        await FillDetailsAsync([dto], cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    public async Task<List<PurchaseOrderDto>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default)
    {
        List<long> idList = ids.Distinct().ToList();
        if (idList.Count == 0)
        {
            return [];
        }

        IQueryable<PurchaseOrder> queryable = await _purchaseOrders.GetQueryableAsync();
        IQueryable<PurchaseOrderJoinShape> joined = await ProjectAsync(queryable);

        List<PurchaseOrderDto> list = await joined
            .Where(x => idList.Contains(x.PurchaseOrder.Id))
            .OrderByDescending(x => x.PurchaseOrder.CreationTime)
            .ProjectToType<PurchaseOrderDto>()
            .ToListAsync(cancellationToken);

        await FillDetailsAsync(list, cancellationToken);
        return list;
    }

    /// <inheritdoc />
    public async Task<List<PurchaseOrderItemDto>> GetItemListAsync(long purchaseOrderId, CancellationToken cancellationToken = default)
    {
        IQueryable<PurchaseOrderItem> queryable = await _purchaseOrderItems.GetQueryableAsync();
        IQueryable<PurchaseOrderItemJoinShape> joined = await BuildItemQueryAsync(queryable);

        return await joined
            .Where(x => x.Item.PurchaseOrderId == purchaseOrderId)
            .OrderBy(x => x.Item.Id)
            .ProjectToType<PurchaseOrderItemDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<PurchaseOrderDto>> GetPageAsync(GetPagePurchaseOrdersQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<PurchaseOrder> queryable = await _purchaseOrders.GetQueryableAsync();

        queryable = queryable.WhereIf(!query.ProductType.IsNullOrWhiteSpace(), x => x.ProductType == query.ProductType);
        queryable = queryable.WhereIf(!query.Number.IsNullOrWhiteSpace(), x => x.Number.Contains(query.Number!));
        queryable = queryable.WhereIf(!query.RelationType.IsNullOrWhiteSpace(), x => x.RelationType == query.RelationType);
        queryable = queryable.WhereIf(!query.RelationNumber.IsNullOrWhiteSpace(),
            x => x.PurchaseOrderItems.Any(item => item.PurchaseOrderRelations.Any(relation => relation.RelationNumber == query.RelationNumber)));
        queryable = queryable.WhereIf(query.CompanyId is > 0, x => x.CompanyId == query.CompanyId!.Value);
        queryable = queryable.WhereIf(query.SupplierId is > 0, x => x.SupplierId == query.SupplierId!.Value);
        queryable = queryable.WhereIf(query.SpuId is > 0, x => x.PurchaseOrderItems.Any(item => item.SpuId == query.SpuId!.Value));
        queryable = queryable.WhereIf(query.WarehouseId is > 0, x => x.PurchaseOrderItems.Any(item => item.WarehouseId == query.WarehouseId!.Value));
        queryable = queryable.WhereIf(!query.CreatedByName.IsNullOrWhiteSpace(), x => x.Creator.Contains(query.CreatedByName!));
        queryable = queryable.WhereIf(query.CreatedOnStart is not null, x => x.CreationTime >= query.CreatedOnStart!.Value);
        queryable = queryable.WhereIf(query.CreatedOnEnd is not null, x => x.CreationTime <= query.CreatedOnEnd!.Value);
        queryable = queryable.WhereIf(!query.Status.IsNullOrWhiteSpace(), x => x.Status == query.Status);

        if (!query.SerialNumber.IsNullOrWhiteSpace())
        {
            queryable = await ApplySerialNumberFilterAsync(queryable, query.SerialNumber!, cancellationToken);
        }

        int totalCount = await queryable.CountAsync(cancellationToken);

        IQueryable<PurchaseOrderJoinShape> joined = await ProjectAsync(queryable);
        List<PurchaseOrderDto> list = await joined
            .OrderByDescending(x => x.PurchaseOrder.CreationTime)
            .PageBy(query)
            .ProjectToType<PurchaseOrderDto>()
            .ToListAsync(cancellationToken);

        await FillDetailsAsync(list, cancellationToken);
        return new PagedResultDto<PurchaseOrderDto>(totalCount, list);
    }

    /// <summary>
    /// 流水号过滤: 与 Java 侧 parseSerialNumber + SerialNumberExpr 一致
    /// </summary>
    /// <param name="queryable">采购单查询</param>
    /// <param name="serialNumber">流水号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>过滤后的查询</returns>
    private async Task<IQueryable<PurchaseOrder>> ApplySerialNumberFilterAsync(
        IQueryable<PurchaseOrder> queryable,
        string serialNumber,
        CancellationToken cancellationToken)
    {
        SerialNumberParts parts = ParseSerialNumber(serialNumber);

        IQueryable<Company> companies = await _companies.GetQueryableAsync();
        List<long> companyIds = await companies
            .Where(x => (x.NumberCode ?? string.Empty) == parts.CompanyNumberCode)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        if (companyIds.Count == 0)
        {
            return queryable.Where(x => false);
        }

        queryable = queryable.Where(x => companyIds.Contains(x.CompanyId));
        queryable = queryable.Where(x => x.CreationTime.Year == parts.Year && x.CreationTime.Month == parts.Month);

        if (!string.IsNullOrEmpty(parts.PositionCode))
        {
            IQueryable<Position> positions = await _positions.GetQueryableAsync();
            string positionCode = parts.PositionCode;
            queryable = queryable.Where(x => positions.Any(p => p.Id == x.PositionId
                && ((x.ProductType == nameof(ProductTypeEnum.EndProduct) && p.EndProductCode == positionCode)
                    || (x.ProductType == nameof(ProductTypeEnum.SemiProduct) && p.SemiProductCode == positionCode))));
        }

        // 序号: 同公司 + 同产品类型 + 同月内, 按单号排序后自身的位置(排除已取消)
        List<PurchaseOrderSequenceRow> rows = await queryable
            .Where(x => x.Status != nameof(PurchaseOrderStatusEnum.Canceled))
            .Select(x => new PurchaseOrderSequenceRow { Id = x.Id, CompanyId = x.CompanyId, ProductType = x.ProductType, Number = x.Number })
            .ToListAsync(cancellationToken);

        Dictionary<(long, string), List<PurchaseOrderSequenceRow>> groups = rows
            .GroupBy(x => (x.CompanyId, x.ProductType))
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.Number, StringComparer.Ordinal).ToList());

        List<long> matchedIds = [];
        foreach (PurchaseOrderSequenceRow row in rows)
        {
            List<PurchaseOrderSequenceRow> group = groups[(row.CompanyId, row.ProductType)];
            int sequence = group.FindIndex(x => x.Id == row.Id) + 1;
            if (sequence == parts.Sequence)
            {
                matchedIds.Add(row.Id);
            }
        }

        return queryable.Where(x => matchedIds.Contains(x.Id));
    }

    /// <summary>
    /// 解析流水号: 与 Java 侧 PurchaseOrderQueryServiceImpl.parseSerialNumber 一致
    /// </summary>
    /// <param name="serialNumber">流水号</param>
    /// <returns>解析结果</returns>
    private static SerialNumberParts ParseSerialNumber(string serialNumber)
    {
        try
        {
            string[] strs = serialNumber.Split('-');
            string companyNumberCode;
            string? positionCode = null;
            string number;

            if (strs.Length == 3)
            {
                companyNumberCode = strs[0];
                positionCode = strs[1];
                number = strs[2];
            }
            else if (strs.Length == 2)
            {
                companyNumberCode = strs[0];
                number = strs[1];
            }
            else
            {
                throw new UserFriendlyException("请输入正确的流水号,不支持模糊筛选!");
            }

            string yyyyMM = "20" + number.Substring(0, 4);
            int year = int.Parse(yyyyMM.Substring(0, 4));
            int month = int.Parse(yyyyMM.Substring(4));
            int sequence = int.Parse(number.Substring(4));

            return new SerialNumberParts
            {
                CompanyNumberCode = companyNumberCode,
                PositionCode = positionCode,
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
    /// 连表投影: 采购单 + 仓位 + 公司 + 供应商
    /// </summary>
    /// <param name="queryable">采购单查询</param>
    /// <returns>连表查询</returns>
    private async Task<IQueryable<PurchaseOrderJoinShape>> ProjectAsync(IQueryable<PurchaseOrder> queryable)
    {
        IQueryable<Position> positions = await _positions.GetQueryableAsync();
        IQueryable<Company> companies = await _companies.GetQueryableAsync();
        IQueryable<Supplier> suppliers = await _suppliers.GetQueryableAsync();

        return from purchaseOrder in queryable
               join position in positions on purchaseOrder.PositionId equals (long?)position.Id into positionGroup
               from position in positionGroup.DefaultIfEmpty()
               join company in companies on purchaseOrder.CompanyId equals company.Id into companyGroup
               from company in companyGroup.DefaultIfEmpty()
               join supplier in suppliers on purchaseOrder.SupplierId equals supplier.Id into supplierGroup
               from supplier in supplierGroup.DefaultIfEmpty()
               select new PurchaseOrderJoinShape
               {
                   PurchaseOrder = purchaseOrder,
                   Position = position,
                   Company = company,
                   Supplier = supplier,
               };
    }

    /// <summary>
    /// 产品项连表投影: 采购项 + 产品 + 供应商 + 仓库 + 单位
    /// </summary>
    /// <param name="queryable">采购项查询</param>
    /// <returns>连表查询</returns>
    private async Task<IQueryable<PurchaseOrderItemJoinShape>> BuildItemQueryAsync(IQueryable<PurchaseOrderItem> queryable)
    {
        IQueryable<Spu> spus = await _spus.GetQueryableAsync();
        IQueryable<Supplier> suppliers = await _suppliers.GetQueryableAsync();
        IQueryable<Warehouse> warehouses = await _warehouses.GetQueryableAsync();
        IQueryable<Unit> units = await _units.GetQueryableAsync();

        return from item in queryable
               join spu in spus on item.SpuId equals spu.Id into spuGroup
               from spu in spuGroup.DefaultIfEmpty()
               join supplier in suppliers on (spu == null ? 0L : spu.SupplierId) equals supplier.Id into supplierGroup
               from supplier in supplierGroup.DefaultIfEmpty()
               join warehouse in warehouses on item.WarehouseId equals warehouse.Id into warehouseGroup
               from warehouse in warehouseGroup.DefaultIfEmpty()
               join unit in units on (spu == null ? 0L : spu.UnitId) equals unit.Id into unitGroup
               from unit in unitGroup.DefaultIfEmpty()
               orderby item.Id
               select new PurchaseOrderItemJoinShape
               {
                   Item = item,
                   Spu = spu,
                   Supplier = supplier,
                   Warehouse = warehouse,
                   Unit = unit,
               };
    }

    /// <summary>
    /// 回填明细: 产品项 + 产品汇总 + 关联单号 + 流水号 + 审计日志
    /// </summary>
    /// <param name="list">采购单列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillDetailsAsync(List<PurchaseOrderDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> orderIds = list.Select(x => x.Id).ToList();

        IQueryable<PurchaseOrderItem> itemQueryable = await _purchaseOrderItems.GetQueryableAsync();
        IQueryable<PurchaseOrderItemJoinShape> joinedItems = await BuildItemQueryAsync(itemQueryable);
        List<PurchaseOrderItemDto> items = await joinedItems
            .Where(x => x.Item.PurchaseOrderId != null && orderIds.Contains(x.Item.PurchaseOrderId.Value))
            .ProjectToType<PurchaseOrderItemDto>()
            .ToListAsync(cancellationToken);

        ILookup<long, PurchaseOrderItemDto> itemLookup = items.ToLookup(x => x.PurchaseOrderId);

        List<long> itemIds = items.Select(x => x.Id).ToList();
        List<RelationRow> relationRows = [];
        if (itemIds.Count > 0)
        {
            IQueryable<PurchaseOrderRelation> relationQueryable = await _purchaseOrderRelations.GetQueryableAsync();
            relationRows = await relationQueryable
                .Where(x => x.PurchaseOrderItemId != null && itemIds.Contains(x.PurchaseOrderItemId.Value))
                .Select(x => new RelationRow { PurchaseOrderItemId = x.PurchaseOrderItemId!.Value, RelationNumber = x.RelationNumber })
                .ToListAsync(cancellationToken);
        }

        ILookup<long, string> relationLookup = relationRows.ToLookup(x => x.PurchaseOrderItemId, x => x.RelationNumber);

        await FillSerialNumbersAsync(list, cancellationToken);

        foreach (PurchaseOrderDto dto in list)
        {
            List<PurchaseOrderItemDto> orderItems = itemLookup[dto.Id].ToList();
            dto.SkuInfos = orderItems;

            dto.SkuItems = string.Join(" , ", orderItems
                .Where(x => x.SpuCode is not null && x.WarehouseCode is not null)
                .Select(x => new { x.SpuId, x.WarehouseId, x.SpuCode, x.WarehouseCode })
                .Distinct()
                .Select(x => x.SpuCode + "|" + x.WarehouseCode));

            List<string> relationNumbers = orderItems
                .SelectMany(x => relationLookup[x.Id])
                .Distinct()
                .ToList();
            dto.RelationNumber = relationNumbers.Count == 0 ? null : string.Join(" , ", relationNumbers);

            dto.AuditLogs = await _auditLogQueryService.GetListByAggregateAsync(nameof(PurchaseOrder), dto.Id, cancellationToken);
        }
    }

    /// <summary>
    /// 回填流水号: 公司编码 + 仓位代码 + 年月 + 序号
    /// </summary>
    /// <param name="list">采购单列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillSerialNumbersAsync(List<PurchaseOrderDto> list, CancellationToken cancellationToken)
    {
        List<long> companyIds = list.Select(x => x.CompanyId).Distinct().ToList();

        IQueryable<Company> companyQueryable = await _companies.GetQueryableAsync();
        Dictionary<long, string> numberCodes = await companyQueryable
            .Where(x => companyIds.Contains(x.Id))
            .Select(x => new { x.Id, x.NumberCode })
            .ToDictionaryAsync(x => x.Id, x => x.NumberCode ?? string.Empty, cancellationToken);

        IQueryable<PurchaseOrder> queryable = await _purchaseOrders.GetQueryableAsync();

        List<PurchaseOrderSequenceRow> rows = await queryable
            .Where(x => companyIds.Contains(x.CompanyId) && x.Status != nameof(PurchaseOrderStatusEnum.Canceled))
            .Select(x => new PurchaseOrderSequenceRow { Id = x.Id, CompanyId = x.CompanyId, ProductType = x.ProductType, Number = x.Number, Year = x.CreationTime.Year, Month = x.CreationTime.Month })
            .ToListAsync(cancellationToken);

        Dictionary<(long, string, int, int), List<PurchaseOrderSequenceRow>> groups = rows
            .GroupBy(x => (x.CompanyId, x.ProductType, x.Year, x.Month))
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.Number, StringComparer.Ordinal).ToList());

        foreach (PurchaseOrderDto dto in list)
        {
            string numberCode = numberCodes.TryGetValue(dto.CompanyId, out string? code) ? code : string.Empty;
            string positionCode = dto.PositionCode ?? string.Empty;
            string datePart = dto.CreationTime.ToString("yyMM", CultureInfo.InvariantCulture);

            int sequence = 1;
            if (groups.TryGetValue((dto.CompanyId, dto.ProductType, dto.CreationTime.Year, dto.CreationTime.Month), out List<PurchaseOrderSequenceRow>? group))
            {
                int index = group.FindIndex(x => x.Id == dto.Id);
                sequence = index < 0 ? group.Count + 1 : index + 1;
            }

            string sequencePart = sequence.ToString(CultureInfo.InvariantCulture).PadLeft(3, '0');
            if (sequencePart.Length > 3)
            {
                sequencePart = sequencePart[^3..];
            }

            dto.SerialNumber = numberCode + "-" + (positionCode.Length == 0 ? string.Empty : positionCode + "-") + datePart + sequencePart;
        }
    }

    /// <summary>
    /// 流水号解析结果
    /// </summary>
    private sealed class SerialNumberParts
    {
        /// <summary>
        /// 公司编码
        /// </summary>
        public string CompanyNumberCode { get; set; } = string.Empty;

        /// <summary>
        /// 仓位代码(可空)
        /// </summary>
        public string? PositionCode { get; set; }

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
    /// 采购单序号行
    /// </summary>
    private sealed class PurchaseOrderSequenceRow
    {
        /// <summary>
        /// 采购单Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 公司Id
        /// </summary>
        public long CompanyId { get; set; }

        /// <summary>
        /// 产品类型
        /// </summary>
        public string ProductType { get; set; } = string.Empty;

        /// <summary>
        /// 单号
        /// </summary>
        public string Number { get; set; } = string.Empty;

        /// <summary>
        /// 创建年
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// 创建月
        /// </summary>
        public int Month { get; set; }
    }

    /// <summary>
    /// 关联单号行
    /// </summary>
    private sealed class RelationRow
    {
        /// <summary>
        /// 采购单项Id
        /// </summary>
        public long PurchaseOrderItemId { get; set; }

        /// <summary>
        /// 关联单号
        /// </summary>
        public string RelationNumber { get; set; } = string.Empty;
    }
}
