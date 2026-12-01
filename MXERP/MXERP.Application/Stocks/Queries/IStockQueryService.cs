using Snow.Application.Dtos;

namespace MXERP.Application.Stocks.Queries;

/// <summary>
/// 库存查询服务
/// </summary>
public interface IStockQueryService
{
    /// <summary>
    /// 根据产品类型、Sku、仓库获取库存
    /// </summary>
    Task<StockDto?> GetByProductTypeAndSkuIdAndWarehouseIdAsync(string productType, long skuId, long warehouseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据产品类型与 "SpuId|WarehouseId" 键集合获取库存列表
    /// </summary>
    Task<List<StockDto>> GetListByProductTypeAndKeysAsync(string productType, IReadOnlyCollection<string> keys, CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据产品类型、产品、仓库获取库存列表
    /// </summary>
    Task<List<StockDto>> GetListByProductTypeAndSpuIdAndWarehouseIdAsync(string productType, long spuId, long warehouseId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页获取库存
    /// </summary>
    Task<PagedResultDto<StockDto>> GetPageAsync(GetPageStocksQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取每日库存统计
    /// </summary>
    Task<List<EveryDayStockDto>> GetEveryDayStockAsync(string productType, CancellationToken cancellationToken = default);
}
