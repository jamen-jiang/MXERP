using MXERP.Common.Responses;
using Snow.Application.Dtos;

namespace MXERP.Application.Abstractions.Integration.Oms;

/// <summary>
/// OMS 系统 HTTP 客户端(对应 Java 侧 <c>OmsHttpApi</c>)
/// </summary>
public interface IOmsClient
{
    /// <summary>
    /// 按单号查询配送单信息
    /// </summary>
    /// <param name="number">单号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>配送单信息</returns>
    Task<ApiResult<DistributeOrderInfoResult>> GetDistributeOrderInfoAsync(string number, CancellationToken cancellationToken = default);
}
