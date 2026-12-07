using Microsoft.EntityFrameworkCore;
using MXERP.Domain.Ranks;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Ranks;

/// <summary>
/// 职级仓储实现(对应 Java RankRepository), 复用框架 EfRepository
/// </summary>
[ScopedService]
public class RankRepository : EfRepository<MXERPDbContext, Rank>, IRankRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public RankRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<List<Rank>> GetListByIdsAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        return await (await GetQueryableAsync()).Where(x => ids.Contains(x.Id)).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<Rank>> GetListByIdsOrDescendantsAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        long[] values = ids.Distinct().ToArray();
        List<Rank> all = await (await GetQueryableAsync()).ToListAsync(cancellationToken);

        return all.Where(x => IsSelfOrDescendant(x, values)).ToList();
    }

    /// <inheritdoc />
    public async Task<List<Rank>> GetWithChildrenAsync(long id, CancellationToken cancellationToken = default)
    {
        string idStr = id.ToString();
        return await (await GetQueryableAsync())
            .Where(x => x.Id == id
                || (x.Level != null && (x.Level == idStr || x.Level.StartsWith(idStr + ",") || x.Level.EndsWith("," + idStr) || x.Level.Contains("," + idStr + ","))))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<Rank>> GetByParentIdAsync(long parentId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).Where(x => x.ParentId == parentId).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistAsync(string name, long? parentId, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.Name == name && x.ParentId == parentId && x.Id != id, cancellationToken);
    }

    /// <summary>
    /// 判断职级是否属于给定Id集合或其后代
    /// </summary>
    /// <param name="rank">职级</param>
    /// <param name="ids">祖先Id集合</param>
    /// <returns>命中返回 true</returns>
    private static bool IsSelfOrDescendant(Rank rank, long[] ids)
    {
        if (ids.Contains(rank.Id))
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(rank.Level))
        {
            return false;
        }

        HashSet<string> segments = rank.Level.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToHashSet();
        return ids.Any(x => segments.Contains(x.ToString()));
    }
}
