namespace MXERP.Application.LeaveStockPlans.Queries;

/// <summary>
/// 出库计划查询服务
/// </summary>
/// <remarks>
/// 对应 Java 侧 LeaveStockPlanQueryService 的两个按关联查询。
/// </remarks>
public interface ILeaveStockPlanQueryService
{
    /// <summary>
    /// 按关联项查询出库计划(带出库计划项)
    /// </summary>
    /// <param name="relationType">关联类型</param>
    /// <param name="relationItemId">关联项Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出库计划列表</returns>
    Task<List<LeaveStockPlanDto>> GetByRelationItemIdAsync(string relationType, long relationItemId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按关联Id查询出库计划(带出库计划项)
    /// </summary>
    /// <param name="relationType">关联类型</param>
    /// <param name="relationId">关联Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出库计划列表</returns>
    Task<List<LeaveStockPlanDto>> GetListByRelationIdAsync(string relationType, long relationId, CancellationToken cancellationToken = default);
}
