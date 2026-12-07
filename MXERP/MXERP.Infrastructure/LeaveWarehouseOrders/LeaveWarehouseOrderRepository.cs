using Microsoft.EntityFrameworkCore;
using MXERP.Domain.LeaveWarehouseOrders;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.LeaveWarehouseOrders;

/// <summary>
/// 出仓单仓储
/// </summary>
[ScopedService]
public class LeaveWarehouseOrderRepository : EfRepository<MXERPDbContext, LeaveWarehouseOrder>, ILeaveWarehouseOrderRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public LeaveWarehouseOrderRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<LeaveWarehouseOrder?> GetByNumberAsync(string number, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Include(x => x.LeaveWarehouseOrderItems)
            .FirstOrDefaultAsync(x => x.Number == number, cancellationToken);
    }
}
