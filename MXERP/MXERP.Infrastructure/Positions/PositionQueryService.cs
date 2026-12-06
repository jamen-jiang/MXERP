using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Positions.Queries;
using MXERP.Domain.Positions;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Positions;

/// <summary>
/// 仓位查询服务实现: 对应 Java 侧 PositionQueryServiceImpl
/// </summary>
/// <remarks>
/// 只依赖只读仓储 <see cref="IReadOnlyRepository{TEntity}"/>, 拿不到写方法;
/// 投影用 Mapster 的 ProjectToType 下推到 SQL, 不在内存里映射。
/// <para>Java 侧 PositionQueryMapper.xml 的 From 只有 <c>FROM Position p</c>, 没有任何关联,
/// 所以这里不需要 JoinShape, DTO 成员名与聚合完全对齐, 也就不需要额外的映射配置。</para>
/// </remarks>
[Dependency(ServiceLifetime.Scoped)]
public class PositionQueryService : IPositionQueryService
{
    private readonly IReadOnlyRepository<Position> _positionRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="positionRepository">仓位只读仓储</param>
    public PositionQueryService(IReadOnlyRepository<Position> positionRepository)
    {
        _positionRepository = positionRepository;
    }

    /// <inheritdoc />
    public async Task<PositionDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<Position> queryable = await _positionRepository.GetQueryableAsync();

        return await queryable
            .Where(x => x.Id == id)
            .ProjectToType<PositionDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    /// <remarks>
    /// 与 Java 的 getList 一致: 不带 ORDER BY。
    /// </remarks>
    public async Task<List<PositionDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<Position> queryable = await _positionRepository.GetQueryableAsync();

        return await queryable
            .ProjectToType<PositionDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<PositionDto>> GetPageAsync(GetPagePositionsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<Position> queryable = await _positionRepository.GetQueryableAsync();

        // WhereIf: 条件不成立时原样返回, 避免为每个可选过滤写一个分支
        queryable = queryable
            .WhereIf(!query.Code.IsNullOrWhiteSpace(), x => x.Code.Contains(query.Code!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Name.Contains(query.Name!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // Java 侧 getPage 是 ORDER BY p.CreatedOn DESC
        List<PositionDto> list = await queryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ProjectToType<PositionDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<PositionDto>(totalCount, list);
    }
}
