namespace MXERP.Application.PurchasePlans.Queries;

/// <summary>
/// 采购计划查询服务
/// </summary>
/// <remarks>
/// 对应 Java 侧 PurchasePlanQueryService 的两个按关联查询。
/// </remarks>
public interface IPurchasePlanQueryService
{
    /// <summary>
    /// 按关联项查询采购计划(带采购计划项)
    /// </summary>
    /// <param name="relationType">关联类型</param>
    /// <param name="relationItemId">关联项Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>采购计划, 不存在返回 null</returns>
    Task<PurchasePlanDto?> GetByRelationItemIdAsync(string relationType, long relationItemId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按关联Id查询采购计划(带采购计划项)
    /// </summary>
    /// <param name="relationType">关联类型</param>
    /// <param name="relationId">关联Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>采购计划列表</returns>
    Task<List<PurchasePlanDto>> GetListByRelationIdAsync(string relationType, long relationId, CancellationToken cancellationToken = default);
}

