using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Stocks.Queries;

/// <summary>
/// 根据产品类型、Sku、仓库获取库存
/// </summary>
public sealed class GetStockBySkuAndWarehouseQuery : IQuery<StockDto?>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetStockBySkuAndWarehouseQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    public GetStockBySkuAndWarehouseQuery(string productType, long skuId, long warehouseId)
    {
        ProductType = productType;
        SkuId = skuId;
        WarehouseId = warehouseId;
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// SkuId
    /// </summary>
    public long SkuId { get; set; }

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long WarehouseId { get; set; }
}

/// <summary>
/// 根据产品类型、Sku、仓库获取库存处理器
/// </summary>
[TransientService]
public sealed class GetStockBySkuAndWarehouseQueryHandler : IQueryHandler<GetStockBySkuAndWarehouseQuery, StockDto?>
{
    private readonly IStockQueryService _stockQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    public GetStockBySkuAndWarehouseQueryHandler(IStockQueryService stockQueryService)
    {
        _stockQueryService = stockQueryService;
    }

    /// <summary>
    /// 处理
    /// </summary>
    public Task<StockDto?> HandleAsync(GetStockBySkuAndWarehouseQuery query, CancellationToken cancellationToken = default)
    {
        return _stockQueryService.GetByProductTypeAndSkuIdAndWarehouseIdAsync(query.ProductType, query.SkuId, query.WarehouseId, cancellationToken);
    }
}
