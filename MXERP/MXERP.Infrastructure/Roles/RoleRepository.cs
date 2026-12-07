using Microsoft.EntityFrameworkCore;
using MXERP.Domain.Roles;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Roles;

/// <summary>
/// 角色仓储实现(对应 Java RoleRepository), 复用框架 EfRepository
/// </summary>
[ScopedService]
public class RoleRepository : EfRepository<MXERPDbContext, Role>, IRoleRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public RoleRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).FirstOrDefaultAsync(x => x.Name == name, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByNameExcludeIdAsync(string name, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.Name == name && x.Id != id, cancellationToken);
    }
}
