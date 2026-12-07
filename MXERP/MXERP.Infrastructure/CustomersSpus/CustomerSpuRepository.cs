using Microsoft.EntityFrameworkCore;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.CustomersSpus;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.CustomersSpus;

/// <summary>
/// 客人镜种仓储实现
/// </summary>
[ScopedService]
public class CustomerSpuRepository : EfRepository<MXERPDbContext, CustomerSpu>, ICustomerSpuRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public CustomerSpuRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<CustomerSpu?> GetByProductTypeAndCodeAsync(string productType, string code, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).FirstOrDefaultAsync(x => x.ProductType == productType && x.Code == code, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByProductTypeAndCodeAsync(string productType, string code, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.ProductType == productType && x.Code == code, cancellationToken);
    }
}
