namespace MXERP.Application.Security;

/// <summary>
/// 登录令牌签发结果: 供应用层记录登录日志, 对外仍只返回 <see cref="Token"/>。
/// </summary>
/// <param name="UserId">用户Id</param>
/// <param name="UserName">登录账号</param>
/// <param name="Name">用户显示名</param>
/// <param name="Token">访问令牌</param>
public sealed record SignEntryTokenResult(long UserId, string UserName, string Name, string Token);
