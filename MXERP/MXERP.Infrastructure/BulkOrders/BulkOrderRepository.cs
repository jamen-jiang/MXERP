using Microsoft.EntityFrameworkCore;
using MXERP.Domain.BulkOrders;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.BulkOrders;

/// <summary>
/// 批量订单仓储
/// </summary>
[ScopedService]
public class BulkOrderRepository : EfRepository<MXERPDbContext, BulkOrder>, IBulkOrderRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public BulkOrderRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<BulkOrder?> GetByNumberAsync(string number, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).FirstOrDefaultAsync(x => x.Number == number, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByCustomerOrderNumberAndCustomerPONumberAndProductTypeExcludeIdAsync(string customerOrderNumber, string? customerPONumber, string productType, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.CustomerOrderNumber == customerOrderNumber && x.CustomerPONumber == customerPONumber && x.ProductType == productType && x.Id != id && x.Status != nameof(BulkOrderStatusEnum.Canceled), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByCustomerPONumberAndProductTypeExcludeIdAsync(string customerPONumber, string productType, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.CustomerPONumber == customerPONumber && x.ProductType == productType && x.Id != id && x.Status != nameof(BulkOrderStatusEnum.Canceled), cancellationToken);
    }
}
