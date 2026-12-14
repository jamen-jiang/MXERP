using MXERP.Application.Common.Commands;
using MXERP.Domain.ExternalOrderLogs;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.ExternalOrderLogs.Commands;

/// <summary>
/// 添加外部订单日志命令(对应 Java 的 AddExternalOrderLogCommand)
/// <para>Java 侧实现 NoLogCommand(写日志的命令本身不再被日志拦截器记录), C# 侧没有对应的拦截器, 不声明。</para>
/// </summary>
public sealed class AddExternalOrderLogCommand : ICommand, INoLogCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="traceId">TraceId(可空)</param>
    /// <param name="type">类型</param>
    /// <param name="userId">用户Id(可空)</param>
    /// <param name="userName">用户名称(可空)</param>
    /// <param name="startedTime">开始时间</param>
    /// <param name="endedTime">结束时间</param>
    /// <param name="elapsedMilliseconds">耗时(毫秒)</param>
    /// <param name="hkNumber">流水號HK(可空)</param>
    /// <param name="documentaryBarCode">跟单条码(可空)</param>
    /// <param name="customerOrderNumber">客户单号</param>
    /// <param name="customerPONumber">客户PO号(可空)</param>
    /// <param name="orderRef">公司订单编号(可空)</param>
    /// <param name="customerSerialNumber">客户流水号(可空)</param>
    /// <param name="apiUrl">接口地址</param>
    /// <param name="apiMethod">接口提交方法</param>
    /// <param name="ip">IP地址(可空)</param>
    /// <param name="city">客户端地点(可空)</param>
    /// <param name="userAgent">客户端UserAgent(可空)</param>
    /// <param name="browser">浏览器(可空)</param>
    /// <param name="os">操作系统(可空)</param>
    /// <param name="request">请求数据(可空)</param>
    /// <param name="response">返回数据(可空)</param>
    /// <param name="isSuccess">是否成功</param>
    /// <param name="errorMessage">错误信息(可空)</param>
    /// <param name="exception">异常信息(可空)</param>
    public AddExternalOrderLogCommand(
        string? traceId,
        string type,
        long? userId,
        string? userName,
        DateTime startedTime,
        DateTime endedTime,
        long elapsedMilliseconds,
        string? hkNumber,
        string? documentaryBarCode,
        string customerOrderNumber,
        string? customerPONumber,
        string? orderRef,
        string? customerSerialNumber,
        string apiUrl,
        string apiMethod,
        string? ip,
        string? city,
        string? userAgent,
        string? browser,
        string? os,
        string? request,
        string? response,
        bool isSuccess,
        string? errorMessage,
        string? exception)
    {
        TraceId = traceId;
        Type = type;
        UserId = userId;
        UserName = userName;
        StartedTime = startedTime;
        EndedTime = endedTime;
        ElapsedMilliseconds = elapsedMilliseconds;
        HKNumber = hkNumber;
        DocumentaryBarCode = documentaryBarCode;
        CustomerOrderNumber = customerOrderNumber;
        CustomerPONumber = customerPONumber;
        OrderRef = orderRef;
        CustomerSerialNumber = customerSerialNumber;
        ApiUrl = apiUrl;
        ApiMethod = apiMethod;
        Ip = ip;
        City = city;
        UserAgent = userAgent;
        Browser = browser;
        Os = os;
        Request = request;
        Response = response;
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
        Exception = exception;
    }

    /// <summary>
    /// TraceId(可空)
    /// </summary>
    public string? TraceId { get; private set; }

    /// <summary>
    /// 类型
    /// </summary>
    public string Type { get; private set; }

    /// <summary>
    /// 用户Id(可空)
    /// </summary>
    public long? UserId { get; private set; }

    /// <summary>
    /// 用户名称(可空)
    /// </summary>
    public string? UserName { get; private set; }

    /// <summary>
    /// 开始时间
    /// </summary>
    public DateTime StartedTime { get; private set; }

    /// <summary>
    /// 结束时间
    /// </summary>
    public DateTime EndedTime { get; private set; }

    /// <summary>
    /// 耗时(毫秒)
    /// </summary>
    public long ElapsedMilliseconds { get; private set; }

    /// <summary>
    /// 流水號HK(可空)
    /// </summary>
    public string? HKNumber { get; private set; }

    /// <summary>
    /// 跟单条码(可空)
    /// </summary>
    public string? DocumentaryBarCode { get; private set; }

    /// <summary>
    /// 客户单号
    /// </summary>
    public string CustomerOrderNumber { get; private set; }

    /// <summary>
    /// 客户PO号(可空)
    /// </summary>
    public string? CustomerPONumber { get; private set; }

    /// <summary>
    /// 公司订单编号(可空)
    /// </summary>
    public string? OrderRef { get; private set; }

    /// <summary>
    /// 客户流水号(可空)
    /// </summary>
    public string? CustomerSerialNumber { get; private set; }

    /// <summary>
    /// 接口地址
    /// </summary>
    public string ApiUrl { get; private set; }

    /// <summary>
    /// 接口提交方法
    /// </summary>
    public string ApiMethod { get; private set; }

    /// <summary>
    /// IP地址(可空)
    /// </summary>
    public string? Ip { get; private set; }

    /// <summary>
    /// 客户端地点(可空)
    /// </summary>
    public string? City { get; private set; }

    /// <summary>
    /// 客户端UserAgent(可空)
    /// </summary>
    public string? UserAgent { get; private set; }

    /// <summary>
    /// 浏览器(可空)
    /// </summary>
    public string? Browser { get; private set; }

    /// <summary>
    /// 操作系统(可空)
    /// </summary>
    public string? Os { get; private set; }

    /// <summary>
    /// 请求数据(可空)
    /// </summary>
    public string? Request { get; private set; }

    /// <summary>
    /// 返回数据(可空)
    /// </summary>
    public string? Response { get; private set; }

    /// <summary>
    /// 是否成功
    /// </summary>
    public bool IsSuccess { get; private set; }

    /// <summary>
    /// 错误信息(可空)
    /// </summary>
    public string? ErrorMessage { get; private set; }

    /// <summary>
    /// 异常信息(可空)
    /// </summary>
    public string? Exception { get; private set; }
}

/// <summary>
/// 添加外部订单日志处理器
/// </summary>
[TransientService]
public sealed class AddExternalOrderLogCommandHandler : ICommandHandler<AddExternalOrderLogCommand>
{
    private readonly IExternalOrderLogRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">外部订单日志仓储</param>
    public AddExternalOrderLogCommandHandler(IExternalOrderLogRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(AddExternalOrderLogCommand command, CancellationToken cancellationToken)
    {
        var model = new ExternalOrderLog(
            command.TraceId,
            command.Type,
            command.UserId,
            command.UserName,
            command.StartedTime,
            command.EndedTime,
            command.ElapsedMilliseconds,
            command.HKNumber,
            command.DocumentaryBarCode,
            command.CustomerOrderNumber,
            command.CustomerPONumber,
            command.OrderRef,
            command.CustomerSerialNumber,
            command.ApiUrl,
            command.ApiMethod,
            command.Ip,
            command.City,
            command.UserAgent,
            command.Browser,
            command.Os,
            command.Request,
            command.Response,
            command.IsSuccess,
            command.ErrorMessage,
            command.Exception);

        await _repository.InsertAsync(model, autoSave: true, cancellationToken: cancellationToken);
    }
}
