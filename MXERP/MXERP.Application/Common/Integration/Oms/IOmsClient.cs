using MXERP.Common.Responses;
using Snow.Http.Client;

namespace MXERP.Application.Common.Integration.Oms;

/// <summary>
/// OMS 系统 HTTP 客户端(对应 Java 侧 <c>OmsHttpApi</c>)
/// </summary>
[HttpExchange("/api/DistributeOrder")]
public interface IOmsClient
{
    /// <summary>
    /// 按单号查询配送单信息
    /// </summary>
    /// <param name="number">单号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>配送单信息</returns>
    [GetExchange("/Get")]
    Task<ApiDto<DistributeOrderInfoResult>> GetDistributeOrderInfoAsync([Query("number")] string number, CancellationToken cancellationToken = default);
}
