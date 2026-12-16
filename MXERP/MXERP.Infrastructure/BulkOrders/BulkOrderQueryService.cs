using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.BulkOrders.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.BulkOrderItems;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.Spus;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.Exceptions;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.BulkOrders;

/// <summary>
/// 批量订单查询服务实现: 对齐 Java 侧 BulkOrderQueryServiceImpl + BulkOrderQueryMapper.xml / BulkOrderItemQueryMapper.xml / BulkOrderItemSalesSkuQueryMapper.xml
/// </summary>
[ScopedService]
public sealed class BulkOrderQueryService : IBulkOrderQueryService
{
    /// <summary>
    /// 分组过滤时排除的公司Id(与 Java mapper 一致)
    /// </summary>
    private const long GroupExcludedCompanyId = 349;

    /// <summary>
    /// 其它分组标识(与 Java mapper 一致)
    /// </summary>
    private const string OtherGroup = "Other";

    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 分页查询不返回明细集合, 使用独立的 Mapster 配置忽略明细与审计日志。
    /// </summary>
    private readonly TypeAdapterConfig _pageMapsterConfig = TypeAdapterConfig.GlobalSettings.Fork(fork =>
    {
        fork.ForType<BulkOrderSummary, BulkOrderDto>()
            .Ignore(dest => dest.BulkOrderItems)
            .Ignore(dest => dest.AuditLogs);
    });

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public BulkOrderQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<BulkOrderDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<BulkOrderSummary> orderQueryable = _context.BulkOrderSummary;
        BulkOrderDto? dto = await orderQueryable
            .Where(x => x.BulkOrder.Id == id)
            .ProjectToType<BulkOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);
        if (dto is null)
        {
            throw new UserFriendlyException("批量订单不存在!");
        }

        return dto;
    }

    /// <inheritdoc />
    public async Task<BulkOrderDto?> FindByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<BulkOrderSummary> orderQueryable = _context.BulkOrderSummary;
        return await orderQueryable
            .Where(x => x.BulkOrder.Id == id)
            .ProjectToType<BulkOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<BulkOrderDto?> GetByIdOrNumberAsync(GetBulkOrderByIdOrNumberQuery query, CancellationToken cancellationToken = default)
    {
        bool hasId = query.Id.HasValue && query.Id.Value > 0;
        bool hasNumber = !query.Number.IsNullOrWhiteSpace();
        if (!hasId && !hasNumber)
        {
            return null;
        }

        long id = query.Id ?? 0;
        string number = query.Number ?? string.Empty;
        IQueryable<BulkOrderSummary> orderQueryable = _context.BulkOrderSummary;
        IQueryable<BulkOrderSummary> filtered = orderQueryable;
        if (hasId && hasNumber)
        {
            filtered = filtered.Where(x => x.BulkOrder.Id == id || x.BulkOrder.Number == number);
        }
        else if (hasId)
        {
            filtered = filtered.Where(x => x.BulkOrder.Id == id);
        }
        else
        {
            filtered = filtered.Where(x => x.BulkOrder.Number == number);
        }

        return await filtered
            .ProjectToType<BulkOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<BulkOrderDto>> GetPageAsync(GetPageBulkOrdersQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<BulkOrderSummary> orderQueryable = _context.BulkOrderSummary;
        IQueryable<BulkOrderItem> itemQueryable = _context.BulkOrderItem;
        IQueryable<CustomerSpu> customerSpuQueryable = _context.CustomerSpu;
        IQueryable<Spu> spuQueryable = _context.Spu;

        IQueryable<BulkOrderSummary> filtered = orderQueryable;

        filtered = filtered.WhereIf(!query.ProductType.IsNullOrWhiteSpace(), x => x.BulkOrder.ProductType == query.ProductType!);

        filtered = filtered
            .WhereIf(!query.Group.IsNullOrWhiteSpace(), x => x.BulkOrder.CompanyId != GroupExcludedCompanyId)
            .WhereIf(!query.Group.IsNullOrWhiteSpace() && query.Group == OtherGroup, x => x.Company != null && x.Company.Group != "Overseas" && x.Company.Group != "Sea")
            .WhereIf(!query.Group.IsNullOrWhiteSpace() && query.Group != OtherGroup, x => x.Company != null && x.Company.Group == query.Group!);

        filtered = filtered.WhereIf(!query.Number.IsNullOrWhiteSpace(), x => x.BulkOrder.Number.Contains(query.Number!));

        filtered = filtered.WhereIf(!query.CustomerOrderNumber.IsNullOrWhiteSpace(), x => x.BulkOrder.CustomerOrderNumber.Contains(query.CustomerOrderNumber!));

        filtered = filtered.WhereIf(!query.CustomerPONumber.IsNullOrWhiteSpace(), x => x.BulkOrder.CustomerPONumber != null && x.BulkOrder.CustomerPONumber.Contains(query.CustomerPONumber!));

        filtered = filtered.WhereIf(!query.OrderRef.IsNullOrWhiteSpace(), x => x.BulkOrder.OrderRef != null && x.BulkOrder.OrderRef.Contains(query.OrderRef!));

        filtered = filtered.WhereIf(!query.CustomerSerialNumber.IsNullOrWhiteSpace(), x => x.BulkOrder.CustomerSerialNumber != null && x.BulkOrder.CustomerSerialNumber.Contains(query.CustomerSerialNumber!));

        filtered = filtered.WhereIf(!query.Creator.IsNullOrWhiteSpace(), x => x.BulkOrder.Creator != null && x.BulkOrder.Creator.Contains(query.Creator!));

        filtered = filtered.WhereIf(query.CreationTimeStart.HasValue, x => x.BulkOrder.CreationTime >= query.CreationTimeStart.GetValueOrDefault());

        filtered = filtered.WhereIf(query.CreationTimeEnd.HasValue, x => x.BulkOrder.CreationTime <= query.CreationTimeEnd.GetValueOrDefault());

        filtered = filtered.WhereIf(query.DeliveryOnStart.HasValue, x => x.BulkOrder.DeliveryOn != null && x.BulkOrder.DeliveryOn >= query.DeliveryOnStart.GetValueOrDefault());

        filtered = filtered.WhereIf(query.DeliveryOnEnd.HasValue, x => x.BulkOrder.DeliveryOn != null && x.BulkOrder.DeliveryOn <= query.DeliveryOnEnd.GetValueOrDefault());

        filtered = filtered.WhereIf(query.StoreId.HasValue && query.StoreId.Value > 0, x => x.BulkOrder.StoreId == query.StoreId.GetValueOrDefault());

        filtered = filtered.WhereIf(query.CompanyId.HasValue && query.CompanyId.Value > 0, x => x.BulkOrder.CompanyId == query.CompanyId.GetValueOrDefault());

        filtered = filtered.WhereIf(query.IsConfirm.HasValue, x => itemQueryable.Any(item => item.BulkOrderId == x.BulkOrder.Id && item.IsConfirm == query.IsConfirm.GetValueOrDefault()));

        filtered = filtered.WhereIf(!query.SalesSpuCode.IsNullOrWhiteSpace(), x => itemQueryable.Any(item => item.BulkOrderId == x.BulkOrder.Id && item.SalesSpuCode == query.SalesSpuCode!));

        filtered = filtered.WhereIf(!query.CustomerSpuCode.IsNullOrWhiteSpace(), x => itemQueryable.Any(item => item.BulkOrderId == x.BulkOrder.Id
&& item.CustomerSpuCode != null
&& item.CustomerSpuCode.Contains(query.CustomerSpuCode!)));

        filtered = filtered.WhereIf(!query.CustomerSpuBagNumber.IsNullOrWhiteSpace(), x => itemQueryable.Any(item => item.BulkOrderId == x.BulkOrder.Id
&& item.CustomerSpuId != null
&& customerSpuQueryable.Any(customerSpu => customerSpu.Id == item.CustomerSpuId.Value
&& customerSpu.BagNumber != null
&& customerSpu.BagNumber.Contains(query.CustomerSpuBagNumber!))));

        filtered = filtered.WhereIf(query.SpuId.HasValue && query.SpuId.Value > 0, x => itemQueryable.Any(item => item.BulkOrderId == x.BulkOrder.Id && item.SpuId == query.SpuId.GetValueOrDefault()));

        filtered = filtered.WhereIf(query.SupplierId.HasValue && query.SupplierId.Value > 0, x => itemQueryable.Any(item => item.BulkOrderId == x.BulkOrder.Id
&& spuQueryable.Any(spu => spu.Id == item.SpuId && spu.SupplierId == query.SupplierId.GetValueOrDefault())));

        filtered = filtered.WhereIf(query.WarehouseId.HasValue && query.WarehouseId.Value > 0, x => itemQueryable.Any(item => item.BulkOrderId == x.BulkOrder.Id && item.WarehouseId == query.WarehouseId.GetValueOrDefault()));

        filtered = filtered.WhereIf(!query.Status.IsNullOrWhiteSpace(), x => x.BulkOrder.Status == query.Status!);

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
    public async Task<List<BulkOrderItemDto>> GetItemListAsync(long bulkOrderId, CancellationToken cancellationToken = default)
    {
        return await _context.BulkOrderItemSummary
            .Where(x => x.BulkOrderItem.BulkOrderId == bulkOrderId)
            .OrderBy(x => x.BulkOrderItem.Id)
            .ProjectToType<BulkOrderItemDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<BulkOrderItemSalesSkuInfoDto>> GetSalesSkuListAsync(long bulkOrderId, CancellationToken cancellationToken = default)
    {
        return await _context.BulkOrderItemSkuSummary
            .Where(x => x.BulkOrderId == bulkOrderId)
            .OrderBy(x => x.BulkOrderItemSku.Id)
            .ProjectToType<BulkOrderItemSalesSkuInfoDto>()
            .ToListAsync(cancellationToken);
    }

}
