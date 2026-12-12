using MXERP.Common.Responses;
using MXERP.Application.Abstractions.Integration.Jpdb;
using Snow.Http.Client;
using Snow.Json;
using Snow.Application.Dtos;

namespace MXERP.Infrastructure.Core.Integration.Jpdb;

/// <summary>
/// JPDB 系统 HTTP 客户端实现
/// </summary>
public sealed class JpdbClient : SnowHttpClient, IJpdbClient
{
    /// <summary>
    /// 构造器
    /// </summary>
    public JpdbClient(HttpClient httpClient, IJsonSerializer jsonSerializer)
        : base(httpClient, jsonSerializer)
    {
    }

    /// <inheritdoc />
    public Task<ApiResult<As501OrderResult>> GetAs501OrderAsync(string customerOrderNumber, CancellationToken cancellationToken = default)
    {
        string path = "/api/As501Order/Get?orderNumber=" + Uri.EscapeDataString(customerOrderNumber);
        return GetAsync<ApiResult<As501OrderResult>>(path, cancellationToken);
    }
}
