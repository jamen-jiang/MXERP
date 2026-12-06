using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.AuditLogs.Queries;
using MXERP.Application.InventoryOrders.Queries;
using MXERP.Domain.InventoryOrders;
using MXERP.Domain.Spus;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Warehouses;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.InventoryOrders;

/// <summary>
/// 盘点单查询服务实现: 对应 Java 侧 InventoryOrderQueryServiceImpl + 两个 Mapper
/// </summary>
/// <remarks>
/// 主体不摊平维表, 直接投影; 盘点单项左连产品/供应商/仓库, 走
/// <see cref="MXERP.Application.InventoryOrders.InventoryOrderMappingProfile"/>。
/// <para>Java 的 SkuItems 是 STRING_AGG(CONCAT(spu.Code,'|',w.Code), ' , ') over DISTINCT(SpuId, WarehouseId),
/// 这里用同一次项查询的结果在内存里拼出同样的串。</para>
/// </remarks>
[Dependency(ServiceLifetime.Scoped)]
public sealed class InventoryOrderQueryService : IInventoryOrderQueryService
{
    private readonly IReadOnlyRepository<InventoryOrder> _inventoryOrderRepository;
    private readonly IReadOnlyRepository<InventoryOrderItem> _inventoryOrderItemRepository;
    private readonly IReadOnlyRepository<Spu> _spuRepository;
    private readonly IReadOnlyRepository<Supplier> _supplierRepository;
    private readonly IReadOnlyRepository<Warehouse> _warehouseRepository;
    private readonly IAuditLogQueryService _auditLogQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="inventoryOrderRepository">盘点单仓储</param>
    /// <param name="inventoryOrderItemRepository">盘点单项仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="supplierRepository">供应商仓储</param>
    /// <param name="warehouseRepository">仓库仓储</param>
    /// <param name="auditLogQueryService">审计日志查询服务</param>
    public InventoryOrderQueryService(
        IReadOnlyRepository<InventoryOrder> inventoryOrderRepository,
        IReadOnlyRepository<InventoryOrderItem> inventoryOrderItemRepository,
        IReadOnlyRepository<Spu> spuRepository,
        IReadOnlyRepository<Supplier> supplierRepository,
        IReadOnlyRepository<Warehouse> warehouseRepository,
        IAuditLogQueryService auditLogQueryService)
    {
        _inventoryOrderRepository = inventoryOrderRepository;
        _inventoryOrderItemRepository = inventoryOrderItemRepository;
        _spuRepository = spuRepository;
        _supplierRepository = supplierRepository;
        _warehouseRepository = warehouseRepository;
        _auditLogQueryService = auditLogQueryService;
    }

    /// <inheritdoc />
    public async Task<InventoryOrderDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<InventoryOrder> queryable = await _inventoryOrderRepository.GetQueryableAsync();

        InventoryOrderDto? dto = await queryable
            .Where(x => x.Id == id)
            .ProjectToType<InventoryOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
        {
            return null;
        }

        await FillDetailsAsync([dto], cancellationToken);

        return dto;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<InventoryOrderDto>> GetPageAsync(GetPageInventoryOrdersQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<InventoryOrder> queryable = await _inventoryOrderRepository.GetQueryableAsync();

        // 供应商过滤要借产品表: 先把该供应商的产品Id捞出来, 再用 IN 过滤, 与 Java 的 EXISTS + JOIN 等价
        List<long> matchedSpuIds = [];
        if (query.SupplierId is > 0)
        {
            IQueryable<Spu> spus = await _spuRepository.GetQueryableAsync();
            matchedSpuIds = await spus
                .Where(x => x.SupplierId == query.SupplierId!.Value)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);
        }

        queryable = queryable
            .WhereIf(!query.ProductType.IsNullOrWhiteSpace(), x => x.ProductType == query.ProductType)
            .WhereIf(!query.Number.IsNullOrWhiteSpace(), x => x.Number.Contains(query.Number!))
            .WhereIf(!query.CreatedByName.IsNullOrWhiteSpace(), x => x.Creator.Contains(query.CreatedByName!))
            .WhereIf(query.CreatedOnStart is not null, x => x.CreationTime >= query.CreatedOnStart!.Value)
            .WhereIf(query.CreatedOnEnd is not null, x => x.CreationTime <= query.CreatedOnEnd!.Value)
            .WhereIf(!query.Status.IsNullOrWhiteSpace(), x => x.Status == query.Status)
            // Java 用 choose: 传了 status 就等值, 没传就排除 Canceled
            .WhereIf(query.Status.IsNullOrWhiteSpace(), x => x.Status != nameof(InventoryOrderStatusEnum.Canceled))
            .WhereIf(query.SpuId is > 0, x => x.InventoryOrderItems.Any(item => item.SpuId == query.SpuId!.Value))
            .WhereIf(query.WarehouseId is > 0, x => x.InventoryOrderItems.Any(item => item.WarehouseId == query.WarehouseId!.Value))
            .WhereIf(query.SupplierId is > 0, x => x.InventoryOrderItems.Any(item => matchedSpuIds.Contains(item.SpuId)));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<InventoryOrderDto> list = await queryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ProjectToType<InventoryOrderDto>()
            .ToListAsync(cancellationToken);

