using MXERP.Application.Common.Commands;
using MXERP.Application.Security;
using Snow.Messaging;

namespace MXERP.Application.SignEntry.Commands;

/// <summary>
/// 登出命令(对应 Java 的 SignOutCommand): 携带当前访问令牌, 服务端按 jti 删会话
/// </summary>
public sealed class SignOutCommand : ICommand, INoLogCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="token">访问令牌原文</param>
    public SignOutCommand(string token)
    {
        Token = token;
    }

    /// <summary>
    /// 访问令牌原文
    /// </summary>
    public string Token { get; private set; }
}

/// <summary>
/// 登出命令处理器(对应 Java 的 SignOutCommandHandler)
/// </summary>
public sealed class SignOutCommandHandler : ICommandHandler<SignOutCommand>
{
    private readonly ISignEntryTokenIssuer _tokenIssuer;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="tokenIssuer">令牌签发器</param>
    public SignOutCommandHandler(ISignEntryTokenIssuer tokenIssuer)
    {
        _tokenIssuer = tokenIssuer;
    }

    /// <inheritdoc />
    public Task HandleAsync(SignOutCommand command, CancellationToken cancellationToken)
    {
        return _tokenIssuer.SignOutAsync(command.Token, cancellationToken);
    }
}
