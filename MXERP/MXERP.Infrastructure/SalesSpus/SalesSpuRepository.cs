using Microsoft.EntityFrameworkCore;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.SalesSpus;

/// <summary>
/// 销售产品仓储实现
/// </summary>
[ScopedService]
public class SalesSpuRepository : EfRepository<MXERPDbContext, SalesSpu>, ISalesSpuRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public SalesSpuRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<SalesSpu?> GetByProductTypeAndCustomerGroupIdAndCodeAsync(string productType, long customerGroupId, string code, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .FirstOrDefaultAsync(x => x.ProductType == productType && x.CustomerGroupId == customerGroupId && x.Code == code, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByProductTypeAndCustomerGroupIdAndCodeExcludeIdAsync(string productType, long customerGroupId, string code, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .AnyAsync(x => x.ProductType == productType && x.CustomerGroupId == customerGroupId && x.Code == code && x.Id != id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<SalesSpu?> GetWithDetailsAsync(long id, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Include(x => x.SalesSpuAssignItems)
            .Include(x => x.SalesSpuWorkSteps)
            .Include(x => x.SalesSpuRoutings)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}
