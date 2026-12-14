using MXERP.Application.Common.Commands;
using MXERP.Domain.CommandLogs;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.CommandLogs.Commands;

/// <summary>
/// 添加命令日志命令(对应 Java 的 AddCommandLogCommand)
/// <para>实现 NoLogCommand(对应 C# 的 INoLogCommand): 写日志的命令本身不再被命令日志行为记录, 避免无限递归。</para>
/// <para>userId 为 0 时连同 userName 一起置 null: Java 在命令构造器里做, C# 放在领域基类
/// <c>LogAggregateRoot</c> 的构造器里统一处理, 这里不再重复。</para>
/// </summary>
public sealed class AddCommandLogCommand : ICommand, INoLogCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="traceId">TraceId(可空)</param>
    /// <param name="userId">用户Id(可空, 0 视为 null)</param>
    /// <param name="userName">用户名称(可空)</param>
    /// <param name="startedTime">开始时间</param>
    /// <param name="endedTime">结束时间</param>
    /// <param name="elapsedMilliseconds">耗时(毫秒)</param>
    /// <param name="name">命令名称</param>
    /// <param name="typeName">命令类型名称</param>
    /// <param name="request">请求数据(可空)</param>
    /// <param name="response">返回数据(可空)</param>
    /// <param name="isSuccess">是否成功</param>
    /// <param name="errorMessage">错误信息(可空)</param>
    /// <param name="exception">异常信息(可空)</param>
    public AddCommandLogCommand(
        string? traceId,
        long? userId,
        string? userName,
        DateTime startedTime,
        DateTime endedTime,
        long elapsedMilliseconds,
        string name,
        string typeName,
        string? request,
        string? response,
        bool isSuccess,
        string? errorMessage,
        string? exception)
    {
        TraceId = traceId;
        UserId = userId;
        UserName = userName;
        StartedTime = startedTime;
        EndedTime = endedTime;
        ElapsedMilliseconds = elapsedMilliseconds;
        Name = name;
        TypeName = typeName;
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
    /// 命令名称
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// 命令类型名称
    /// </summary>
    public string TypeName { get; private set; }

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
/// 添加命令日志处理器
/// </summary>
[TransientService]
public sealed class AddCommandLogCommandHandler : ICommandHandler<AddCommandLogCommand>
{
    private readonly ICommandLogRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">命令日志仓储</param>
    public AddCommandLogCommandHandler(ICommandLogRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(AddCommandLogCommand command, CancellationToken cancellationToken)
    {
        var model = new CommandLog(
            command.TraceId,
            command.UserId,
            command.UserName,
            command.StartedTime,
            command.EndedTime,
            command.ElapsedMilliseconds,
            command.Name,
            command.TypeName,
            command.Request,
            command.Response,
            command.IsSuccess,
            command.ErrorMessage,
            command.Exception);

        await _repository.InsertAsync(model, autoSave: true, cancellationToken: cancellationToken);
    }
}
