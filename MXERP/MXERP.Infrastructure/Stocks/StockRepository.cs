using Microsoft.EntityFrameworkCore;
using MXERP.Domain.Stocks;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Stocks;

/// <summary>
/// 库存仓储
/// </summary>
[ScopedService]
public class StockRepository : EfRepository<MXERPDbContext, Stock>, IStockRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public StockRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<Stock?> GetBySkuIdAndWarehouseIdAsync(long skuId, long warehouseId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).FirstOrDefaultAsync(x => x.SkuId == skuId && x.WarehouseId == warehouseId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<Stock>> GetListBySkuIdAsync(long skuId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).Where(x => x.SkuId == skuId).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistBySkuIdAndWarehouseIdAsync(long skuId, long warehouseId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.SkuId == skuId && x.WarehouseId == warehouseId, cancellationToken);
    }
}
