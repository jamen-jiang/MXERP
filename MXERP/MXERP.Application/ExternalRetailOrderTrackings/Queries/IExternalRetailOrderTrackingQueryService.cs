using Snow.Application.Dtos;

namespace MXERP.Application.ExternalRetailOrderTrackings.Queries;

/// <summary>
/// 外部散镜订单跟踪查询服务
/// </summary>
public interface IExternalRetailOrderTrackingQueryService
{
    /// <summary>
    /// 按Id查询跟踪
    /// </summary>
    /// <param name="id">跟踪Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>跟踪, 不存在返回 null</returns>
    Task<ExternalRetailOrderTrackingDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询跟踪
    /// </summary>
    /// <param name="query">分页查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<ExternalRetailOrderTrackingDto>> GetPageAsync(GetPageExternalRetailOrderTrackingsQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 取每个外部散镜订单号最新时间的一条
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>跟踪列表(按创建时间倒序)</returns>
    Task<List<ExternalRetailOrderTrackingDto>> GetLastDateListAsync(CancellationToken cancellationToken = default);
}
