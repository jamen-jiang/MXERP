namespace MXERP.Application.Abstractions.Integration.HkoTracking;

/// <summary>
/// BOM 工艺路线批量请求包裹体(对应 Java 侧 <c>BomOrderFlowPathBatchRequest</c>)
/// </summary>
public sealed class BomOrderFlowPathBatchRequest
{
    /// <summary>
    /// BOM 工艺路线集合
    /// </summary>
    public List<BomOrderFlowPathRequest> BomOrderFlowPaths { get; set; } = [];
}
