using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.BulkOrderItems.Queries;
using MXERP.Application.BulkOrders.Queries;
using MXERP.Application.Common.Dtos;
using MXERP.Application.Summarys;
using MXERP.Domain.Attachments;
using MXERP.Domain.Common.Enums;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.BulkOrderItems;

/// <summary>
/// 批量订单项查询服务实现: 对齐 Java 侧 BulkOrderItemQueryServiceImpl + BulkOrderItemQueryMapper.xml
/// </summary>
[ScopedService]
public sealed class BulkOrderItemQueryService : IBulkOrderItemQueryService
{
    private readonly MXERPReadOnlyDbContext _context;
    private readonly TypeAdapterConfig _mapsterConfig = TypeAdapterConfig.GlobalSettings.Fork(
        fork =>
        {
            fork.ForType<BulkOrderItemExpandedSummary, BulkOrderItemExpandedDto>()
                .Ignore(dest => dest.SkuInfos);
        }
    );

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public BulkOrderItemQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<List<MXERP.Application.BulkOrderItems.Queries.BulkOrderItemDto>> GetListByBulkOrderIdAsync(
        long bulkOrderId,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<BulkOrderItemExpandedSummary> queryable = _context
            .BulkOrderItemExpandedSummary.Where(x => x.BulkOrderItem.BulkOrderId == bulkOrderId)
            .OrderBy(x => x.BulkOrderItem.Id);
        List<BulkOrderItemExpandedDto> items = await queryable
            .ProjectToType<BulkOrderItemExpandedDto>()
            .ToListAsync(cancellationToken);
        await FillAttachmentsAsync(items, cancellationToken);

        return items.Select(x => x.Adapt<MXERP.Application.BulkOrderItems.Queries.BulkOrderItemDto>()).ToList();
    }

