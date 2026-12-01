namespace MXERP.Application.Jobs.Queries;

using Snow.Application.Dtos;

/// <summary>
/// 定时任务查询服务(对应 Java JobQueryService)
/// </summary>
public interface IJobQueryService
{
    /// <summary>
    /// 按Id查询定时任务
    /// </summary>
    /// <param name="id">任务Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务, 不存在返回 null</returns>
    Task<JobDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询定时任务
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<JobDto>> GetPageAsync(GetPageJobsQuery query, CancellationToken cancellationToken = default);
}
