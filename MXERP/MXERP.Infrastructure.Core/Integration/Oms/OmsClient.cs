using MXERP.Common.Responses;
using MXERP.Application.Abstractions.Integration.Oms;
using Snow.Http.Client;
using Snow.Json;
using Snow.Application.Dtos;

namespace MXERP.Infrastructure.Core.Integration.Oms;

/// <summary>
/// OMS 系统 HTTP 客户端实现
/// </summary>
public sealed class OmsClient : SnowHttpClient, IOmsClient
{
    /// <summary>
    /// 构造器
    /// </summary>
    public OmsClient(HttpClient httpClient, IJsonSerializer jsonSerializer)
        : base(httpClient, jsonSerializer)
    {
    }

    /// <inheritdoc />
    public Task<ApiResult<DistributeOrderInfoResult>> GetDistributeOrderInfoAsync(string number, CancellationToken cancellationToken = default)
    {
        string path = "/api/DistributeOrder/Get?number=" + Uri.EscapeDataString(number);
        return GetAsync<ApiResult<DistributeOrderInfoResult>>(path, cancellationToken);
    }
}
