using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;

namespace MXERP.Web.Filters;

/// <summary>
/// 权限校验特性: 语义对齐 Java 的 <c>@PreAuthorize("@ss.hasPermi(...)")</c>。
/// <para>判定不依赖权限名册: 直接在授权过滤器里比对身份里的 permission 声明,
/// 权限名写错也只是"不通过", 不会变成服务端错误。</para>
/// <para>判定顺序: 匿名放行 → 未认证交给基类 <see cref="AuthorizeAttribute"/> 出 401 → 无权限声明不通过 →
/// 命中通配放行 → <see cref="IsAlso"/> 决定全部命中(AND)还是任一命中(OR)。</para>
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class PermissionAttribute : AuthorizeAttribute, IAsyncAuthorizationFilter
{
    /// <summary>
    /// 权限声明的类型名: 与签发令牌时的约定一致
    /// </summary>
    public const string PermissionClaimType = "permission";

    /// <summary>
    /// 通配权限: 拥有它等于拥有全部权限(超级管理员)
    /// </summary>
    public const string AllPermission = "*";

    /// <summary>
    /// Java 侧的通配权限标识
    /// </summary>
    public const string JavaAllPermission = "*:*:*";

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="permissions">权限名, 多个时按 <see cref="IsAlso"/> 组合</param>
    public PermissionAttribute(params string[] permissions)
    {
        Permissions = permissions;
    }

    /// <summary>
    /// 要求的权限名
    /// </summary>
    public string[] Permissions { get; set; }

    /// <summary>
    /// <see langword="true"/> 全部命中才放行(AND); <see langword="false"/> 任一命中即放行(OR, 默认, 与 Java hasPermi 一致)
    /// </summary>
    public bool IsAlso { get; set; }

    /// <inheritdoc />
    public Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (context.ActionDescriptor.EndpointMetadata.Any(item => item is IAllowAnonymous))
        {
            return Task.CompletedTask;
        }

        if (Permissions is null || Permissions.Length == 0)
        {
            throw Denied();
        }

        // 未认证不在这里处理: 基类是 AuthorizeAttribute, 认证中间件会先给出 401
        if (context.HttpContext.User.Identity?.IsAuthenticated != true)
        {
            return Task.CompletedTask;
        }

        HashSet<string> owned = new(StringComparer.Ordinal);
        foreach (Claim claim in context.HttpContext.User.FindAll(PermissionClaimType))
        {
            owned.Add(claim.Value);
        }

        if (owned.Count == 0)
        {
            throw Denied();
        }

        if (owned.Contains(AllPermission) || owned.Contains(JavaAllPermission))
        {
            return Task.CompletedTask;
        }

        if (IsAlso)
        {
            foreach (string permission in Permissions)
            {
                if (!owned.Contains(permission.Trim()))
                {
                    throw Denied();
                }
            }

            return Task.CompletedTask;
        }

        foreach (string permission in Permissions)
        {
            if (owned.Contains(permission.Trim()))
            {
                return Task.CompletedTask;
            }
        }

        throw Denied();
    }

    private static ApiException Denied() => new(ApiStatus.Forbidden, "没有访问权限");
}
