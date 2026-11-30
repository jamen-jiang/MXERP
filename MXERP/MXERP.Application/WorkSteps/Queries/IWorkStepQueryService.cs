using Snow.Application.Dtos;

namespace MXERP.Application.WorkSteps.Queries;

/// <summary>
/// 工作步骤查询服务(对应 Java WorkStepQueryService)
/// </summary>
public interface IWorkStepQueryService
{
    /// <summary>
    /// 按Id查询工作步骤
    /// </summary>
    /// <param name="id">工作步骤Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工作步骤, 不存在返回 null</returns>
    Task<WorkStepDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询所有工作步骤
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工作步骤列表(按序列升序)</returns>
    Task<List<WorkStepDto>> GetListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询工作步骤
    /// </summary>
    /// <param name="query">分页查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<WorkStepDto>> GetPageAsync(GetPageWorkStepsQuery query, CancellationToken cancellationToken = default);
}
