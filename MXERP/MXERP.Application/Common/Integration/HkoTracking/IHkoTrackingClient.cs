using MXERP.Common.Responses;
using Snow.Http.Client;

namespace MXERP.Application.Common.Integration.HkoTracking;

/// <summary>
/// HKO 跟单系统 HTTP 客户端(对应 Java 侧 <c>HkoTrackingHttpApi</c>)
/// </summary>
[HttpExchange("/api/BomOrder")]
public interface IHkoTrackingClient
{
    /// <summary>
    /// 批量新增 BOM 单
    /// </summary>
    [PostExchange("/BulkAddBomOrder")]
    Task<ApiDto<object>> BulkAddBomOrderAsync([Body] BomOrderBatchRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// 批量新增 BOM 工艺路线
    /// </summary>
    [PostExchange("/BulkAddBomOrderFlowPath")]
    Task<ApiDto<object>> BulkAddBomOrderFlowPathAsync([Body] BomOrderFlowPathBatchRequest request, CancellationToken cancellationToken = default);
}
