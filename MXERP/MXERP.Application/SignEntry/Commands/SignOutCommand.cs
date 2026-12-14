using System.Diagnostics;
using MXERP.Application.Common.Commands;
using MXERP.Application.Security;
using MXERP.Application.SignEntry.Services;
using MXERP.Domain.SignInLogs;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Users;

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
[TransientService]
public sealed class SignOutCommandHandler : ICommandHandler<SignOutCommand>
{
    private readonly ISignEntryTokenIssuer _tokenIssuer;
    private readonly ISignEntryRecorder _signEntryRecorder;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="tokenIssuer">令牌签发器</param>
    /// <param name="signEntryRecorder">登录入口日志记录器</param>
    /// <param name="currentUser">当前用户</param>
    public SignOutCommandHandler(
        ISignEntryTokenIssuer tokenIssuer,
        ISignEntryRecorder signEntryRecorder,
        ICurrentUser currentUser)
    {
        _tokenIssuer = tokenIssuer;
        _signEntryRecorder = signEntryRecorder;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    public async Task HandleAsync(SignOutCommand command, CancellationToken cancellationToken)
    {
        DateTime startedOn = DateTime.Now;
        long startedAt = Stopwatch.GetTimestamp();
        long? userId = _currentUser.Id;
        string? userCode = _currentUser.UserName;
        string? userName = _currentUser.Name;
        Exception? exception = null;

        try
        {
            await _tokenIssuer.SignOutAsync(command.Token, cancellationToken);
        }
        catch (Exception error)
        {
            exception = error;
            throw;
        }
        finally
        {
            await _signEntryRecorder.RecordAsync(
                SignEntryTypeEnum.SignOut,
                userId,
                userCode,
                userName,
                startedOn,
                DateTime.Now,
                (long)Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds,
                command.Token,
                exception is null,
                exception?.Message,
                exception?.ToString());
        }
    }
}
