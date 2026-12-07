using Microsoft.EntityFrameworkCore;
using MXERP.Domain.ExternalLeaveStockOrders;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.ExternalLeaveStockOrders;

/// <summary>
/// 外部出库单仓储
/// </summary>
[ScopedService]
public class ExternalLeaveStockOrderRepository : EfRepository<MXERPDbContext, ExternalLeaveStockOrder>, IExternalLeaveStockOrderRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public ExternalLeaveStockOrderRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<ExternalLeaveStockOrder?> GetByNumberAsync(string number, CancellationToken cancellationToken = default)
    {
        IQueryable<ExternalLeaveStockOrder> queryable = await GetQueryableAsync();
        return await queryable
            .Include(x => x.ExternalLeaveStockOrderTrackings)
            .FirstOrDefaultAsync(x => x.Number == number, cancellationToken);
    }
}
