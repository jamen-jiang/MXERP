using Snow.Application.Dtos;

namespace MXERP.Application.Routings.Queries;

/// <summary>
/// 工艺路线查询服务接口
/// </summary>
public interface IRoutingQueryService
{
    /// <summary>
    /// 按Id查询(含工序行)
    /// </summary>
    /// <param name="id">路线Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路线响应, 不存在返回 null</returns>
    Task<RoutingDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询全部路线(下拉框用, 只取未停用的)
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路线响应列表</returns>
    Task<List<RoutingDto>> GetListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询路线
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页响应</returns>
    Task<PagedResultDto<RoutingDto>> GetPageAsync(GetPageRoutingsQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按路线Id查询工序行列表(已按 sequence 升序)
    /// </summary>
    /// <param name="routingId">路线Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工序行响应列表, 路线不存在或没有工序行时返回空列表</returns>
    Task<List<RoutingStepDto>> GetStepsByRoutingIdAsync(long routingId, CancellationToken cancellationToken = default);
}
