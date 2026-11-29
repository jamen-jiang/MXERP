using Snow.Application.Dtos;

namespace MXERP.Application.TaxRates.Queries;

/// <summary>
/// 税率查询服务: 与 Java 侧 TaxRateQueryService 一致 —— 接口在应用层, 实现(EF 查询)在基础设施层
/// <para>缓存挂在控制器动作上(对应 Java 侧 @Cacheable/@CacheEvict 的位置), 接口与实现都不带缓存注解。</para>
/// </summary>
public interface ITaxRateQueryService
{
    /// <summary>
    /// 按Id取税率
    /// </summary>
    /// <param name="id">税率Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>税率, 不存在为 null</returns>
    Task<TaxRateDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 全部税率
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>税率列表</returns>
    Task<List<TaxRateDto>> GetListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<TaxRateDto>> GetPageAsync(GetPageTaxRatesQuery query, CancellationToken cancellationToken = default);
}
