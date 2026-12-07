using Microsoft.EntityFrameworkCore;
using MXERP.Domain.InventoryOrders;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.InventoryOrders;

/// <summary>
/// 盘点单仓储
/// </summary>
[ScopedService]
public class InventoryOrderRepository : EfRepository<MXERPDbContext, InventoryOrder>, IInventoryOrderRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public InventoryOrderRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<InventoryOrder?> GetByNumberAsync(string number, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Include(x => x.InventoryOrderItems)
            .FirstOrDefaultAsync(x => x.Number == number, cancellationToken);
    }
}
