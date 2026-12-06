using MXERP.Application.Common.Locking;
using MXERP.Common.Consts;
using MXERP.Domain.Stocks;
using Snow.DependencyInjection;

namespace MXERP.Application.Stocks.Services;

/// <summary>
/// 库存服务实现: 对齐 Java 侧 StockService
/// </summary>
/// <remarks>
/// <para>Java 用 @DistributedLock(prefix = EntityConst.STOCK, value = "#skuId + '_' + #warehouseId"),
/// 这里用 DistributedLockAttribute 的 keys 参数表达同样的锁粒度。</para>
/// <para>领域服务在数量为 0 或库存不存在时返回 null, 与 Java 一样直接跳过保存。</para>
/// </remarks>
[Dependency(ServiceLifetime.Scoped)]
public sealed class StockService : IStockService
{
    private readonly IStockDomainService _stockDomainService;
    private readonly IStockRepository _stockRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="stockDomainService">库存领域服务</param>
    /// <param name="stockRepository">库存仓储</param>
    public StockService(IStockDomainService stockDomainService, IStockRepository stockRepository)
    {
        _stockDomainService = stockDomainService;
        _stockRepository = stockRepository;
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Stock, "skuId", "warehouseId")]
    public async Task AddQtyAsync(long skuId, long warehouseId, double qty, CancellationToken cancellationToken = default)
    {
        Stock? model = await _stockDomainService.AddQtyAsync(skuId, warehouseId, qty, cancellationToken);
        if (model != null)
        {
            await _stockRepository.UpdateAsync(model, autoSave: true, cancellationToken);
        }
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Stock, "skuId", "warehouseId")]
    public async Task SubtractQtyAsync(long skuId, long warehouseId, double qty, CancellationToken cancellationToken = default)
    {
        Stock? model = await _stockDomainService.SubtractQtyAsync(skuId, warehouseId, qty, cancellationToken);
        if (model != null)
        {
            await _stockRepository.UpdateAsync(model, autoSave: true, cancellationToken);
        }
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Stock, "skuId", "warehouseId")]
    public async Task FreezeStockAsync(long skuId, long warehouseId, double qty, CancellationToken cancellationToken = default)
    {
        Stock? model = await _stockDomainService.FreezeStockAsync(skuId, warehouseId, qty, cancellationToken);
        if (model != null)
        {
            await _stockRepository.UpdateAsync(model, autoSave: true, cancellationToken);
        }
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Stock, "skuId", "warehouseId")]
    public async Task FreezeStockAgainAsync(long skuId, long warehouseId, double qty, CancellationToken cancellationToken = default)
    {
        Stock? model = await _stockDomainService.FreezeStockAgainAsync(skuId, warehouseId, qty, cancellationToken);
        if (model != null)
        {
            await _stockRepository.UpdateAsync(model, autoSave: true, cancellationToken);
        }
    }

    /// <inheritdoc />
    [DistributedLock(EntityConst.Stock, "skuId", "warehouseId")]
    public async Task ThawStockAsync(long skuId, long warehouseId, double qty, CancellationToken cancellationToken = default)
    {
        Stock? model = await _stockDomainService.ThawStockAsync(skuId, warehouseId, qty, cancellationToken);
        if (model != null)
        {
            await _stockRepository.UpdateAsync(model, autoSave: true, cancellationToken);
        }
    }
}
