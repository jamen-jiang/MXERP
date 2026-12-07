using Microsoft.EntityFrameworkCore;
using MXERP.Domain.Users;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Users;

/// <summary>
/// 用户仓储实现, 复用框架 EfRepository
/// </summary>
[ScopedService]
public class UserRepository : EfRepository<MXERPDbContext, User>, IUserRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public UserRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<User?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).FirstOrDefaultAsync(x => x.UserName == userName, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<User>> GetListByPostIdsAsync(IReadOnlyCollection<long> postIds, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).Where(x => x.UserPosts.Any(p => postIds.Contains(p.PostId))).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByNameExcludeIdAsync(string name, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.Name == name && x.Id != id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByUserNameExcludeIdAsync(string userName, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.UserName == userName && x.Id != id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByEmailExcludeIdAsync(string email, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.Email == email && x.Id != id, cancellationToken);
    }
    /// <inheritdoc />
    public async Task<User?> GetByUserNameWithDetailsAsync(string userName, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Include(x => x.UserRoles)
            .Include(x => x.UserPosts)
            .FirstOrDefaultAsync(x => x.UserName == userName, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<User?> GetWithDetailsAsync(long id, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Include(x => x.UserRoles)
            .Include(x => x.UserPosts)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}
