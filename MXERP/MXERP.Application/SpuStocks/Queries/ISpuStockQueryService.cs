using Snow.Application.Dtos;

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

    /// <summary>
    /// 按 keys 查询 Spu 库存列表(导出用)
    /// </summary>
    /// <remarks>
    /// keys 形如 "SpuId|WarehouseId", 结果按产品代码升序; keys 为空时返回空列表。
    /// </remarks>
    /// <param name="productType">产品类型</param>
    /// <param name="keys">形如 "SpuId|WarehouseId" 的集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>产品库存列表</returns>
    Task<List<SpuStockDto>> GetListByProductTypeAndKeysAsync(string productType, IReadOnlyCollection<string> keys, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询 Spu 库存列表
    /// </summary>
    /// <remarks>
    /// 对应 Java SpuStockQueryMapper.getPage, 结果按 产品代码 + 仓库代码 升序。
    /// </remarks>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>产品库存分页结果</returns>
    Task<PagedResultDto<SpuStockDto>> GetPageAsync(GetPageSpuStocksQuery query, CancellationToken cancellationToken = default);
}
