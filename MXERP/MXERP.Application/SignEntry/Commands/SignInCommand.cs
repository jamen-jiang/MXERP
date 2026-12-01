using MXERP.Application.Common.Commands;
using MXERP.Application.Security;
using MXERP.Application.SignEntry.Queries;
using Snow.Messaging;

namespace MXERP.Application.SignEntry.Commands;

/// <summary>
/// 登录命令(对应 Java 的 SignInCommand)
/// </summary>
public sealed class SignInCommand : ICommand<SignInDto>, INoLogCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="userName">账号</param>
    /// <param name="password">密码</param>
    public SignInCommand(string userName, string password)
    {
        UserName = userName;
        Password = password;
    }

    /// <summary>
    /// 账号
    /// </summary>
    public string UserName { get; private set; }

    /// <summary>
    /// 密码
    /// </summary>
    public string Password { get; private set; }
}

/// <summary>
/// 登录命令处理器(对应 Java 的 SignInCommandHandler)
/// </summary>
public sealed class SignInCommandHandler : ICommandHandler<SignInCommand, SignInDto>
{
    private readonly ISignEntryTokenIssuer _tokenIssuer;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="tokenIssuer">令牌签发器</param>
    public SignInCommandHandler(ISignEntryTokenIssuer tokenIssuer)
    {
        _tokenIssuer = tokenIssuer;
    }

    /// <inheritdoc />
    public Task<SignInDto> HandleAsync(SignInCommand command, CancellationToken cancellationToken)
    {
        return _tokenIssuer.IssueAsync(command.UserName, command.Password, cancellationToken);
    }
}
