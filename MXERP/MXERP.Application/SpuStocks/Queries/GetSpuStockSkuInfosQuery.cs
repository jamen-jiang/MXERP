using MXERP.Application.Stocks.Queries;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SpuStocks.Queries;

/// <summary>
/// 按产品+仓库获取SKU库存列表: 对应 Java 侧 GetSpuStockSkuInfosQuery
/// </summary>
/// <remarks>
/// Java 的 GetSpuStockSkuInfosQueryHandler 直接转调 StockQueryService.getListByProductTypeAndSpuIdAndWarehouseId,
/// 这里同样把查询交给 <see cref="IStockQueryService"/>。
/// </remarks>
public sealed class GetSpuStockSkuInfosQuery : IQuery<List<StockDto>>
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 产品Id
    /// </summary>
    public long SpuId { get; set; }

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long WarehouseId { get; set; }

    /// <summary>
    /// 构造器
    /// </summary>
    public GetSpuStockSkuInfosQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="spuId">产品Id</param>
    /// <param name="warehouseId">仓库Id</param>
    public GetSpuStockSkuInfosQuery(string productType, long spuId, long warehouseId)
    {
        ProductType = productType;
        SpuId = spuId;
        WarehouseId = warehouseId;
    }
}

/// <summary>
/// 按产品+仓库获取SKU库存列表处理器
/// </summary>
[TransientService]
public sealed class GetSpuStockSkuInfosQueryHandler : IQueryHandler<GetSpuStockSkuInfosQuery, List<StockDto>>
{
    private readonly IStockQueryService _stockQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="stockQueryService">库存查询服务</param>
    public GetSpuStockSkuInfosQueryHandler(IStockQueryService stockQueryService)
    {
        _stockQueryService = stockQueryService;
    }

    /// <summary>
    /// 处理按产品+仓库获取SKU库存列表
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>SKU 库存列表</returns>
    public Task<List<StockDto>> HandleAsync(GetSpuStockSkuInfosQuery query, CancellationToken cancellationToken = default)
    {
        return _stockQueryService.GetListByProductTypeAndSpuIdAndWarehouseIdAsync(query.ProductType, query.SpuId, query.WarehouseId, cancellationToken);
    }
}
