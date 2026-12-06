using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.EndProductCodeConfigs.Queries;
using MXERP.Domain.EndProductCodeConfigs;
using MXERP.Domain.Spus;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.EndProductCodeConfigs;

/// <summary>
/// 成品代码配置查询服务实现: 对应 Java 侧 EndProductCodeConfigQueryServiceImpl + EndProductCodeConfigQueryMapper.xml
/// <para>Java 的 XML 里每个查询都手写 AND c.IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>XML 里的 <c>LEFT JOIN Spu s ON s.Id = c.SpuId AND s.IsDeleted = 0</c> 用 GroupJoin + DefaultIfEmpty 表达,
/// 产品缺失时 SpuCode 取空串(与 Java 侧投影到 String 默认值一致)。</para>
/// <para>排序与 Java 完全一致: ORDER BY c.Category ASC, c.Sort ASC, c.Id ASC。</para>
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public class EndProductCodeConfigQueryService : IEndProductCodeConfigQueryService
{
    private readonly IReadOnlyRepository<EndProductCodeConfig> _configRepository;
    private readonly IReadOnlyRepository<Spu> _spuRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="configRepository">成品代码配置仓储</param>
    /// <param name="spuRepository">产品仓储: 只为带出产品代码</param>
    public EndProductCodeConfigQueryService(IReadOnlyRepository<EndProductCodeConfig> configRepository, IReadOnlyRepository<Spu> spuRepository)
    {
        _configRepository = configRepository;
        _spuRepository = spuRepository;
    }

    /// <inheritdoc />
    public async Task<EndProductCodeConfigDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<EndProductCodeConfig> configs = await _configRepository.GetQueryableAsync();
        IQueryable<Spu> spus = await _spuRepository.GetQueryableAsync();

        IQueryable<EndProductCodeConfigJoinShape> queryable = BuildJoinQuery(configs, spus)
            .Where(x => x.Config.Id == id);

        return await queryable
            .ProjectToType<EndProductCodeConfigDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<EndProductCodeConfigDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<EndProductCodeConfig> configs = await _configRepository.GetQueryableAsync();
        IQueryable<Spu> spus = await _spuRepository.GetQueryableAsync();

        return await BuildJoinQuery(configs, spus)
            .OrderBy(x => x.Config.Category)
            .ThenBy(x => x.Config.Sort)
            .ThenBy(x => x.Config.Id)
            .ProjectToType<EndProductCodeConfigDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<EndProductCodeConfigDto>> GetPageAsync(GetPageEndProductCodeConfigsQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<EndProductCodeConfig> configs = await _configRepository.GetQueryableAsync();
        IQueryable<Spu> spus = await _spuRepository.GetQueryableAsync();

        // WhereIf: 条件不成立时原样返回, 与 Java XML 里的 <if> 分支一一对应
        IQueryable<EndProductCodeConfigJoinShape> queryable = BuildJoinQuery(configs, spus)
            .WhereIf(!query.Category.IsNullOrWhiteSpace(), x => x.Config.Category == query.Category)
            .WhereIf(query.SpuId.HasValue, x => x.Config.SpuId == query.SpuId!.Value)
            .WhereIf(!query.DegreesType.IsNullOrWhiteSpace(), x => x.Config.DegreesType == query.DegreesType);

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<EndProductCodeConfigDto> list = await queryable
            .OrderBy(x => x.Config.Category)
            .ThenBy(x => x.Config.Sort)
            .ThenBy(x => x.Config.Id)
            .PageBy(query)
            .ProjectToType<EndProductCodeConfigDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<EndProductCodeConfigDto>(totalCount, list);
    }

    /// <summary>
    /// 构造「配置左连接产品」的查询: 对应 XML 的 FROM EndProductCodeConfig c LEFT JOIN Spu s ON s.Id = c.SpuId
    /// </summary>
    /// <param name="configs">配置集合</param>
    /// <param name="spus">产品集合</param>
    /// <returns>连接后的查询</returns>
    private static IQueryable<EndProductCodeConfigJoinShape> BuildJoinQuery(IQueryable<EndProductCodeConfig> configs, IQueryable<Spu> spus)
    {
        return from config in configs
               join spu in spus on config.SpuId equals spu.Id into spuJoin
               from spu in spuJoin.DefaultIfEmpty()
               select new EndProductCodeConfigJoinShape
               {
                   Config = config,
                   Spu = spu
               };
    }
}
