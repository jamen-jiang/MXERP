using Snow.Application.Dtos;

namespace MXERP.Application.Works.Queries;

/// <summary>
/// 工作查询服务
/// </summary>
public interface IWorkQueryService
{
    /// <summary>
    /// 分页查询工作
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<WorkDto>> GetPageAsync(GetPageWorksQuery query, CancellationToken cancellationToken = default);
}
