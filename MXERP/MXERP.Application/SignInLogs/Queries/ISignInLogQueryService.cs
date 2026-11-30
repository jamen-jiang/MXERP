using Snow.Application.Dtos;

namespace MXERP.Application.SignInLogs.Queries;

/// <summary>
/// 登录日志查询服务(对应 Java 的 SignInLogQueryService)
/// </summary>
public interface ISignInLogQueryService
{
    /// <summary>
    /// 分页查询登录日志(全字段, 含错误信息 / 异常信息)
    /// </summary>
    /// <param name="query">分页查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<SignInLogDto>> GetPageAsync(GetPageSignInLogsQuery query, CancellationToken cancellationToken = default);
}

