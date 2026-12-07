using Microsoft.EntityFrameworkCore;
using MXERP.Domain.ExpressOrders;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.ExpressOrders;

/// <summary>
/// 快递单仓储
/// </summary>
[ScopedService]
public class ExpressOrderRepository : EfRepository<MXERPDbContext, ExpressOrder>, IExpressOrderRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public ExpressOrderRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<ExpressOrder?> GetByNumberAsync(string number, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).FirstOrDefaultAsync(x => x.Number == number, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByNumberExcludeIdAsync(string number, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.Number == number && x.Id != id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ExpressOrder?> GetWithItemsByNumberAsync(string number, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Include(x => x.ExpressOrderItems)
            .FirstOrDefaultAsync(x => x.Number == number, cancellationToken);
    }
}
