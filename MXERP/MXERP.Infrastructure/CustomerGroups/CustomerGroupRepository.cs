using Microsoft.EntityFrameworkCore;
using MXERP.Domain.CustomerGroups;
using MXERP.Infrastructure.EFCore;
using Snow.DependencyInjection;
using Snow.EntityFrameworkCore;

namespace MXERP.Infrastructure.CustomerGroups;

/// <summary>
/// 客户分组仓储实现: 复用框架的 EfRepository, 只补按代码查询
/// </summary>
[ScopedService]
public class CustomerGroupRepository : EfRepository<MXERPDbContext, CustomerGroup>, ICustomerGroupRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public CustomerGroupRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<CustomerGroup?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).FirstOrDefaultAsync(x => x.Code == code, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<CustomerGroup>> GetListByIdsAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).Where(x => ids.Contains(x.Id)).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByCodeExcludeIdAsync(string code, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.Code == code && x.Id != id, cancellationToken);
    }
}
