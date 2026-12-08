using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.AuditLogs.Queries;
using MXERP.Application.EnterStockOrders.Queries;
using MXERP.Domain.EnterStockOrders;
using MXERP.Domain.Spus;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Warehouses;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.EnterStockOrders;

/// <summary>
/// 入库单查询服务实现: 对应 Java 侧 EnterStockOrderQueryServiceImpl + 两个 Mapper
/// </summary>
/// <remarks>
/// 主体不摊平维表, 直接投影; 入库单项左连产品/供应商/仓库, 走
/// <see cref="MXERP.Application.EnterStockOrders.EnterStockOrderMappingProfile"/>。
/// <para>Java 的 SkuItems 是 STRING_AGG(CONCAT(spu.Code,'|',w.Code), ' , ') over DISTINCT(SpuId, WarehouseId),
/// RelationNumber 是 STRING_AGG(DISTINCT 关联号, ' , '); 这里用同一次项查询的结果在内存里拼出同样的串。</para>
/// </remarks>
[ScopedService]
public sealed class EnterStockOrderQueryService : IEnterStockOrderQueryService
{
    private readonly MXERPReadOnlyDbContext _context;
    private readonly IAuditLogQueryService _auditLogQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="auditLogQueryService">审计日志查询服务</param>
    /// <param name="context">只读数据库上下文</param>
    public EnterStockOrderQueryService(
        MXERPReadOnlyDbContext context,
        IAuditLogQueryService auditLogQueryService)
    {
        _context = context;
        _auditLogQueryService = auditLogQueryService;
    }

    /// <inheritdoc />
    public async Task<EnterStockOrderDto?> GetByIdOrNumberAsync(long? id, string? number, CancellationToken cancellationToken = default)
    {
        IQueryable<EnterStockOrder> queryable = _context.EnterStockOrder;

        // 与 Java 的 choose 一致: 两个都传时命中任一即可, 都没传时返回空
        if (id is > 0 && !number.IsNullOrWhiteSpace())
        {
            queryable = queryable.Where(x => x.Id == id!.Value || x.Number == number);
        }
        else if (id is > 0)
        {
            queryable = queryable.Where(x => x.Id == id!.Value);
        }
        else if (!number.IsNullOrWhiteSpace())
        {
            queryable = queryable.Where(x => x.Number == number);
        }
        else
        {
            return null;
        }

        EnterStockOrderDto? dto = await queryable
            .ProjectToType<EnterStockOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
        {
            return null;
        }

        await FillDetailsAsync([dto], cancellationToken);

        return dto;
    }

