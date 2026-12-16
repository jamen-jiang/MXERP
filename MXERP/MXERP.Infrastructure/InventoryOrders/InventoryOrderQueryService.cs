using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.InventoryOrders.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.InventoryOrders;
using MXERP.Domain.Spus;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;

namespace MXERP.Infrastructure.InventoryOrders;

/// <summary>
/// 盘点单查询服务实现: 对应 Java 侧 InventoryOrderQueryServiceImpl + 两个 Mapper
/// </summary>
/// <remarks>
/// 盘点单主体、盘点单项、审计日志和产品列表(SkuItems)均由 <see cref="InventoryOrderSummary"/> 带出,
/// 不再手工左连产品/供应商/仓库, 也不再逐单回填明细。
/// </remarks>
[ScopedService]
public sealed class InventoryOrderQueryService : IInventoryOrderQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    private readonly TypeAdapterConfig _pageMapsterConfig = TypeAdapterConfig.GlobalSettings.Fork(
        fork =>
        {
            fork.ForType<InventoryOrderSummary, InventoryOrderDto>()
                .Ignore(dest => dest.SkuInfos)
                .Ignore(dest => dest.AuditLogs);
        }
    );

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public InventoryOrderQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<InventoryOrderDto?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .InventoryOrderSummary.Where(x => x.InventoryOrder.Id == id)
            .ProjectToType<InventoryOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<InventoryOrderDto>> GetPageAsync(
        GetPageInventoryOrdersQuery query,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<InventoryOrderSummary> queryable = _context.InventoryOrderSummary;

        // 供应商过滤要借产品表: 先把该供应商的产品Id捞出来, 再用 IN 过滤, 与 Java 的 EXISTS + JOIN 等价
        List<long> matchedSpuIds = [];
        if (query.SupplierId is > 0)
        {
            IQueryable<Spu> spus = _context.Spu;
            matchedSpuIds = await spus.Where(x => x.SupplierId == query.SupplierId!.Value)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);
        }

        queryable = queryable
            .WhereIf(!query.ProductType.IsNullOrWhiteSpace(), x =>
                x.InventoryOrder.ProductType == query.ProductType
            )
            .WhereIf(!query.Number.IsNullOrWhiteSpace(), x =>
                x.InventoryOrder.Number.Contains(query.Number!)
            )
            .WhereIf(!query.Creator.IsNullOrWhiteSpace(), x =>
                x.InventoryOrder.Creator.Contains(query.Creator!)
            )
            .WhereIf(query.CreationTimeStart is not null, x =>
                x.InventoryOrder.CreationTime >= query.CreationTimeStart!.Value
            )
            .WhereIf(query.CreationTimeEnd is not null, x =>
                x.InventoryOrder.CreationTime <= query.CreationTimeEnd!.Value
            )
            .WhereIf(!query.Status.IsNullOrWhiteSpace(), x =>
                x.InventoryOrder.Status == query.Status
            )
            // Java 用 choose: 传了 status 就等值, 没传就排除 Canceled
            .WhereIf(query.Status.IsNullOrWhiteSpace(), x =>
                x.InventoryOrder.Status != nameof(InventoryOrderStatusEnum.Canceled)
            )
            .WhereIf(query.SpuId is > 0, x =>
                x.InventoryOrderItemSummarys.Any(item =>
                    item.InventoryOrderItem.SpuId == query.SpuId!.Value
                )
            )
            .WhereIf(query.WarehouseId is > 0, x =>
                x.InventoryOrderItemSummarys.Any(item =>
                    item.InventoryOrderItem.WarehouseId == query.WarehouseId!.Value
                )
            )
            .WhereIf(query.SupplierId is > 0, x =>
                x.InventoryOrderItemSummarys.Any(item =>
                    matchedSpuIds.Contains(item.InventoryOrderItem.SpuId)
                )
            );

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<InventoryOrderDto> list = await queryable
            .OrderByDescending(x => x.InventoryOrder.CreationTime)
            .PageBy(query)
            .ProjectToType<InventoryOrderDto>(_pageMapsterConfig)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<InventoryOrderDto>(totalCount, list);
    }

    /// <inheritdoc />
    public async Task<List<InventoryOrderItemDto>> GetItemListAsync(
        long inventoryOrderId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .InventoryOrderItemSummary.Where(x =>
                x.InventoryOrderItem.InventoryOrderId == inventoryOrderId
            )
            .OrderBy(x => x.InventoryOrderItem.Id)
            .ProjectToType<InventoryOrderItemDto>()
            .ToListAsync(cancellationToken);
    }
}
