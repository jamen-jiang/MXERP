using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Apps.Queries;
using MXERP.Domain.Apps;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Apps;

/// <summary>
/// 应用查询服务实现: 对应 Java 侧 AppQueryServiceImpl + AppQueryMapper.xml
/// <para>Java 的 XML 里每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>MetaVO 由 AppConfiguration 的 OwnsOne 摊平成同表列, 成员名与 <see cref="MetaDto"/> 一致,
/// 所以 <c>ProjectToType</c> 能直接映射, 不用显式 Select。</para>
/// <para>缓存只在控制器动作上(对应 Java 侧 @Cacheable/@CacheEvict 的位置), 这一层不缓存也不读缓存。</para>
/// </summary>
[ScopedService]
public class AppQueryService : IAppQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public AppQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<AppDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.App
            .Where(x => x.Id == id)
            .ProjectToType<AppDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    /// <remarks>
    /// ids 为空时直接返回空列表, 对应 Java Mapper 里的 AND 1 = 0。
    /// </remarks>
    public async Task<List<AppDto>> GetListByIdsAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        return await _context.App
            .Where(x => ids.Contains(x.Id))
            .ProjectToType<AppDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<AppDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        return await _context.App
            .OrderBy(x => x.Meta.Sort)
            .ProjectToType<AppDto>()
            .ToListAsync(cancellationToken);
    }
}