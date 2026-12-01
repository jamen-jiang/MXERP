using Snow.Application.Dtos;

namespace MXERP.Application.RetailOrderWorkSteps.Queries;

/// <summary>
/// 散镜订单工作步骤查询服务(对应 Java RetailOrderWorkStepQueryService)
/// </summary>
public interface IRetailOrderWorkStepQueryService
{
    /// <summary>
    /// 按Id查询散镜订单工作步骤
    /// </summary>
    /// <param name="id">散镜订单工作步骤Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>散镜订单工作步骤, 不存在返回 null</returns>
    Task<RetailOrderWorkStepDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询所有散镜订单工作步骤
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>散镜订单工作步骤列表(按序列升序)</returns>
    Task<List<RetailOrderWorkStepDto>> GetListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询散镜订单工作步骤
    /// </summary>
    /// <param name="query">分页查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<RetailOrderWorkStepDto>> GetPageAsync(GetPageRetailOrderWorkStepsQuery query, CancellationToken cancellationToken = default);
}
