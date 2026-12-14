using MXERP.Application.Security;
using MXERP.Domain.Users;
using Snow.AspNetCore.Authentication;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Infrastructure.Security;

/// <summary>
/// 登录令牌签发器(对应 Java 的 JwtTokenIssuer)
/// <para>访问令牌交给 Snow 的 <see cref="ITokenService"/> 签发, 权限以 <c>permission</c> 声明保存到服务端会话;</para>
/// <para>有效性是白名单模型: 会话存在才算登录, 登出即删会话, 令牌立刻失效(不搞刷新令牌, 过期就重新登录)。</para>
/// <para>密码校验是明文比对: 历史库与 Java 侧都存明文, 不做摘要。</para>
/// </summary>
[ScopedService]
public class SignEntryTokenIssuer : ISignEntryTokenIssuer
{
    /// <summary>
    /// 权限声明类型: 与 PermissionAttribute 约定一致
    /// </summary>
    public const string PermissionClaimType = "permission";

    /// <summary>
    /// 超级管理员通配权限: 与 PermissionAttribute.AllPermission 一致
    /// </summary>
    public const string AllPermission = "*";

    private readonly IUserRepository _userRepository;
    private readonly IUserPermissionLoader _permissionLoader;
    private readonly ITokenService _tokenService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="userRepository">用户仓储</param>
    /// <param name="permissionLoader">权限加载器</param>
    /// <param name="tokenService">Snow 令牌服务</param>
    public SignEntryTokenIssuer(
        IUserRepository userRepository,
        IUserPermissionLoader permissionLoader,
        ITokenService tokenService)
    {
        _userRepository = userRepository;
        _permissionLoader = permissionLoader;
        _tokenService = tokenService;
    }

    /// <inheritdoc />
    public async Task<SignEntryTokenResult> IssueAsync(string userName, string password, CancellationToken cancellationToken = default)
    {
        User? user = await _userRepository.GetByUserNameWithDetailsAsync(userName, cancellationToken);

        // 账号不存在与密码错误用同一句提示, 避免被用来枚举账号(对齐 Java)
        if (user is null || !string.Equals(password, user.Password, StringComparison.Ordinal))
        {
            throw new UserFriendlyException("账号或密码错误");
        }

        return await IssueTokensAsync(user, cancellationToken);
    }

    /// <inheritdoc />
    public Task SignOutAsync(string token, CancellationToken cancellationToken = default)
    {
        // 空令牌直接返回: 登出要幂等, 前端重复点也不该报错
        if (token.IsNullOrWhiteSpace())
        {
            return Task.CompletedTask;
        }

        // 删除当前令牌对应的服务端会话; 已登出的令牌重复登出也不出错
        return _tokenService.LogoutAsync(token, cancellationToken);
    }

    /// <summary>
    /// 签发访问令牌, 权限声明由 Snow 保存到服务端会话
    /// </summary>
    /// <param name="user">用户(需带 UserRoles / UserPosts)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>访问令牌与登录用户信息</returns>
    private async Task<SignEntryTokenResult> IssueTokensAsync(User user, CancellationToken cancellationToken)
    {
        UserPermissionData permission = await _permissionLoader.LoadAsync(user, cancellationToken);
        List<TokenClaim> claims = BuildPermissionClaims(permission);
        string accessToken = await _tokenService.LoginAsync(user.Id, user.UserName, user.Name, claims, null, cancellationToken);

        return new SignEntryTokenResult(user.Id, user.UserName, user.Name, accessToken);
    }

    /// <summary>
    /// 超级管理员只保存一条通配权限, 普通用户按 License 逐条保存
    /// </summary>
    private static List<TokenClaim> BuildPermissionClaims(UserPermissionData permission)
    {
        if (permission.SuperAdmin)
        {
            return [new TokenClaim(PermissionClaimType, AllPermission)];
        }

        return [.. permission.Licenses
            .Where(license => !license.IsNullOrWhiteSpace())
            .Select(license => new TokenClaim(PermissionClaimType, license))];
    }
}
