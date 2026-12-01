using Snow.Application.Dtos;

namespace MXERP.Application.EndProductCodeConfigs.Queries;

/// <summary>
/// 成品代码配置查询服务(对应 Java 的 EndProductCodeConfigQueryService)
/// </summary>
public interface IEndProductCodeConfigQueryService
{
    /// <summary>
    /// 按Id查询
    /// </summary>
    /// <param name="id">配置Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>配置响应, 不存在返回 null</returns>
    Task<EndProductCodeConfigDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询全部配置: 按分类、排序、Id 升序(导出与按配置生成报表都依赖这个顺序)
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>配置响应列表</returns>
    Task<List<EndProductCodeConfigDto>> GetListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<EndProductCodeConfigDto>> GetPageAsync(GetPageEndProductCodeConfigsQuery query, CancellationToken cancellationToken = default);
}
