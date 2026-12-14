using System.Diagnostics;
using MXERP.Application.Common.Commands;
using MXERP.Application.Security;
using MXERP.Application.SignEntry.Queries;
using MXERP.Application.SignEntry.Services;
using MXERP.Domain.SignInLogs;
using Snow.DependencyInjection;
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
[TransientService]
public sealed class SignInCommandHandler : ICommandHandler<SignInCommand, SignInDto>
{
    private readonly ISignEntryTokenIssuer _tokenIssuer;
    private readonly ISignEntryRecorder _signEntryRecorder;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="tokenIssuer">令牌签发器</param>
    /// <param name="signEntryRecorder">登录入口日志记录器</param>
    public SignInCommandHandler(ISignEntryTokenIssuer tokenIssuer, ISignEntryRecorder signEntryRecorder)
    {
        _tokenIssuer = tokenIssuer;
        _signEntryRecorder = signEntryRecorder;
    }

    /// <inheritdoc />
    public async Task<SignInDto> HandleAsync(SignInCommand command, CancellationToken cancellationToken)
    {
        DateTime startedOn = DateTime.Now;
        long startedAt = Stopwatch.GetTimestamp();
        SignEntryTokenResult? result = null;
        Exception? exception = null;

        try
        {
            result = await _tokenIssuer.IssueAsync(command.UserName, command.Password, cancellationToken);
            return new SignInDto(result.Token);
        }
        catch (Exception error)
        {
            exception = error;
            throw;
        }
        finally
        {
            await _signEntryRecorder.RecordAsync(
                SignEntryTypeEnum.SignIn,
                result?.UserId,
                command.UserName,
                result?.Name,
                startedOn,
                DateTime.Now,
                (long)Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds,
                result?.Token,
                exception is null,
                exception?.Message,
                exception?.ToString());
        }
    }
}
