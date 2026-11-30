using Snow.Application.Dtos;

namespace MXERP.Application.Processes.Queries;

/// <summary>
/// 工序查询服务接口(对应 Java ProcessQueryService)
/// </summary>
public interface IProcessQueryService
{
    /// <summary>
    /// 按Id查询
    /// </summary>
    /// <param name="id">工序Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工序响应, 不存在返回 null</returns>
    Task<ProcessDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询所有工序
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工序响应列表</returns>
    Task<List<ProcessDto>> GetListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询工序
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页响应</returns>
    Task<PagedResultDto<ProcessDto>> GetPageAsync(GetPageProcessesQuery query, CancellationToken cancellationToken = default);
}
