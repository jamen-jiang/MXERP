namespace MXERP.Application.SpuStocks.Queries;

/// <summary>
/// 产品库存查询服务(对应 Java SpuStockQueryService)
/// </summary>
public interface ISpuStockQueryService
{
    /// <summary>
    /// 按产品类型 + 产品Id + 仓库Id 取产品库存列表(产品/仓库条件可空, 按产品代码升序)
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="spuId">产品Id(可空)</param>
    /// <param name="warehouseId">仓库Id(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>产品库存列表</returns>
    Task<List<SpuStockDto>> GetListByProductTypeAndSpuIdAndWarehouseIdAsync(string productType, long? spuId, long? warehouseId, CancellationToken cancellationToken = default);
}
