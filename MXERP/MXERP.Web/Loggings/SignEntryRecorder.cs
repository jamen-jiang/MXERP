using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using MXERP.Application.SignEntry.Services;
using MXERP.Application.SignInLogs.Commands;
using MXERP.Domain.SignInLogs;
using Snow.DependencyInjection;
using Snow.Hangfire;
using Snow.Messaging;

namespace MXERP.Web.Loggings;

/// <summary>
/// 登录入口日志记录器: 在请求线程内快照客户端信息, 再通过后台任务写入 SignInLog。
/// <para>访问令牌只保存 SHA-256 摘要, 避免日志泄露可登录凭证, 也避免长令牌超过数据库字段。</para>
/// <para>只发送登录与登出日志命令, 不参与刷新令牌流程。</para>
/// </summary>
[ScopedService]
public sealed class SignEntryRecorder : ISignEntryRecorder
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IBackgroundJobManager _backgroundJobManager;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="httpContextAccessor">HTTP上下文访问器</param>
    /// <param name="backgroundJobManager">后台任务管理器</param>
    public SignEntryRecorder(IHttpContextAccessor httpContextAccessor, IBackgroundJobManager backgroundJobManager)
    {
        _httpContextAccessor = httpContextAccessor;
        _backgroundJobManager = backgroundJobManager;
    }

    /// <inheritdoc />
    public async Task RecordAsync(
        SignEntryTypeEnum type,
        long? userId,
        string? userCode,
        string? userName,
        DateTime startedOn,
        DateTime endedOn,
        long elapsedMilliseconds,
        string? token,
        bool isSuccess,
        string? errorMessage,
        string? exception)
    {
        try
        {
            HttpContext? httpContext = _httpContextAccessor.HttpContext;
            RequestLogContext? context = httpContext is null ? null : RequestLogContext.Create(httpContext);

            // 请求上下文必须在请求线程内快照, 后台任务中不能再访问 HttpContext。
            var command = new AddSignInLogCommand(
                type.ToString(),
                userId,
                userCode,
                userName,
                startedOn,
                endedOn,
                elapsedMilliseconds,
                HashToken(token),
                refreshToken: null,
                oldRefreshToken: null,
                context?.Ip,
                city: null,
                context?.UserAgent,
                context?.Browser,
                context?.Os,
                isSuccess,
                errorMessage,
                exception);

            await _backgroundJobManager.EnqueueAsync<ICommandBus>(
                commandBus => commandBus.SendAsync(command),
                cancellationToken: CancellationToken.None);
        }
        catch
        {
            // 日志采集或入队失败不能改变登录、登出结果, 也不能覆盖原业务异常。
        }
    }

    private static string? HashToken(string? token)
    {
        if (string.IsNullOrEmpty(token))
        {
            return null;
        }

        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token))).ToLowerInvariant();
    }
}
