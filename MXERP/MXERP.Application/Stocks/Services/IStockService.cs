namespace MXERP.Application.Stocks.Services;

/// <summary>
/// 库存服务: 库存增减与冻结/解冻
/// </summary>
public interface IStockService
{
    /// <summary>
    /// 增加库存
    /// </summary>
    /// <param name="skuId">SkuId</param>
    /// <param name="warehouseId">仓库Id</param>
    /// <param name="qty">数量</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task AddQtyAsync(long skuId, long warehouseId, double qty, CancellationToken cancellationToken = default);

    /// <summary>
    /// 减少库存
    /// </summary>
    /// <param name="skuId">SkuId</param>
    /// <param name="warehouseId">仓库Id</param>
    /// <param name="qty">数量</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task SubtractQtyAsync(long skuId, long warehouseId, double qty, CancellationToken cancellationToken = default);

    /// <summary>
    /// 冻结库存
    /// </summary>
    /// <param name="skuId">SkuId</param>
    /// <param name="warehouseId">仓库Id</param>
    /// <param name="qty">数量</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task FreezeStockAsync(long skuId, long warehouseId, double qty, CancellationToken cancellationToken = default);

    /// <summary>
    /// 再次冻结库存
    /// </summary>
    /// <param name="skuId">SkuId</param>
    /// <param name="warehouseId">仓库Id</param>
    /// <param name="qty">数量</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task FreezeStockAgainAsync(long skuId, long warehouseId, double qty, CancellationToken cancellationToken = default);

    /// <summary>
    /// 解冻库存
    /// </summary>
    /// <param name="skuId">SkuId</param>
    /// <param name="warehouseId">仓库Id</param>
    /// <param name="qty">数量</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task ThawStockAsync(long skuId, long warehouseId, double qty, CancellationToken cancellationToken = default);
}
