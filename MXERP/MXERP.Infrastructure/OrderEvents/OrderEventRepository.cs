using Microsoft.EntityFrameworkCore;
using MXERP.Domain.OrderEvents;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.OrderEvents;

/// <summary>
/// 订单事件仓储
/// </summary>
[ScopedService]
public class OrderEventRepository : EfRepository<MXERPDbContext, OrderEvent>, IOrderEventRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public OrderEventRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<OrderEvent?> GetByOrderTypeAndOrderStatusAsync(string orderType, string orderStatus, CancellationToken cancellationToken = default)
    {
        // 收件人要取订单事件部门与订单事件项(含公司), 这里必须带出导航, 否则调用方拿到的集合恒为空
        return await (await GetQueryableAsync())
            .Include(x => x.OrderEventDepartments)
            .Include(x => x.OrderEventItems)
            .ThenInclude(x => x.OrderEventItemCompanys)
            .FirstOrDefaultAsync(x => x.OrderType == orderType && x.OrderStatus == orderStatus, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByOrderTypeAndOrderStatusExcludeIdAsync(string orderType, string orderStatus, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.OrderType == orderType && x.OrderStatus == orderStatus && x.Id != id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<OrderEvent?> GetWithDetailsAsync(long id, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Include(x => x.OrderEventDepartments)
            .Include(x => x.OrderEventItems)
            .ThenInclude(x => x.OrderEventItemCompanys)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}
