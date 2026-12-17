using MXERP.Common.Responses;
using MXERP.Application.Abstractions.Integration.Mddb;
using Snow.Http.Client;
using Snow.Json;
using Snow.Application.Dtos;

namespace MXERP.Infrastructure.Core.Integration.Mddb;

/// <summary>
/// MDDB 客户端公共实现: 65102 / 65127 两个分组共用方法, 只有基地址不同。
/// </summary>
public abstract class MddbClient : SnowHttpClient, IMddbClient
{
    /// <summary>
    /// 构造器
    /// </summary>
    protected MddbClient(HttpClient httpClient, IJsonSerializer jsonSerializer)
        : base(httpClient, jsonSerializer)
    {
    }

    /// <inheritdoc />
    public Task<ApiResult<YjjdkResult>> GetYjjdkAsync(string serialNumber, CancellationToken cancellationToken = default)
    {
        return GetAsync<ApiResult<YjjdkResult>>(BuildPath("/api/Yjjdk/Get", ("serialNumber", serialNumber)), cancellationToken);
    }

    /// <inheritdoc />
    public Task<ApiResult<YjjdkResult>> GetYjjdkFromCustomerOrderNumberAsync(string customerOrderNumber, CancellationToken cancellationToken = default)
    {
        return GetAsync<ApiResult<YjjdkResult>>(BuildPath("/api/Yjjdk/GetFromCustomerOrderNumber", ("customerOrderNumber", customerOrderNumber)), cancellationToken);
    }

    /// <inheritdoc />
    public Task<ApiResult<BaseJinsLensResult>> GetBaseJinsLensAsync(string salesSpuCode, int sph, int cyl, CancellationToken cancellationToken = default)
    {
        return GetAsync<ApiResult<BaseJinsLensResult>>(BuildPath("/api/BaseJinsLens/Get", ("jz", salesSpuCode), ("sph", sph.ToString()), ("cyl", cyl.ToString())), cancellationToken);
    }

    /// <inheritdoc />
    public Task<ApiResult<BaseJinsLensTwResult>> GetBaseJinsLensTwAsync(string salesSpuCode, int sph, int cyl, CancellationToken cancellationToken = default)
    {
        return GetAsync<ApiResult<BaseJinsLensTwResult>>(BuildPath("/api/BaseJinsLensTw/Get", ("jz", salesSpuCode), ("sph", sph.ToString()), ("cyl", cyl.ToString())), cancellationToken);
    }

    /// <inheritdoc />
    public Task<ApiResult<BaseKtLensResult>> GetBaseKtLensAsync(string salesSpuCode, int sph, int cyl, CancellationToken cancellationToken = default)
    {
        return GetAsync<ApiResult<BaseKtLensResult>>(BuildPath("/api/BaseKtLens/Get", ("jz", salesSpuCode), ("sph", sph.ToString()), ("cyl", cyl.ToString())), cancellationToken);
    }

    /// <inheritdoc />
    public Task<ApiResult<BaseTwOdLensResult>> GetBaseTwOdLensAsync(string salesSpuCode, int sph, int cyl, CancellationToken cancellationToken = default)
    {
        return GetAsync<ApiResult<BaseTwOdLensResult>>(BuildPath("/api/BaseTwOdLens/Get", ("jz", salesSpuCode), ("sph", sph.ToString()), ("cyl", cyl.ToString())), cancellationToken);
    }

    /// <inheritdoc />
    public Task<ApiResult<BaseRodenstockLensResult>> GetBaseRodenstockLensAsync(string salesSpuCode, int sph, int cyl, CancellationToken cancellationToken = default)
    {
        return GetAsync<ApiResult<BaseRodenstockLensResult>>(BuildPath("/api/BaseRodenstockLens/Get", ("jz", salesSpuCode), ("sph", sph.ToString()), ("cyl", cyl.ToString())), cancellationToken);
    }

    /// <inheritdoc />
    public Task<ApiResult<BaseSumindaLens2Result>> GetBaseSumindaLens2Async(string salesSpuCode, CancellationToken cancellationToken = default)
    {
        return GetAsync<ApiResult<BaseSumindaLens2Result>>(BuildPath("/api/BaseSumindaLens2/Get", ("jz", salesSpuCode)), cancellationToken);
    }

    /// <inheritdoc />
    public Task<ApiResult<BaseSumindaLens1Result>> GetBaseSumindaLens1Async(int sph, int cyl, CancellationToken cancellationToken = default)
    {
        return GetAsync<ApiResult<BaseSumindaLens1Result>>(BuildPath("/api/BaseSumindaLens1/Get", ("sph", sph.ToString()), ("cyl", cyl.ToString())), cancellationToken);
    }

    /// <inheritdoc />
    public Task<ApiResult<BaseAs214LensResult>> GetBaseAs214LensAsync(string salesSpuCode, int sph, int cyl, CancellationToken cancellationToken = default)
    {
        return GetAsync<ApiResult<BaseAs214LensResult>>(BuildPath("/api/BaseAs214Lens/Get", ("jz", salesSpuCode), ("sph", sph.ToString()), ("cyl", cyl.ToString())), cancellationToken);
    }

    private static string BuildPath(string path, params (string Key, string Value)[] query)
    {
        if (query.Length == 0)
        {
            return path;
        }

        string queryString = string.Join("&", query.Select(item => Uri.EscapeDataString(item.Key) + "=" + Uri.EscapeDataString(item.Value)));
        return path + "?" + queryString;
    }
}
