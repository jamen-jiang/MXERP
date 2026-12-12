using MXERP.Common.Responses;
using Snow.Application.Dtos;

namespace MXERP.Application.Abstractions.Integration.HkoTracking;

/// <summary>
/// HKO 跟单系统 HTTP 客户端(对应 Java 侧 <c>HkoTrackingHttpApi</c>)
/// </summary>
public interface IHkoTrackingClient
{
    /// <summary>
    /// 批量新增 BOM 单
    /// </summary>
    Task<ApiResult<object>> BulkAddBomOrderAsync(BomOrderBatchRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// 批量新增 BOM 工艺路线
    /// </summary>
    Task<ApiResult<object>> BulkAddBomOrderFlowPathAsync(BomOrderFlowPathBatchRequest request, CancellationToken cancellationToken = default);
}
