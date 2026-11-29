using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Currencies.Queries;
using MXERP.Common.Responses;
using MXERP.Domain.Currencies;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Currencies;

/// <summary>
/// 币种查询服务实现: 对应 Java 侧 CurrencyQueryServiceImpl + CurrencyQueryMapper.xml
/// <para>Java 的 XML 里每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>缓存只在控制器动作上(对应 Java 侧 @Cacheable/@CacheEvict 的位置), 这一层不缓存也不读缓存。</para>
/// <para>投影用 Mapster 的 <c>ProjectToType</c>: 成员按名称自动对齐(领域基类的 CreatorId/Creator/CreationTime/LastModifierId/
/// LastModifier/LastModificationTime 与 <see cref="AuditedEntityDto"/> 同名), 所以不手写映射 —— 加了字段也不用改这里。</para>
/// <para>过滤与分页用 Snow 的 <c>WhereIf</c> / <c>PageBy</c> 扩展(命名空间 <c>System.Linq</c>)。</para>
/// </summary>
[ScopedService]
public class CurrencyQueryService : ICurrencyQueryService
{
    private readonly IReadOnlyRepository<Currency> _currencyRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="currencyRepository">币种仓储: 查询侧只依赖只读契约, 拿不到写方法</param>
    public CurrencyQueryService(IReadOnlyRepository<Currency> currencyRepository)
    {
        _currencyRepository = currencyRepository;
    }

    /// <inheritdoc />
    public async Task<CurrencyDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<Currency> queryable = await _currencyRepository.GetQueryableAsync();

        return await queryable
            .Where(x => x.Id == id)
            .ProjectToType<CurrencyDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    /// <remarks>缓存由控制器动作上的 [Cacheable] 负责, 这里直接查库。</remarks>
    public async Task<List<CurrencyDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<Currency> queryable = await _currencyRepository.GetQueryableAsync();

        return await queryable
            .OrderByDescending(x => x.CreationTime)
            .ProjectToType<CurrencyDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<CurrencyDto>> GetPageAsync(GetPageCurrenciesQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<Currency> queryable = await _currencyRepository.GetQueryableAsync();

        // WhereIf: 条件不成立时原样返回, 避免为每个可选过滤写一个分支
        queryable = queryable
            .WhereIf(!query.Code.IsNullOrWhiteSpace(), x => x.Code.Contains(query.Code!))
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Name.Contains(query.Name!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // PageBy 接收分页请求(页码从 1 开始), 内部换算成 Skip/Take
        List<CurrencyDto> list = await queryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ProjectToType<CurrencyDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<CurrencyDto>(totalCount, list);
    }
}
