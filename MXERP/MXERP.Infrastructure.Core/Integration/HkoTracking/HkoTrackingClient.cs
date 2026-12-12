using MXERP.Common.Responses;
using MXERP.Application.Abstractions.Integration.HkoTracking;
using Snow.Http.Client;
using Snow.Json;
using Snow.Application.Dtos;

namespace MXERP.Infrastructure.Core.Integration.HkoTracking;

/// <summary>
/// HKO 跟单系统 HTTP 客户端实现
/// </summary>
public sealed class HkoTrackingClient : SnowHttpClient, IHkoTrackingClient
{
    /// <summary>
    /// 构造器
    /// </summary>
    public HkoTrackingClient(HttpClient httpClient, IJsonSerializer jsonSerializer)
        : base(httpClient, jsonSerializer)
    {
    }

    /// <inheritdoc />
    public Task<ApiResult<object>> BulkAddBomOrderAsync(BomOrderBatchRequest request, CancellationToken cancellationToken = default)
    {
        return PostAsync<ApiResult<object>>("/api/BomOrder/BulkAddBomOrder", request, cancellationToken);
    }

    /// <inheritdoc />
    public Task<ApiResult<object>> BulkAddBomOrderFlowPathAsync(BomOrderFlowPathBatchRequest request, CancellationToken cancellationToken = default)
    {
        return PostAsync<ApiResult<object>>("/api/BomOrder/BulkAddBomOrderFlowPath", request, cancellationToken);
    }
}
