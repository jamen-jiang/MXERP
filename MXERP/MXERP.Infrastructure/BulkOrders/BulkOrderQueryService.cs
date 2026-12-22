using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.BulkOrders.Queries;
using MXERP.Application.EnterStockOrders.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.BulkOrderItems;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.Spus;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.Exceptions;

namespace MXERP.Infrastructure.BulkOrders;

/// <summary>
/// 批量订单查询服务实现: 对齐 Java 侧 BulkOrderQueryServiceImpl + BulkOrderQueryMapper.xml / BulkOrderItemQueryMapper.xml / BulkOrderItemSalesSkuQueryMapper.xml
/// </summary>
[ScopedService]
public sealed class BulkOrderQueryService : IBulkOrderQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 分页查询不返回明细集合, 使用独立的 Mapster 配置忽略明细与审计日志。
    /// </summary>
    private readonly TypeAdapterConfig _pageMapsterConfig = TypeAdapterConfig.GlobalSettings.Fork(
        fork =>
        {
            fork.ForType<BulkOrderSummary, BulkOrderDto>()
                .Ignore(dest => dest.BulkOrderItems)
                .Ignore(dest => dest.AuditLogs);
        }
    );

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public BulkOrderQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<BulkOrderDto?> FindByIdAsync(
        long id,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<BulkOrderSummary> orderQueryable = _context.BulkOrderSummary;
        return await orderQueryable
            .Where(x => x.BulkOrder.Id == id)
            .ProjectToType<BulkOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<BulkOrderDto?> GetByIdOrNumberAsync(
        long? id,
        string? number,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<BulkOrderSummary> queryable = _context.BulkOrderSummary;

        // 与 Java 的 choose 一致: 两个都传时命中任一即可, 都没传时返回空
        if (id is > 0 && !number.IsNullOrWhiteSpace())
        {
            queryable = queryable.Where(x =>
                x.BulkOrder.Id == id!.Value || x.BulkOrder.Number == number
            );
        }
        else if (id is > 0)
        {
            queryable = queryable.Where(x => x.BulkOrder.Id == id!.Value);
        }
        else if (!number.IsNullOrWhiteSpace())
        {
            queryable = queryable.Where(x => x.BulkOrder.Number == number);
        }
        else
        {
            return null;
        }

        return await queryable.ProjectToType<BulkOrderDto>().FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<BulkOrderDto>> GetPageAsync(
        GetPageBulkOrdersQuery query,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<BulkOrderSummary> orderQueryable = _context.BulkOrderSummary;
        IQueryable<BulkOrderItem> itemQueryable = _context.BulkOrderItem;
        IQueryable<CustomerSpu> customerSpuQueryable = _context.CustomerSpu;
        IQueryable<Spu> spuQueryable = _context.Spu;

        IQueryable<BulkOrderSummary> filtered = orderQueryable;

        filtered = filtered.WhereIf(
            !query.ProductType.IsNullOrWhiteSpace(),
            x => x.BulkOrder.ProductType == query.ProductType!
        );

        filtered = filtered.WhereIf(!query.Group.IsNullOrWhiteSpace(), x => false);

        filtered = filtered.WhereIf(
            !query.Number.IsNullOrWhiteSpace(),
            x => x.BulkOrder.Number.Contains(query.Number!)
        );

        filtered = filtered.WhereIf(
            !query.CustomerOrderNumber.IsNullOrWhiteSpace(),
            x => x.BulkOrder.CustomerOrderNumber.Contains(query.CustomerOrderNumber!)
        );

        filtered = filtered.WhereIf(
            !query.CustomerPONumber.IsNullOrWhiteSpace(),
            x =>
                x.BulkOrder.CustomerPONumber != null
                && x.BulkOrder.CustomerPONumber.Contains(query.CustomerPONumber!)
        );

        filtered = filtered.WhereIf(
            !query.OrderRef.IsNullOrWhiteSpace(),
            x => x.BulkOrder.OrderRef != null && x.BulkOrder.OrderRef.Contains(query.OrderRef!)
        );

        filtered = filtered.WhereIf(
            !query.CustomerSerialNumber.IsNullOrWhiteSpace(),
            x =>
                x.BulkOrder.CustomerSerialNumber != null
                && x.BulkOrder.CustomerSerialNumber.Contains(query.CustomerSerialNumber!)
        );

        filtered = filtered.WhereIf(
            !query.Creator.IsNullOrWhiteSpace(),
            x => x.BulkOrder.Creator != null && x.BulkOrder.Creator.Contains(query.Creator!)
        );

        filtered = filtered.WhereIf(
            query.CreationTimeStart.HasValue,
            x => x.BulkOrder.CreationTime >= query.CreationTimeStart.GetValueOrDefault()
        );

        filtered = filtered.WhereIf(
            query.CreationTimeEnd.HasValue,
            x => x.BulkOrder.CreationTime <= query.CreationTimeEnd.GetValueOrDefault()
        );

        filtered = filtered.WhereIf(
            query.DeliveryOnStart.HasValue,
            x =>
                x.BulkOrder.DeliveryOn != null
                && x.BulkOrder.DeliveryOn >= query.DeliveryOnStart.GetValueOrDefault()
        );

        filtered = filtered.WhereIf(
            query.DeliveryOnEnd.HasValue,
            x =>
                x.BulkOrder.DeliveryOn != null
                && x.BulkOrder.DeliveryOn <= query.DeliveryOnEnd.GetValueOrDefault()
        );

        filtered = filtered.WhereIf(
            query.StoreId.HasValue && query.StoreId.Value > 0,
            x => x.BulkOrder.StoreId == query.StoreId.GetValueOrDefault()
        );

        filtered = filtered.WhereIf(
            query.CustomerGroupId.HasValue && query.CustomerGroupId.Value > 0,
            x => x.BulkOrder.CustomerGroupId == query.CustomerGroupId.GetValueOrDefault()
        );

        filtered = filtered.WhereIf(
            query.IsConfirm.HasValue,
            x =>
                itemQueryable.Any(item =>
                    item.BulkOrderId == x.BulkOrder.Id
                    && item.IsConfirm == query.IsConfirm.GetValueOrDefault()
                )
        );

        filtered = filtered.WhereIf(
            !query.SalesSpuCode.IsNullOrWhiteSpace(),
            x =>
                itemQueryable.Any(item =>
                    item.BulkOrderId == x.BulkOrder.Id && item.SalesSpuCode == query.SalesSpuCode!
                )
        );

        filtered = filtered.WhereIf(
            !query.CustomerSpuCode.IsNullOrWhiteSpace(),
            x =>
                itemQueryable.Any(item =>
                    item.BulkOrderId == x.BulkOrder.Id
                    && item.CustomerSpuCode != null
                    && item.CustomerSpuCode.Contains(query.CustomerSpuCode!)
                )
        );

        filtered = filtered.WhereIf(
            !query.CustomerSpuBagNumber.IsNullOrWhiteSpace(),
            x =>
                itemQueryable.Any(item =>
                    item.BulkOrderId == x.BulkOrder.Id
                    && item.CustomerSpuId != null
                    && customerSpuQueryable.Any(customerSpu =>
                        customerSpu.Id == item.CustomerSpuId.Value
                        && customerSpu.BagNumber != null
                        && customerSpu.BagNumber.Contains(query.CustomerSpuBagNumber!)
                    )
                )
        );

        filtered = filtered.WhereIf(
            query.SpuId.HasValue && query.SpuId.Value > 0,
            x =>
                itemQueryable.Any(item =>
                    item.BulkOrderId == x.BulkOrder.Id
                    && item.SpuId == query.SpuId.GetValueOrDefault()
                )
        );

        filtered = filtered.WhereIf(
            query.SupplierId.HasValue && query.SupplierId.Value > 0,
            x =>
                itemQueryable.Any(item =>
                    item.BulkOrderId == x.BulkOrder.Id
                    && spuQueryable.Any(spu =>
                        spu.Id == item.SpuId
                        && spu.SupplierId == query.SupplierId.GetValueOrDefault()
                    )
                )
        );

        filtered = filtered.WhereIf(
            query.WarehouseId.HasValue && query.WarehouseId.Value > 0,
            x =>
                itemQueryable.Any(item =>
                    item.BulkOrderId == x.BulkOrder.Id
                    && item.WarehouseId == query.WarehouseId.GetValueOrDefault()
                )
        );

        filtered = filtered.WhereIf(
            !query.Status.IsNullOrWhiteSpace(),
            x => x.BulkOrder.Status == query.Status!
        );

        int totalCount = (int)await filtered.LongCountAsync(cancellationToken);
        List<BulkOrderDto> list = await filtered
            .OrderByDescending(x => x.BulkOrder.CreationTime)
            .ThenByDescending(x => x.BulkOrder.Id)
            .PageBy(query)
            .ProjectToType<BulkOrderDto>(_pageMapsterConfig)
            .ToListAsync(cancellationToken);
        return new PagedResultDto<BulkOrderDto>(totalCount, list);
    }

    /// <inheritdoc />
    public async Task<List<BulkOrderItemDto>> GetItemListAsync(
        long bulkOrderId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .BulkOrderItemSummary.Where(x => x.BulkOrderItem.BulkOrderId == bulkOrderId)
            .OrderBy(x => x.BulkOrderItem.Id)
            .ProjectToType<BulkOrderItemDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<BulkOrderItemSalesSkuInfoDto>> GetSalesSkuListAsync(
        long bulkOrderId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .BulkOrderItemSkuSummary.Where(x => x.BulkOrderId == bulkOrderId)
            .OrderBy(x => x.BulkOrderItemSku.Id)
            .ProjectToType<BulkOrderItemSalesSkuInfoDto>()
            .ToListAsync(cancellationToken);
    }
}