    /// <inheritdoc />
    public async Task<List<EnterStockOrderDto>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default)
    {
        List<long> idList = ids?.ToList() ?? [];
        if (idList.Count == 0)
        {
            return [];
        }

        List<EnterStockOrderDto> list = await _context.EnterStockOrder
            .Where(x => idList.Contains(x.Id))
            .OrderByDescending(x => x.CreationTime)
            .ProjectToType<EnterStockOrderDto>()
            .ToListAsync(cancellationToken);

        await FillDetailsAsync(list, cancellationToken);

        return list;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<EnterStockOrderDto>> GetPageAsync(GetPageEnterStockOrdersQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<EnterStockOrder> queryable = _context.EnterStockOrder;

        // 供应商过滤要借产品表: 先把该供应商的产品Id捞出来, 再用 IN 过滤, 与 Java 的 EXISTS + JOIN 等价
        List<long> matchedSpuIds = [];
        if (query.SupplierId is > 0)
        {
            IQueryable<Spu> spus = _context.Spu;
            matchedSpuIds = await spus
                .Where(x => x.SupplierId == query.SupplierId!.Value)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);
        }

        queryable = queryable
            .WhereIf(!query.ProductType.IsNullOrWhiteSpace(), x => x.ProductType == query.ProductType)
            .WhereIf(!query.Number.IsNullOrWhiteSpace(), x => x.Number.Contains(query.Number!))
            .WhereIf(!query.RelationType.IsNullOrWhiteSpace(), x => x.RelationType == query.RelationType)
            .WhereIf(!query.RelationNumber.IsNullOrWhiteSpace(), x => x.EnterStockOrderItems.Any(item => item.EnterStockOrderRelations.Any(relation => relation.RelationNumber == query.RelationNumber)))
            .WhereIf(!query.BusinessType.IsNullOrWhiteSpace(), x => x.BusinessType == query.BusinessType)
            .WhereIf(!query.CreatedByName.IsNullOrWhiteSpace(), x => x.Creator.Contains(query.CreatedByName!))
            .WhereIf(query.CreatedOnStart is not null, x => x.CreationTime >= query.CreatedOnStart!.Value)
            .WhereIf(query.CreatedOnEnd is not null, x => x.CreationTime <= query.CreatedOnEnd!.Value)
            .WhereIf(!query.Status.IsNullOrWhiteSpace(), x => x.Status == query.Status)
            // Java 用 choose: 传了 status 就等值, 没传就排除 Canceled
            .WhereIf(query.Status.IsNullOrWhiteSpace(), x => x.Status != nameof(EnterStockOrderStatusEnum.Canceled))
            .WhereIf(query.SpuId is > 0, x => x.EnterStockOrderItems.Any(item => item.SpuId == query.SpuId!.Value))
            .WhereIf(query.WarehouseId is > 0, x => x.EnterStockOrderItems.Any(item => item.WarehouseId == query.WarehouseId!.Value))
            .WhereIf(query.SupplierId is > 0, x => x.EnterStockOrderItems.Any(item => matchedSpuIds.Contains(item.SpuId)));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<EnterStockOrderDto> list = await queryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ProjectToType<EnterStockOrderDto>()
            .ToListAsync(cancellationToken);

        await FillDetailsAsync(list, cancellationToken);

        return new PagedResultDto<EnterStockOrderDto>(totalCount, list);
    }

    /// <inheritdoc />
    public async Task<List<EnterStockOrderItemDto>> GetItemListAsync(long enterStockOrderId, CancellationToken cancellationToken = default)
    {
        IQueryable<EnterStockOrderItem> items = _context.EnterStockOrderItem;

        return await (await BuildItemQueryAsync(items.Where(x => x.EnterStockOrderId == enterStockOrderId)))
            .ProjectToType<EnterStockOrderItemDto>()
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 回填产品列表串、关联号串、产品明细与审计日志
    /// </summary>
    /// <param name="list">入库单列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillDetailsAsync(List<EnterStockOrderDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> ids = list.Select(x => x.Id).ToList();

        IQueryable<EnterStockOrderItem> items = _context.EnterStockOrderItem
            .Where(x => x.EnterStockOrderId.HasValue && ids.Contains(x.EnterStockOrderId.Value));

        List<EnterStockOrderItemDto> itemList = await (await BuildItemQueryAsync(items))
            .ProjectToType<EnterStockOrderItemDto>()
            .ToListAsync(cancellationToken);

        ILookup<long, EnterStockOrderItemDto> lookup = itemList.ToLookup(x => x.EnterStockOrderId);

        // 关联号: 与 Java 的 STRING_AGG(DISTINCT RelationNumber) 一致, 逐单去重拼接
        ILookup<long, string> relationNumbers = await BuildRelationNumberLookupAsync(ids, cancellationToken);

        foreach (EnterStockOrderDto dto in list)
        {
            List<EnterStockOrderItemDto> skuInfos = lookup[dto.Id].ToList();
            dto.SkuInfos = skuInfos;

            // 与 Java 的 STRING_AGG 一致: 先按 (产品, 仓库) 去重, 再用 " , " 连接, 任一代码为空的不参与
            dto.SkuItems = string.Join(
                " , ",
                skuInfos
                    .Where(x => x.SpuCode is not null && x.WarehouseCode is not null)
                    .Select(x => new { x.SpuId, x.WarehouseId, x.SpuCode, x.WarehouseCode })
                    .Distinct()
                    .Select(x => x.SpuCode + "|" + x.WarehouseCode));

            List<string> numbers = relationNumbers[dto.Id].ToList();
            dto.RelationNumber = numbers.Count == 0 ? null : string.Join(" , ", numbers);
        }

        // 审计日志: 逐单查询, 与 Java 的嵌套 select 等价
        foreach (EnterStockOrderDto dto in list)
        {
            dto.AuditLogs = await _auditLogQueryService.GetListByAggregateAsync(
                nameof(EnterStockOrder),
                dto.Id,
                cancellationToken);
        }
    }

    /// <summary>
    /// 按入库单Id汇总关联号(去重)
    /// </summary>
    /// <param name="ids">入库单Id列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>入库单Id → 关联号集合</returns>
    private async Task<ILookup<long, string>> BuildRelationNumberLookupAsync(List<long> ids, CancellationToken cancellationToken)
    {
        IQueryable<EnterStockOrderItem> items = _context.EnterStockOrderItem
            .Where(x => x.EnterStockOrderId.HasValue && ids.Contains(x.EnterStockOrderId.Value));

        IQueryable<EnterStockOrderRelation> relations = _context.EnterStockOrderRelation;

        List<RelationNumberRow> rows = await (
            from item in items
            join relation in relations on item.Id equals relation.EnterStockOrderItemId
            where !string.IsNullOrEmpty(relation.RelationNumber)
            select new RelationNumberRow
            {
                EnterStockOrderId = item.EnterStockOrderId!.Value,
                RelationNumber = relation.RelationNumber,
            }).ToListAsync(cancellationToken);

        return rows
            .DistinctBy(x => (x.EnterStockOrderId, x.RelationNumber))
            .ToLookup(x => x.EnterStockOrderId, x => x.RelationNumber);
    }

    /// <summary>
    /// 入库单项中间形状: 左连接产品/供应商/仓库, 与 Java 的 From 片段一致
    /// </summary>
    /// <param name="queryable">入库单项查询</param>
    /// <returns>连接后的查询</returns>
    private async Task<IQueryable<EnterStockOrderItemJoinShape>> BuildItemQueryAsync(IQueryable<EnterStockOrderItem> queryable)
    {
        IQueryable<Spu> spus = _context.Spu;
        IQueryable<Supplier> suppliers = _context.Supplier;
        IQueryable<Warehouse> warehouses = _context.Warehouse;

        return from item in queryable
               join spu in spus on item.SpuId equals spu.Id into spuGroup
               from spu in spuGroup.DefaultIfEmpty()
               join supplier in suppliers on (spu == null ? 0L : spu.SupplierId) equals supplier.Id into supplierGroup
               from supplier in supplierGroup.DefaultIfEmpty()
               join warehouse in warehouses on item.WarehouseId equals warehouse.Id into warehouseGroup
               from warehouse in warehouseGroup.DefaultIfEmpty()
               orderby item.Id
               select new EnterStockOrderItemJoinShape
               {
                   Item = item,
                   Spu = spu,
                   Supplier = supplier,
                   Warehouse = warehouse,
               };
    }

    /// <summary>
    /// 关联号查询中间形状
    /// </summary>
    private sealed class RelationNumberRow
    {
        /// <summary>
        /// 入库单Id
        /// </summary>
        public long EnterStockOrderId { get; set; }

        /// <summary>
        /// 关联号
        /// </summary>
        public string RelationNumber { get; set; } = string.Empty;
    }
}