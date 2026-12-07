using Microsoft.EntityFrameworkCore;
using MXERP.Domain.Posts;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Posts;

/// <summary>
/// 岗位仓储实现, 复用框架 EfRepository
/// </summary>
[ScopedService]
public class PostRepository : EfRepository<MXERPDbContext, Post>, IPostRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public PostRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<Post?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).FirstOrDefaultAsync(x => x.Name == name, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<Post>> GetListByIdsAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        return await (await GetQueryableAsync())
            .Include(x => x.PostRoles)
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<Post>> GetListByDepartmentIdsAndRankIdsAsync(IReadOnlyCollection<long> departmentIds, IReadOnlyCollection<long> rankIds, CancellationToken cancellationToken = default)
    {
        if (departmentIds.Count == 0 || rankIds.Count == 0)
        {
            return [];
        }

        return await (await GetQueryableAsync())
            .Include(x => x.PostRoles)
            .Where(x => departmentIds.Contains(x.DepartmentId) && rankIds.Contains(x.RankId))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<Post>> GetListByDepartmentIdsAsync(IReadOnlyCollection<long> departmentIds, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).Where(x => departmentIds.Contains(x.DepartmentId)).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByNameExcludeIdAsync(string name, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.Name == name && x.Id != id, cancellationToken);
    }
}
