using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Diameters.Queries;
using MXERP.Domain.Diameters;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Diameters;

/// <summary>
/// 直径查询服务实现: 对应 Java 侧 DiameterQueryServiceImpl
/// </summary>
/// <remarks>
/// 只依赖只读仓储 <see cref="IReadOnlyRepository{TEntity}"/>, 拿不到写方法;
/// 投影用 Mapster 的 ProjectToType 下推到 SQL, 不在内存里映射。
/// </remarks>
[ScopedService]
public class DiameterQueryService : IDiameterQueryService
{
    private readonly IReadOnlyRepository<Diameter> _diameterRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="diameterRepository">直径只读仓储</param>
    public DiameterQueryService(IReadOnlyRepository<Diameter> diameterRepository)
    {
        _diameterRepository = diameterRepository;
    }

    /// <inheritdoc />
    public async Task<DiameterDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<Diameter> queryable = await _diameterRepository.GetQueryableAsync();

        return await queryable
            .Where(x => x.Id == id)
            .ProjectToType<DiameterDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<DiameterDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<Diameter> queryable = await _diameterRepository.GetQueryableAsync();

        return await queryable
            .OrderBy(x => x.Size)
            .ProjectToType<DiameterDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<DiameterDto>> GetPageAsync(GetPageDiametersQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<Diameter> queryable = await _diameterRepository.GetQueryableAsync();

        // WhereIf: 条件不成立时原样返回, 避免为每个可选过滤写一个分支
        queryable = queryable
            .WhereIf(query.Size.HasValue, x => x.Size == query.Size!.Value)
            .WhereIf(!query.Color.IsNullOrWhiteSpace(), x => x.Color.Contains(query.Color!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // PageBy 接收分页请求(页码从 1 开始), 内部换算成 Skip/Take
        List<DiameterDto> list = await queryable
            .OrderBy(x => x.Size)
            .PageBy(query)
            .ProjectToType<DiameterDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<DiameterDto>(totalCount, list);
    }
}
