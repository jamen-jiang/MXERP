using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.EndProductCodeConfigs.Queries;
using MXERP.Application.Summarys;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;

namespace MXERP.Infrastructure.EndProductCodeConfigs;

/// <summary>
/// 成品代码配置查询服务实现: 对应 Java 侧 EndProductCodeConfigQueryServiceImpl + EndProductCodeConfigQueryMapper.xml
/// <para>Java 的 XML 里每个查询都手写 AND c.IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>直接查询 <c>MXERPReadOnlyDbContext.EndProductCodeConfigSummary</c>, 由 <see cref="MXERP.Application.EndProductCodeConfigs.EndProductCodeConfigRegister"/> 摊平成 DTO。</para>
/// <para>排序与 Java 完全一致: ORDER BY c.Category ASC, c.Sort ASC, c.Id ASC。</para>
/// </summary>
[ScopedService]
public class EndProductCodeConfigQueryService : IEndProductCodeConfigQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public EndProductCodeConfigQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<EndProductCodeConfigDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.EndProductCodeConfigSummary
            .Where(x => x.EndProductCodeConfig.Id == id)
            .ProjectToType<EndProductCodeConfigDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<EndProductCodeConfigDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        return await _context.EndProductCodeConfigSummary
            .OrderBy(x => x.EndProductCodeConfig.Category)
            .ThenBy(x => x.EndProductCodeConfig.Sort)
            .ThenBy(x => x.EndProductCodeConfig.Id)
            .ProjectToType<EndProductCodeConfigDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<EndProductCodeConfigDto>> GetPageAsync(GetPageEndProductCodeConfigsQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        // WhereIf: 条件不成立时原样返回, 与 Java XML 里的 <if> 分支一一对应
        IQueryable<EndProductCodeConfigSummary> queryable = _context.EndProductCodeConfigSummary
            .WhereIf(!query.Category.IsNullOrWhiteSpace(), x => x.EndProductCodeConfig.Category == query.Category)
            .WhereIf(query.SpuId.HasValue, x => x.EndProductCodeConfig.SpuId == query.SpuId!.Value)
            .WhereIf(!query.DegreesType.IsNullOrWhiteSpace(), x => x.EndProductCodeConfig.DegreesType == query.DegreesType);

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<EndProductCodeConfigDto> list = await queryable
            .OrderBy(x => x.EndProductCodeConfig.Category)
            .ThenBy(x => x.EndProductCodeConfig.Sort)
            .ThenBy(x => x.EndProductCodeConfig.Id)
            .PageBy(query)
            .ProjectToType<EndProductCodeConfigDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<EndProductCodeConfigDto>(totalCount, list);
    }
}
