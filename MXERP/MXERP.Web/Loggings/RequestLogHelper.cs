using System.Globalization;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using MXERP.Application.BulkOrders.Services;
using MXERP.Application.ExternalOrderLogs.Commands;
using MXERP.Application.OperationLogs.Commands;
using MXERP.Application.RetailOrders.Queries;
using MXERP.Common.Consts;
using MXERP.Domain.ExternalOrderLogs;
using MXERP.Domain.Users;
using Snow.Exceptions;
using Snow.Hangfire;
using Snow.Messaging;
using Snow.Security.Claims;
using Snow.Security.Users;

namespace MXERP.Web.Loggings;

/// <summary>
/// 操作日志 / 外部订单日志的采集与写入(对应 Java 的 OperationLogAspect 与 ExternalOrderLogAspect)
/// </summary>
internal static class RequestLogHelper
{
    private static readonly Regex Ipv4Regex = new(
        @"^((2[0-4]\d|25[0-5]|[01]?\d\d?)\.){3}(2[0-4]\d|25[0-5]|[01]?\d\d?)$",
        RegexOptions.Compiled);

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        ReferenceHandler = ReferenceHandler.IgnoreCycles,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        MaxDepth = 32,
    };

    /// <summary>
    /// 取动作执行结果中的业务数据
    /// </summary>
    /// <param name="result">动作结果</param>
    /// <returns>业务数据, 取不到返回 null</returns>
    public static object? ResolveResult(IActionResult? result) => result switch
    {
        ObjectResult objectResult => objectResult.Value,
        JsonResult jsonResult => jsonResult.Value,
        _ => null,
    };

    /// <summary>
    /// 序列化动作入参(失败时退化为第一个非空入参)
    /// </summary>
    /// <param name="arguments">动作入参</param>
    /// <returns>JSON 文本, 无法序列化返回 null</returns>
    public static string? SerializeArguments(IDictionary<string, object?> arguments)
    {
        object?[] values = [.. arguments.Values];
        string? json = Serialize(values);
        if (json is not null)
        {
            return json;
        }

        object? first = Array.Find(values, value => value is not null);
        return first is null ? null : Serialize(first);
    }

    /// <summary>
    /// 序列化为 JSON
    /// </summary>
    /// <param name="value">待序列化对象</param>
    /// <returns>JSON 文本, 无法序列化返回 null</returns>
    public static string? Serialize(object? value)
    {
        if (value is null)
        {
            return null;
        }

        try
        {
            return JsonSerializer.Serialize(value, SerializerOptions);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// 拼接异常链(类型名 + 消息)
    /// </summary>
    /// <param name="error">异常</param>
    /// <returns>异常链文本, 无异常返回 null</returns>
    public static string? BuildErrorMessage(Exception? error)
    {
        if (error is null)
        {
            return null;
        }

        StringBuilder builder = new();
        Exception? current = error;
        while (current is not null)
        {
            if (builder.Length > 0)
            {
                builder.Append(" -> ");
            }

            builder.Append(current.GetType().Name).Append(": ").Append(current.Message);
            if (ReferenceEquals(current.InnerException, current))
            {
                break;
            }

            current = current.InnerException;
        }

        return builder.ToString();
    }

    /// <summary>
    /// 取客户端 IP(规则与 Java 的 WebUtils.getClientIp 一致)
    /// </summary>
    /// <param name="httpContext">当前 HTTP 上下文</param>
    /// <returns>客户端 IP, 非 IPv4 时统一返回 127.0.0.1</returns>
    public static string GetClientIp(HttpContext httpContext)
    {
        string result = httpContext.Request.Headers["X-Forwarded-For"].ToString();
        if (!string.IsNullOrWhiteSpace(result))
        {
            int index = result.IndexOf(',', StringComparison.Ordinal);
            if (index >= 0)
            {
                result = result[..index];
            }

            result = result.Trim();
        }

        if (string.IsNullOrWhiteSpace(result))
        {
            result = httpContext.Connection.RemoteIpAddress?.ToString() ?? string.Empty;
        }

        if (string.IsNullOrWhiteSpace(result) || result.Contains("::1", StringComparison.Ordinal))
        {
            result = "127.0.0.1";
        }

        result = result.Replace("::ffff:", "127.0.0.1", StringComparison.OrdinalIgnoreCase);
        return Ipv4Regex.IsMatch(result) ? result : "127.0.0.1";
    }

    /// <summary>
    /// 当前请求没有登录身份时, 临时切换到自动接单用户
    /// </summary>
    /// <param name="httpContext">当前 HTTP 上下文</param>
    /// <returns>还原身份用的令牌, 无需切换时返回 null</returns>
    public static async Task<IDisposable?> SwitchToAutoOrderUserAsync(HttpContext httpContext)
    {
        ICurrentUser currentUser = httpContext.RequestServices.GetRequiredService<ICurrentUser>();
        if (currentUser.Id is not null)
        {
            return null;
        }

        IUserRepository userRepository = httpContext.RequestServices.GetRequiredService<IUserRepository>();
        User? user = await userRepository.GetByUserNameAsync(UserConst.ZidongjiedanUsername, CancellationToken.None);
        if (user is null)
        {
            throw new UserFriendlyException("自动接单用户不存在: " + UserConst.ZidongjiedanUsername);
        }

        ICurrentPrincipalAccessor principalAccessor = httpContext.RequestServices.GetRequiredService<ICurrentPrincipalAccessor>();
        List<Claim> claims =
        [
            new Claim(SnowClaimTypes.UserId, user.Id.ToString(CultureInfo.InvariantCulture)),
            new Claim(SnowClaimTypes.UserName, user.UserName),
            new Claim(SnowClaimTypes.Name, user.Name),
        ];

        return principalAccessor.Change(claims);
    }

    /// <summary>
    /// 写入操作日志
    /// </summary>
    /// <param name="httpContext">当前 HTTP 上下文</param>
    /// <param name="arguments">动作入参</param>
    /// <param name="result">动作结果</param>
    /// <param name="error">动作异常</param>
    /// <param name="recordResponse">是否记录返回数据(对应 Java 注解的 value)</param>
    /// <param name="startedOn">开始时间</param>
    /// <param name="startedAt">开始时间戳(Environment.TickCount64)</param>
    /// <returns>任务</returns>
    public static async Task WriteOperationLogAsync(
        HttpContext httpContext,
        IDictionary<string, object?> arguments,
        object? result,
        Exception? error,
        bool recordResponse,
        DateTime startedOn,
        long startedAt)
    {
        try
        {
            RequestLogContext context = RequestLogContext.Create(httpContext);
            ICurrentUser currentUser = httpContext.RequestServices.GetRequiredService<ICurrentUser>();

            AddOperationLogCommand command = new(
                context.TraceId,
                currentUser.Id ?? 0L,
                currentUser.Name ?? currentUser.UserName ?? string.Empty,
                startedOn,
                DateTime.Now,
                Math.Max(0L, Environment.TickCount64 - startedAt),
                context.ApiModule,
                context.ApiName,
                context.ApiUrl,
                context.ApiMethod,
                context.Ip,
                null,
                context.UserAgent,
                context.Browser,
                context.Os,
                SerializeArguments(arguments),
                error is null && recordResponse ? Serialize(result) : null,
                error is null,
                BuildErrorMessage(error),
                error?.ToString());

            await EnqueueAsync(httpContext, command);
        }
        catch
        {
        }
    }

    /// <summary>
    /// 写入外部订单日志
    /// </summary>
    /// <param name="httpContext">当前 HTTP 上下文</param>
    /// <param name="type">外部订单类型</param>
    /// <param name="arguments">动作入参</param>
    /// <param name="result">动作结果</param>
    /// <param name="error">动作异常</param>
    /// <param name="startedOn">开始时间</param>
    /// <param name="startedAt">开始时间戳(Environment.TickCount64)</param>
    /// <returns>任务</returns>
    public static async Task WriteExternalOrderLogAsync(
        HttpContext httpContext,
        ExternalOrderLogTypeEnum type,
        IDictionary<string, object?> arguments,
        object? result,
        Exception? error,
        DateTime startedOn,
        long startedAt)
    {
        try
        {
            RequestLogContext context = RequestLogContext.Create(httpContext);
            ICurrentUser currentUser = httpContext.RequestServices.GetRequiredService<ICurrentUser>();
            ExternalOrderFields fields = ResolveExternalFields(type, arguments);

            AddExternalOrderLogCommand command = new(
                context.TraceId,
                type.ToString(),
                currentUser.Id ?? 0L,
                currentUser.Name ?? currentUser.UserName ?? string.Empty,
                startedOn,
                DateTime.Now,
                Math.Max(0L, Environment.TickCount64 - startedAt),
                fields.HKNumber,
                fields.DocumentaryBarCode,
                fields.CustomerOrderNumber,
                fields.CustomerPONumber,
                fields.OrderRef,
                fields.CustomerSerialNumber,
                context.ApiUrl,
                context.ApiMethod,
                context.Ip,
                null,
                context.UserAgent,
                context.Browser,
                context.Os,
                SerializeArguments(arguments),
                error is null ? Serialize(result) : null,
                error is null,
                BuildErrorMessage(error),
                error?.ToString());

            await EnqueueAsync(httpContext, command);
        }
        catch
        {
        }
    }

    private static async Task EnqueueAsync<TCommand>(HttpContext httpContext, TCommand command)
        where TCommand : ICommand
    {
        IBackgroundJobManager backgroundJobManager = httpContext.RequestServices.GetRequiredService<IBackgroundJobManager>();
        await backgroundJobManager.EnqueueAsync<ICommandBus>(
            commandBus => commandBus.SendAsync(command),
            cancellationToken: CancellationToken.None);
    }

    private static ExternalOrderFields ResolveExternalFields(
        ExternalOrderLogTypeEnum type,
        IDictionary<string, object?> arguments)
    {
        if (type == ExternalOrderLogTypeEnum.BulkOrder)
        {
            ExternalBulkOrderRequest? bulkOrder = FindArgument<ExternalBulkOrderRequest>(arguments);
            return bulkOrder is null
                ? ExternalOrderFields.Empty
                : new ExternalOrderFields(
                    null,
                    null,
                    bulkOrder.CustomerOrderNumber ?? string.Empty,
                    bulkOrder.CustomerOrderPONumber,
                    bulkOrder.OrderRef,
                    bulkOrder.CustomerSerialNumber);
        }

        ExternalRetailOrderRequest? retailOrder = FindArgument<ExternalRetailOrderRequest>(arguments);
        if (retailOrder is not null && !string.IsNullOrWhiteSpace(retailOrder.ORDER_NO))
        {
            return new ExternalOrderFields(
                retailOrder.HK_NUMBER,
                retailOrder.BarCode,
                retailOrder.ORDER_NO,
                retailOrder.SEQUENCE_NUM,
                null,
                null);
        }

        RetailOrderYjjdkFormat? yjjdk = FindArgument<RetailOrderYjjdkFormat>(arguments);
        return yjjdk is null
            ? ExternalOrderFields.Empty
            : new ExternalOrderFields(
                yjjdk.流水號HK,
                yjjdk.跟單條碼,
                yjjdk.客戶單號,
                null,
                null,
                yjjdk.流水號);
    }

    private static TArgument? FindArgument<TArgument>(IDictionary<string, object?> arguments)
        where TArgument : class
    {
        foreach (object? value in arguments.Values)
        {
            if (value is TArgument argument)
            {
                return argument;
            }
        }

        return null;
    }

    /// <summary>
    /// 外部订单日志的订单字段
    /// </summary>
    /// <param name="HKNumber">流水號HK</param>
    /// <param name="DocumentaryBarCode">跟单条码</param>
    /// <param name="CustomerOrderNumber">客户单号</param>
    /// <param name="CustomerPONumber">客户PO号</param>
    /// <param name="OrderRef">公司订单编号</param>
    /// <param name="CustomerSerialNumber">客户流水号</param>
    private sealed record ExternalOrderFields(
        string? HKNumber,
        string? DocumentaryBarCode,
        string CustomerOrderNumber,
        string? CustomerPONumber,
        string? OrderRef,
        string? CustomerSerialNumber)
    {
        public static ExternalOrderFields Empty { get; } = new(null, null, string.Empty, null, null, null);
    }
}