        await FillDetailsAsync(list, cancellationToken);

        return new PagedResultDto<InventoryOrderDto>(totalCount, list);
    }

    /// <inheritdoc />
    public async Task<List<InventoryOrderItemDto>> GetItemListAsync(long inventoryOrderId, CancellationToken cancellationToken = default)
    {
        IQueryable<InventoryOrderItem> items = await _inventoryOrderItemRepository.GetQueryableAsync();

        return await (await BuildItemQueryAsync(items.Where(x => x.InventoryOrderId == inventoryOrderId)))
            .ProjectToType<InventoryOrderItemDto>()
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 回填产品列表串、产品明细与审计日志
    /// </summary>
    /// <param name="list">盘点单列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillDetailsAsync(List<InventoryOrderDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> ids = list.Select(x => x.Id).ToList();

        IQueryable<InventoryOrderItem> items = (await _inventoryOrderItemRepository.GetQueryableAsync())
            .Where(x => x.InventoryOrderId.HasValue && ids.Contains(x.InventoryOrderId.Value));

        List<InventoryOrderItemDto> itemList = await (await BuildItemQueryAsync(items))
            .ProjectToType<InventoryOrderItemDto>()
            .ToListAsync(cancellationToken);

        ILookup<long, InventoryOrderItemDto> lookup = itemList.ToLookup(x => x.InventoryOrderId);

        foreach (InventoryOrderDto dto in list)
        {
            List<InventoryOrderItemDto> skuInfos = lookup[dto.Id].ToList();
            dto.SkuInfos = skuInfos;

            // 与 Java 的 STRING_AGG 一致: 先按 (产品, 仓库) 去重, 再用 " , " 连接, 任一代码为空的不参与
            dto.SkuItems = string.Join(
                " , ",
                skuInfos
                    .Where(x => x.SpuCode is not null && x.WarehouseCode is not null)
                    .Select(x => new { x.SpuId, x.WarehouseId, x.SpuCode, x.WarehouseCode })
                    .Distinct()
                    .Select(x => x.SpuCode + "|" + x.WarehouseCode));
        }

        // 审计日志: 逐单查询, 与 Java 的嵌套 select 等价
        foreach (InventoryOrderDto dto in list)
        {
            dto.AuditLogs = await _auditLogQueryService.GetListByAggregateAsync(
                nameof(InventoryOrder),
                dto.Id,
                cancellationToken);
        }
    }

    /// <summary>
    /// 盘点单项中间形状: 左连接产品/供应商/仓库, 与 Java 的 From 片段一致
    /// </summary>
    /// <param name="queryable">盘点单项查询</param>
    /// <returns>连接后的查询</returns>
    private async Task<IQueryable<InventoryOrderItemJoinShape>> BuildItemQueryAsync(IQueryable<InventoryOrderItem> queryable)
    {
        IQueryable<Spu> spus = await _spuRepository.GetQueryableAsync();
        IQueryable<Supplier> suppliers = await _supplierRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouses = await _warehouseRepository.GetQueryableAsync();

        return from item in queryable
               join spu in spus on item.SpuId equals spu.Id into spuGroup
               from spu in spuGroup.DefaultIfEmpty()
               join supplier in suppliers on (spu == null ? 0L : spu.SupplierId) equals supplier.Id into supplierGroup
               from supplier in supplierGroup.DefaultIfEmpty()
               join warehouse in warehouses on item.WarehouseId equals warehouse.Id into warehouseGroup
               from warehouse in warehouseGroup.DefaultIfEmpty()
               orderby item.Id
               select new InventoryOrderItemJoinShape
               {
                   Item = item,
                   Spu = spu,
                   Supplier = supplier,
                   Warehouse = warehouse,
               };
    }
}
