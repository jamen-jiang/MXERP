using MXERP.Common.Responses;
using Snow.Http.Client;

namespace MXERP.Application.Common.Integration.Jpdb;

/// <summary>
/// JPDB 系统 HTTP 客户端(对应 Java 侧 <c>JpdbHttpApi</c>)
/// </summary>
[HttpExchange("/api/As501Order")]
public interface IJpdbClient
{
    /// <summary>
    /// 按客户单号查询 AS501 原始单
    /// </summary>
    /// <param name="customerOrderNumber">客户单号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>AS501 原始单结果</returns>
    [GetExchange("/Get")]
    Task<ApiDto<As501OrderResult>> GetAs501OrderAsync([Query("orderNumber")] string customerOrderNumber, CancellationToken cancellationToken = default);
}
