namespace MXERP.Application.SignEntry.Queries;

/// <summary>
/// 登录响应(对应 Java 的 SignInResponse, 只保留访问令牌: 不再发刷新令牌)
/// </summary>
/// <param name="Token">访问令牌</param>
public sealed record SignInDto(string Token);
