using Snow.Application.Dtos;

namespace MXERP.Application.Companies.Queries;

/// <summary>
/// 公司查询服务: 与 Java 侧 CompanyQueryService 一致 —— 接口在应用层, 实现(EF 查询)在基础设施层
/// <para>缓存挂在控制器动作上(对应 Java 侧 @Cacheable/@CacheEvict 的位置), 接口与实现都不带缓存注解。</para>
/// </summary>
public interface ICompanyQueryService
{
    /// <summary>
    /// 按Id取公司(含联系人)
    /// </summary>
    /// <param name="id">公司Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>公司, 不存在为 null</returns>
    Task<CompanyDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 全部公司(按排序升序, 无排序的排最后)
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>公司列表</returns>
    Task<List<CompanyDto>> GetListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<CompanyDto>> GetPageAsync(GetPageCompaniesQuery query, CancellationToken cancellationToken = default);
}
