using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.TaxRates.Queries;
using MXERP.Domain.TaxRates;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.TaxRates;

/// <summary>
/// 税率查询服务实现: 对应 Java 侧 TaxRateQueryServiceImpl + TaxRateQueryMapper.xml
/// <para>Java 的 XML 里每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>缓存只在控制器动作上(对应 Java 侧 @Cacheable/@CacheEvict 的位置), 这一层不缓存也不读缓存。</para>
/// <para>投影用 Mapster 的 <c>ProjectToType</c>: 成员按名称自动对齐(领域基类的 CreatorId/Creator/CreationTime/LastModifierId/
/// LastModifier/LastModificationTime 与 <see cref="AuditedEntityDto"/> 同名), 所以不手写映射 —— 加了字段也不用改这里。</para>
/// <para>过滤与分页用 Snow 的 <c>WhereIf</c> / <c>PageBy</c> 扩展(命名空间 <c>System.Linq</c>)。</para>
/// </summary>
[ScopedService]
public class TaxRateQueryService : ITaxRateQueryService
{
    private readonly IReadOnlyRepository<TaxRate> _taxRateRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="taxRateRepository">税率仓储: 查询侧只依赖只读契约, 拿不到写方法</param>
    public TaxRateQueryService(IReadOnlyRepository<TaxRate> taxRateRepository)
    {
        _taxRateRepository = taxRateRepository;
    }

    /// <inheritdoc />
    public async Task<TaxRateDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<TaxRate> queryable = await _taxRateRepository.GetQueryableAsync();

        return await queryable
            .Where(x => x.Id == id)
            .ProjectToType<TaxRateDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    /// <remarks>缓存由控制器动作上的 [Cacheable] 负责, 这里直接查库。</remarks>
    public async Task<List<TaxRateDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<TaxRate> queryable = await _taxRateRepository.GetQueryableAsync();

        return await queryable
            .OrderByDescending(x => x.CreationTime)
            .ProjectToType<TaxRateDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<TaxRateDto>> GetPageAsync(GetPageTaxRatesQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<TaxRate> queryable = await _taxRateRepository.GetQueryableAsync();

        // WhereIf: 条件不成立时原样返回, 避免为每个可选过滤写一个分支
        queryable = queryable
            .WhereIf(!query.Code.IsNullOrWhiteSpace(), x => x.Code.Contains(query.Code!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Name.Contains(query.Name!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // PageBy 接收分页请求(页码从 1 开始), 内部换算成 Skip/Take
        List<TaxRateDto> list = await queryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ProjectToType<TaxRateDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<TaxRateDto>(totalCount, list);
    }
}
