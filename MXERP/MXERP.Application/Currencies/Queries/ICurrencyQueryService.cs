using Snow.Application.Dtos;

namespace MXERP.Application.Currencies.Queries;

/// <summary>
/// 币种查询服务: 与 Java 侧 CurrencyQueryService 一致 —— 接口在应用层, 实现(EF 查询)在基础设施层
/// <para>缓存挂在控制器动作上(对应 Java 侧 @Cacheable/@CacheEvict 的位置), 接口与实现都不带缓存注解。</para>
/// </summary>
public interface ICurrencyQueryService
{
    /// <summary>
    /// 按Id取币种
    /// </summary>
    /// <param name="id">币种Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>币种, 不存在为 null</returns>
    Task<CurrencyDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 全部币种
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>币种列表</returns>
    Task<List<CurrencyDto>> GetListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<CurrencyDto>> GetPageAsync(GetPageCurrenciesQuery query, CancellationToken cancellationToken = default);
}
