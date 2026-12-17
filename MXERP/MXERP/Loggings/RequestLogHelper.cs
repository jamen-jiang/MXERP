using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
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
using Snow.Users;

namespace MXERP.Loggings;

/// <summary>
/// 操作日志 / 外部订单日志的采集与写入(对应 Java 的 OperationLogAspect 与 ExternalOrderLogAspect)
/// </summary>
internal static class RequestLogHelper
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        ReferenceHandler = ReferenceHandler.IgnoreCycles,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        MaxDepth = 32,
    };

    private static readonly JsonSerializerOptions RequestDeserializationOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
    };

    /// <summary>
    /// 请求参数在 <see cref="HttpContext.Items"/> 中的缓存键
    /// </summary>
    public const string RequestParametersItemKey = "MXERP.Loggings.RequestParameters";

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
    /// 取请求参数文本(优先使用资源过滤器在模型绑定前缓存的文本)
    /// </summary>
    /// <param name="httpContext">当前 HTTP 上下文</param>
    /// <returns>请求参数文本, 读取失败返回 null</returns>
    public static async Task<string?> GetRequestParametersAsync(HttpContext httpContext)
    {
        if (httpContext.Items.TryGetValue(RequestParametersItemKey, out object? value) && value is string text)
        {
            return text;
        }

        try
        {
            return await httpContext.GetRequestParametersStringAsync();
        }
        catch
        {
            return null;
        }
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

        var builder = new StringBuilder();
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
    /// 当前请求没有登录身份时, 查询自动接单用户并构造身份声明
    /// </summary>
    /// <param name="httpContext">当前 HTTP 上下文</param>
    /// <returns>自动接单用户的声明; 已有登录身份时返回 null</returns>
    /// <remarks>这里只加载身份, 不调用 Change。AsyncLocal 的身份切换必须由调用方在自己的执行上下文中同步进行。</remarks>
    public static async Task<IReadOnlyCollection<Claim>?> GetAutoOrderUserClaimsAsync(HttpContext httpContext)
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
            throw new UserFriendlyException($"自动接单用户不存在: {UserConst.ZidongjiedanUsername}");
        }

        List<Claim> claims =
        [
            new Claim(SnowClaimTypes.UserId, user.Id.ToString()),
            new Claim(SnowClaimTypes.UserName, user.UserName),
            new Claim(SnowClaimTypes.Name, user.Name),
        ];

        return claims;
    }

    /// <summary>
    /// 写入操作日志
    /// </summary>
    /// <param name="httpContext">当前 HTTP 上下文</param>
    /// <param name="requestParameters">请求参数文本</param>
    /// <param name="result">动作结果</param>
    /// <param name="error">动作异常</param>
    /// <param name="recordResponse">是否记录返回数据(对应 Java 注解的 value)</param>
    /// <param name="startedOn">开始时间</param>
    /// <param name="startedAt">开始时间戳(Environment.TickCount64)</param>
    /// <returns>任务</returns>
    public static async Task WriteOperationLogAsync(
        HttpContext httpContext,
        string? requestParameters,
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

            var command = new AddOperationLogCommand(
                context.TraceId,
                currentUser.Id ?? 0,
                currentUser.Name ?? currentUser.UserName ?? string.Empty,
                startedOn,
                DateTime.Now,
                Math.Max(0, Environment.TickCount64 - startedAt),
                context.ApiModule,
                context.ApiName,
                context.ApiUrl,
                context.ApiMethod,
                context.Ip,
                null,
                context.UserAgent,
                context.Browser,
                context.Os,
                requestParameters,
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
    /// <param name="requestParameters">请求参数文本</param>
    /// <param name="result">动作结果</param>
    /// <param name="error">动作异常</param>
    /// <param name="startedOn">开始时间</param>
    /// <param name="startedAt">开始时间戳(Environment.TickCount64)</param>
    /// <returns>任务</returns>
    public static async Task WriteExternalOrderLogAsync(
        HttpContext httpContext,
        ExternalOrderLogTypeEnum type,
        string? requestParameters,
        object? result,
        Exception? error,
        DateTime startedOn,
        long startedAt)
    {
        try
        {
            RequestLogContext context = RequestLogContext.Create(httpContext);
            ICurrentUser currentUser = httpContext.RequestServices.GetRequiredService<ICurrentUser>();
            ExternalOrderFields fields = ResolveExternalFields(type, requestParameters);

            var command = new AddExternalOrderLogCommand(
                context.TraceId,
                type.ToString(),
                currentUser.Id ?? 0,
                currentUser.Name ?? currentUser.UserName ?? string.Empty,
                startedOn,
                DateTime.Now,
                Math.Max(0, Environment.TickCount64 - startedAt),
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
                requestParameters,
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
        string? requestParameters)
    {
        if (type == ExternalOrderLogTypeEnum.BulkOrder)
        {
            ExternalBulkOrderRequest? bulkOrder = DeserializeRequest<ExternalBulkOrderRequest>(requestParameters);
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

        ExternalRetailOrderRequest? retailOrder = DeserializeRequest<ExternalRetailOrderRequest>(requestParameters);
        if (retailOrder is not null && !retailOrder.ORDER_NO.IsNullOrWhiteSpace())
        {
            return new ExternalOrderFields(
                retailOrder.HK_NUMBER,
                retailOrder.BarCode,
                retailOrder.ORDER_NO,
                retailOrder.SEQUENCE_NUM,
                null,
                null);
        }

        RetailOrderYjjdkFormat? yjjdk = DeserializeRequest<RetailOrderYjjdkFormat>(requestParameters);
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

    private static TRequest? DeserializeRequest<TRequest>(string? requestParameters)
        where TRequest : class
    {
        if (string.IsNullOrWhiteSpace(requestParameters))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<TRequest>(requestParameters, RequestDeserializationOptions);
        }
        catch
        {
            return null;
        }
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
        /// <summary>
        /// 空字段实例
        /// </summary>
        public static ExternalOrderFields Empty { get; } = new(null, null, string.Empty, null, null, null);
    }
}
