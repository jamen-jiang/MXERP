using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Ranks.Queries;
using MXERP.Domain.Ranks;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Ranks;

/// <summary>
/// 职级查询服务实现: 对应 Java 侧 RankQueryServiceImpl
/// </summary>
/// <remarks>
/// 只依赖只读仓储 <see cref="IReadOnlyRepository{TEntity}"/>, 拿不到写方法;
/// 投影用 Mapster 的 ProjectToType 下推到 SQL, 不在内存里映射。
/// <para>Java 侧 RankQueryMapper.xml 的 From 只有 <c>FROM Rank r</c>, 没有任何关联,
/// 所以这里不需要 JoinShape, DTO 成员名与聚合完全对齐, 也就不需要额外的映射配置。</para>
/// </remarks>
[Dependency(ServiceLifetime.Scoped)]
public class RankQueryService : IRankQueryService
{
    private readonly IReadOnlyRepository<Rank> _rankRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="rankRepository">职级只读仓储</param>
    public RankQueryService(IReadOnlyRepository<Rank> rankRepository)
    {
        _rankRepository = rankRepository;
    }

    /// <inheritdoc />
    public async Task<RankDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<Rank> queryable = await _rankRepository.GetQueryableAsync();

        return await queryable
            .Where(x => x.Id == id)
            .ProjectToType<RankDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    /// <remarks>
    /// 与 Java 的 getList 一致: ORDER BY r.Sort(不追加 Id, 保持与 Java 完全相同的排序键)。
    /// </remarks>
    public async Task<List<RankDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<Rank> queryable = await _rankRepository.GetQueryableAsync();

        return await queryable
            .OrderBy(x => x.Sort)
            .ProjectToType<RankDto>()
            .ToListAsync(cancellationToken);
    }
}