    /// <inheritdoc />
    public async Task<List<BulkOrderItemSalesSkuInfoDto>> GetItemListByBulkOrderIdAsync(
        long bulkOrderId,
        CancellationToken cancellationToken = default
    )
    {
        List<long> itemIds = await _context
            .BulkOrderItem.Where(x => x.BulkOrderId == bulkOrderId)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        return await GetSkuListAsync(itemIds, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<BulkOrderItemSalesSkuInfoDto>> GetItemListAsync(
        long bulkOrderItemId,
        CancellationToken cancellationToken = default
    )
    {
        return await GetSkuListAsync([bulkOrderItemId], cancellationToken);
    }

    /// <inheritdoc />
    public async Task<BulkOrderItemExpandedDto?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default
    )
    {
        BulkOrderItemExpandedDto? item = await _context
            .BulkOrderItemExpandedSummary.Where(x => x.BulkOrderItem.Id == id)
            .ProjectToType<BulkOrderItemExpandedDto>()
            .FirstOrDefaultAsync(cancellationToken);
        if (item == null)
        {
            return null;
        }

        await FillAttachmentsAsync([item], cancellationToken);
        return item;
    }

    /// <inheritdoc />
    public async Task<List<BulkOrderItemExpandedDto>> GetListByIdsAsync(
        IReadOnlyCollection<long> ids,
        CancellationToken cancellationToken = default
    )
    {
        if (ids.Count == 0)
        {
            return [];
        }

        List<long> idList = ids.Distinct().ToList();
        List<BulkOrderItemExpandedDto> items = await _context
            .BulkOrderItemExpandedSummary.Where(x => idList.Contains(x.BulkOrderItem.Id))
            .OrderBy(x => x.BulkOrderItem.Id)
            .ProjectToType<BulkOrderItemExpandedDto>()
            .ToListAsync(cancellationToken);

        await FillAttachmentsAsync(items, cancellationToken);
        return items;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<BulkOrderItemExpandedDto>> GetPageAsync(
        GetPageBulkOrderItemsQuery query,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<BulkOrderItemExpandedSummary> filtered = ApplyFilter(
            _context.BulkOrderItemExpandedSummary,
            query
        );

        long totalCount = await filtered.LongCountAsync(cancellationToken);
        List<BulkOrderItemExpandedDto> items = await filtered
            .OrderByDescending(x => x.BulkOrder.CreationTime)
            .ThenByDescending(x => x.BulkOrderItem.Id)
            .PageBy(query)
            .ProjectToType<BulkOrderItemExpandedDto>(_mapsterConfig)
            .ToListAsync(cancellationToken);

        await FillDetailsAsync(items, cancellationToken);

        return new PagedResultDto<BulkOrderItemExpandedDto>(totalCount, items);
    }

    /// <summary>
    /// 按订单项Id集合查询销售Sku列表
    /// </summary>
    private async Task<List<BulkOrderItemSalesSkuInfoDto>> GetSkuListAsync(
        IReadOnlyCollection<long> itemIds,
        CancellationToken cancellationToken
    )
    {
        if (itemIds.Count == 0)
        {
            return [];
        }

        List<long> ids = itemIds.Distinct().ToList();
        return await _context
            .BulkOrderItemSkuSummary.Where(x => ids.Contains(x.BulkOrderItemSku.BulkOrderItemId))
            .OrderBy(x => x.BulkOrderItemSku.Id)
            .ProjectToType<BulkOrderItemSalesSkuInfoDto>()
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 应用分页查询过滤条件
    /// </summary>
    /// <param name="queryable">查询</param>
    /// <param name="query">分页查询条件</param>
    /// <returns>过滤后的查询</returns>
    private static IQueryable<BulkOrderItemExpandedSummary> ApplyFilter(
        IQueryable<BulkOrderItemExpandedSummary> queryable,
        GetPageBulkOrderItemsQuery query
    )
    {
        queryable = queryable.WhereIf(query.Id != null, x => x.BulkOrderItem.Id == query.Id);

        queryable = queryable.WhereIf(
            query.IsConfirm != null,
            x => x.BulkOrderItem.IsConfirm == query.IsConfirm
        );

        queryable = queryable.WhereIf(
            !query.ProductType.IsNullOrWhiteSpace(),
            x => x.BulkOrder.ProductType == query.ProductType
        );

        queryable = queryable.WhereIf(
            !query.Number.IsNullOrWhiteSpace(),
            x => x.BulkOrder.Number.Contains(query.Number!)
        );

        queryable = queryable.WhereIf(
            !query.CustomerOrderNumber.IsNullOrWhiteSpace(),
            x => x.BulkOrder.CustomerOrderNumber.Contains(query.CustomerOrderNumber!)
        );

        queryable = queryable.WhereIf(
            !query.CustomerPONumber.IsNullOrWhiteSpace(),
            x =>
                x.BulkOrder.CustomerPONumber != null
                && x.BulkOrder.CustomerPONumber.Contains(query.CustomerPONumber!)
        );

        queryable = queryable.WhereIf(
            !query.OrderRef.IsNullOrWhiteSpace(),
            x => x.BulkOrder.OrderRef != null && x.BulkOrder.OrderRef.Contains(query.OrderRef!)
        );

        queryable = queryable.WhereIf(
            !query.CustomerSerialNumber.IsNullOrWhiteSpace(),
            x =>
                x.BulkOrder.CustomerSerialNumber != null
                && x.BulkOrder.CustomerSerialNumber.Contains(query.CustomerSerialNumber!)
        );

        queryable = queryable.WhereIf(
            query.StoreId != null,
            x => x.BulkOrder.StoreId == query.StoreId
        );

        queryable = queryable.WhereIf(
            query.CompanyId != null,
            x => x.BulkOrder.CompanyId == query.CompanyId
        );

        queryable = queryable.WhereIf(
            !query.SalesSpuCode.IsNullOrWhiteSpace(),
            x => x.BulkOrderItem.SalesSpuCode == query.SalesSpuCode
        );

        queryable = queryable.WhereIf(
            !query.CustomerSpuCode.IsNullOrWhiteSpace(),
            x =>
                x.BulkOrderItem.CustomerSpuCode != null
                && x.BulkOrderItem.CustomerSpuCode.Contains(query.CustomerSpuCode!)
        );

        queryable = queryable.WhereIf(
            !query.CustomerSpuBagNumber.IsNullOrWhiteSpace(),
            x =>
                x.CustomerSpu != null
                && x.CustomerSpu.BagNumber != null
                && x.CustomerSpu.BagNumber.Contains(query.CustomerSpuBagNumber!)
        );

        queryable = queryable.WhereIf(
            query.SpuId != null,
            x => x.BulkOrderItem.SpuId == query.SpuId
        );

        queryable = queryable.WhereIf(
            query.SupplierId != null,
            x => x.Supplier != null && x.Supplier.Id == query.SupplierId
        );

        queryable = queryable.WhereIf(
            query.WarehouseId != null,
            x => x.BulkOrderItem.WarehouseId == query.WarehouseId
        );

        queryable = queryable.WhereIf(
            !query.Creator.IsNullOrWhiteSpace(),
            x => x.BulkOrder.Creator != null && x.BulkOrder.Creator.Contains(query.Creator!)
        );

        queryable = queryable.WhereIf(
            query.CreationTimeStart != null,
            x => x.BulkOrder.CreationTime >= query.CreationTimeStart
        );

        queryable = queryable.WhereIf(
            query.CreationTimeEnd != null,
            x => x.BulkOrder.CreationTime <= query.CreationTimeEnd
        );

        queryable = queryable.WhereIf(
            query.DeliveryOnStart != null,
            x => x.BulkOrder.DeliveryOn != null && x.BulkOrder.DeliveryOn >= query.DeliveryOnStart
        );

        queryable = queryable.WhereIf(
            query.DeliveryOnEnd != null,
            x => x.BulkOrder.DeliveryOn != null && x.BulkOrder.DeliveryOn <= query.DeliveryOnEnd
        );

        queryable = queryable.WhereIf(
            query.BulkOrderId != null,
            x => x.BulkOrderItem.BulkOrderId == query.BulkOrderId
        );

        queryable = queryable.WhereIf(
            !query.Status.IsNullOrWhiteSpace(),
            x => x.BulkOrder.Status == query.Status!
        );

        return queryable;
    }

    /// <summary>
    /// 回填分页所需的销售Sku与附件Id
    /// </summary>
    private async Task FillDetailsAsync(
        List<BulkOrderItemExpandedDto> items,
        CancellationToken cancellationToken
    )
    {
        if (items.Count == 0)
        {
            return;
        }

        List<long> itemIds = items.Select(x => x.Id).ToList();
        List<BulkOrderItemSalesSkuInfoDto> skuList = await _context
            .BulkOrderItemSkuSummary.Where(x =>
                itemIds.Contains(x.BulkOrderItemSku.BulkOrderItemId)
            )
            .OrderBy(x => x.BulkOrderItemSku.Id)
            .ProjectToType<BulkOrderItemSalesSkuInfoDto>()
            .ToListAsync(cancellationToken);

        ILookup<long?, BulkOrderItemSalesSkuInfoDto> skuLookup = skuList.ToLookup(x =>
            x.BulkOrderItemId
        );
        foreach (BulkOrderItemExpandedDto item in items)
        {
            item.SkuInfos = skuLookup[item.Id].ToList();
        }

        await FillAttachmentsAsync(items, cancellationToken);
    }

    /// <summary>
    /// 回填附件Id
    /// </summary>
    private async Task FillAttachmentsAsync(
        List<BulkOrderItemExpandedDto> items,
        CancellationToken cancellationToken
    )
    {
        if (items.Count == 0)
        {
            return;
        }

        List<long> itemIds = items.Select(x => x.Id).ToList();
        string ownerType = nameof(AttachmentOwnerTypeEnum.BulkOrderItem);
        List<Attachment> attachments = await _context
            .Attachment.Where(x =>
                x.OwnerType == ownerType && x.OwnerId != null && itemIds.Contains(x.OwnerId.Value)
            )
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);

        ILookup<long, long> attachmentLookup = attachments.ToLookup(
            x => x.OwnerId!.Value,
            x => x.Id
        );
        foreach (BulkOrderItemExpandedDto item in items)
        {
            item.AttachmentIds = attachmentLookup[item.Id].ToList();
        }
    }
}
