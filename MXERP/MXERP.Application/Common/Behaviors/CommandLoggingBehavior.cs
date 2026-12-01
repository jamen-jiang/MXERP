using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;
using MXERP.Application.CommandLogs.Commands;
using MXERP.Application.Common.Commands;
using Snow.Hangfire;
using Snow.Messaging;
using Snow.Security.Users;

namespace MXERP.Application.Common.Behaviors;

/// <summary>
/// 命令日志管道行为(对应 Java 的 CommandLoggingInterceptor)
/// <para>记录命令名称、耗时、请求/响应、异常; 只拦命令, 查询直接透传。</para>
/// <para>实现 <see cref="INoLogCommand"/> 的命令跳过(日志写入命令与登录/登出命令),
/// 避免「记录日志的命令又被记录」造成无限递归。</para>
/// <para>日志走后台任务异步落库, 失败只吞掉, 绝不影响业务(对应 Java 的 BackgroundJob.enqueue + log.warn)。</para>
/// </summary>
/// <typeparam name="TRequest">请求类型</typeparam>
/// <typeparam name="TResponse">返回值类型</typeparam>
public sealed class CommandLoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    /// <summary>
    /// 序列化选项: 忽略 null、忽略循环引用、不转义中文
    /// </summary>
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        ReferenceHandler = ReferenceHandler.IgnoreCycles,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        MaxDepth = 32,
    };

    /// <summary>
    /// 当前用户
    /// </summary>
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// HTTP 上下文(取 TraceId)
    /// </summary>
    private readonly IHttpContextAccessor _httpContextAccessor;

    /// <summary>
    /// 后台任务管理器(异步落库)
    /// </summary>
    private readonly IBackgroundJobManager _backgroundJobManager;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="currentUser">当前用户</param>
    /// <param name="httpContextAccessor">HTTP 上下文</param>
    /// <param name="backgroundJobManager">后台任务管理器</param>
    public CommandLoggingBehavior(
        ICurrentUser currentUser,
        IHttpContextAccessor httpContextAccessor,
        IBackgroundJobManager backgroundJobManager)
    {
        _currentUser = currentUser;
        _httpContextAccessor = httpContextAccessor;
        _backgroundJobManager = backgroundJobManager;
    }

    /// <inheritdoc />
    public async Task<TResponse> HandleAsync(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        // 坑点: ICommand 与 ICommand<TResponse> 是两个互不继承的兄弟接口, 两个都要判,
        // 否则「有返回值的命令」不会被识别为命令; 查询不记录日志。
        if (request is not ICommand && request is not ICommand<TResponse>)
        {
            return await next(cancellationToken);
        }

        if (request is INoLogCommand)
        {
            return await next(cancellationToken);
        }

        DateTime startedOn = DateTime.Now;
        long startTimestamp = Stopwatch.GetTimestamp();
        try
        {
            TResponse response = await next(cancellationToken);
            await WriteLogAsync(request, response, startedOn, startTimestamp, exception: null);
            return response;
        }
        catch (Exception exception)
        {
            await WriteLogAsync(request, null, startedOn, startTimestamp, exception);
            throw;
        }
    }

    /// <summary>
    /// 组装并投递命令日志(失败静默)
    /// </summary>
    /// <param name="request">命令</param>
    /// <param name="response">返回数据(可空)</param>
    /// <param name="startedOn">开始时间</param>
    /// <param name="startTimestamp">开始时间戳</param>
    /// <param name="exception">异常(可空)</param>
    private async Task WriteLogAsync(TRequest request, object? response, DateTime startedOn, long startTimestamp, Exception? exception)
    {
        try
        {
            Type requestType = request.GetType();
            string name = requestType.IsGenericType
                ? requestType.Name[..requestType.Name.IndexOf('`')]
                : requestType.Name;

            var command = new AddCommandLogCommand(
                _httpContextAccessor.HttpContext?.TraceIdentifier,
                _currentUser.Id,
                _currentUser.IsAuthenticated ? _currentUser.Name ?? _currentUser.UserName ?? string.Empty : "anonymous",
                startedOn,
                DateTime.Now,
                (long)Stopwatch.GetElapsedTime(startTimestamp).TotalMilliseconds,
                name,
                name,
                Serialize(request),
                Serialize(response),
                exception is null,
                exception is null ? null : BuildErrorMessage(exception),
                exception?.ToString());

            await _backgroundJobManager.EnqueueAsync<ICommandBus>(
                commandBus => commandBus.SendAsync(command),
                cancellationToken: CancellationToken.None);
        }
        catch
        {
            // 日志失败不能影响业务(对应 Java 的 log.warn)
        }
    }

    /// <summary>
    /// 序列化, 空对象视为 null
    /// </summary>
    /// <param name="value">待序列化对象</param>
    /// <returns>JSON 字符串(可空)</returns>
    private static string? Serialize(object? value)
    {
        if (value is null)
        {
            return null;
        }

        try
        {
            string json = JsonSerializer.Serialize(value, SerializerOptions);
            return json.Trim() == "{}" ? null : json;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// 把异常链拼成一行(命令总线 → 处理器 → 业务 → 数据库)
    /// </summary>
    /// <param name="exception">异常</param>
    /// <returns>异常链文本</returns>
    private static string BuildErrorMessage(Exception exception)
    {
        List<string> messages = [];
        Exception? current = exception;
        while (current is not null)
        {
            messages.Add($"{current.GetType().Name}: {current.Message}");
            if (ReferenceEquals(current.InnerException, current))
            {
                break;
            }

            current = current.InnerException;
        }

        return string.Join(" -> ", messages);
    }
}
