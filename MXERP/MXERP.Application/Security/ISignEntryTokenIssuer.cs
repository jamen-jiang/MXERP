using MXERP.Application.SignEntry.Queries;

namespace MXERP.Application.Security;

/// <summary>
/// 登录令牌签发器(对应 Java 的 JwtTokenIssuer): 校验账号密码签发访问令牌, 登出吊销当前令牌
/// </summary>
public interface ISignEntryTokenIssuer
{
    /// <summary>
    /// 登录
    /// </summary>
    /// <param name="userName">账号</param>
    /// <param name="password">密码</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>访问令牌</returns>
    Task<SignInDto> IssueAsync(string userName, string password, CancellationToken cancellationToken = default);

    /// <summary>
    /// 登出: 吊销当前访问令牌(删掉服务端会话, 令牌立刻失效; 重复调用无副作用)
    /// </summary>
    /// <param name="token">访问令牌原文</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task SignOutAsync(string token, CancellationToken cancellationToken = default);
}
