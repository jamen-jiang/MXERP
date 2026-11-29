using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MXERP.Application.SignEntry.Commands;
using MXERP.Application.SignEntry.Queries;
using Snow.Messaging;

namespace MXERP.Web.Controllers;

/// <summary>
/// 认证管理: 路由与参数形状对齐 Java 侧 SignEntryController(@RequestMapping("/SignEntry"))
/// <para>登录必须匿名可访问; 登出需要带上有效令牌, 由基类的 <c>[Authorize]</c> 兜底, 服务端按当前令牌的 jti 删会话。</para>
/// </summary>
[Tags("认证管理")]
public sealed class SignEntryController : ApiControllerBase
{
    private const string BearerPrefix = "Bearer ";

    private readonly ICommandBus _commandBus;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    public SignEntryController(ICommandBus commandBus)
    {
        _commandBus = commandBus;
    }

    /// <summary>
    /// 登录
    /// </summary>
    /// <param name="command">登录命令(账号与密码)</param>
    /// <returns>访问令牌</returns>
    [EndpointSummary("登录")]
    [AllowAnonymous]
    [HttpPost]
    public Task<SignInDto> SignIn([FromBody] SignInCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);

        return _commandBus.SendAsync(command);
    }

    /// <summary>
    /// 登出: 吊销当前请求携带的访问令牌
    /// <para>不需要入参: 令牌就在 <c>Authorization</c> 头里, 服务端解出 jti 删掉会话, 之后同一个令牌再用就是 401。</para>
    /// </summary>
    /// <returns>表示登出过程的任务</returns>
    [EndpointSummary("登出")]
    [HttpPost]
    public new Task SignOut()
    {
        return _commandBus.SendAsync(new SignOutCommand(GetAccessToken()));
    }

    /// <summary>
    /// 从 <c>Authorization</c> 头里取访问令牌: 支持 <c>Bearer xxx</c> 与裸令牌两种写法
    /// </summary>
    /// <returns>令牌原文, 取不到返回空串</returns>
    private string GetAccessToken()
    {
        string? header = Request.Headers.Authorization;
        if (string.IsNullOrWhiteSpace(header))
        {
            return string.Empty;
        }

        return header.StartsWith(BearerPrefix, System.StringComparison.OrdinalIgnoreCase)
            ? header[BearerPrefix.Length..].Trim()
            : header.Trim();
    }
}
