using Microsoft.EntityFrameworkCore;
using MXERP.Domain.BulkOrderItems;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.BulkOrderItems;

/// <summary>
/// 批量订单项仓储
/// </summary>
[ScopedService]
public class BulkOrderItemRepository : EfRepository<MXERPDbContext, BulkOrderItem>, IBulkOrderItemRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public BulkOrderItemRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<List<BulkOrderItem>> GetListByBulkOrderIdAsync(long bulkOrderId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Include(x => x.BulkOrderItemSalesSkus)
            .Where(x => x.BulkOrderId == bulkOrderId)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<BulkOrderItem?> GetWithDetailsAsync(long id, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Include(x => x.BulkOrderItemSalesSkus)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByBulkOrderIdAndSalesSpuIdExcludeIdAsync(long bulkOrderId, long salesSpuId, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.BulkOrderId == bulkOrderId && x.SalesSpuId == salesSpuId && x.Id != id, cancellationToken);
    }
}
