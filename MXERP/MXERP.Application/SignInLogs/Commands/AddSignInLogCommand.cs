using MXERP.Application.Common.Commands;
using MXERP.Domain.SignInLogs;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SignInLogs.Commands;

/// <summary>
/// 添加登录日志命令(对应 Java 的 AddSignInLogCommand)
/// <para>实现 INoLogCommand, 避免写日志命令再次进入通用命令日志行为。</para>
/// <para>Java 在命令构造器里做 <c>Objects.requireNonNullElse(isSuccess, false)</c>, C# 用非空 bool 参数代替。</para>
/// </summary>
public sealed class AddSignInLogCommand : ICommand, INoLogCommand
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="type">登录类型</param>
    /// <param name="userId">用户Id(可空, 0 视为 null)</param>
    /// <param name="userCode">登录账号(可空)</param>
    /// <param name="userName">用户名称(可空)</param>
    /// <param name="startedTime">开始时间</param>
    /// <param name="endedTime">结束时间</param>
    /// <param name="elapsedMilliseconds">耗时(毫秒)</param>
    /// <param name="token">访问令牌摘要(可空)</param>
    /// <param name="refreshToken">刷新令牌(可空)</param>
    /// <param name="oldRefreshToken">旧刷新令牌(可空)</param>
    /// <param name="ip">IP地址(可空)</param>
    /// <param name="city">客户端地点(可空)</param>
    /// <param name="userAgent">客户端 UserAgent(可空)</param>
    /// <param name="browser">浏览器(可空)</param>
    /// <param name="os">操作系统(可空)</param>
    /// <param name="isSuccess">是否成功</param>
    /// <param name="errorMessage">错误信息(可空)</param>
    /// <param name="exception">异常信息(可空)</param>
    public AddSignInLogCommand(
        string type,
        long? userId,
        string? userCode,
        string? userName,
        DateTime startedTime,
        DateTime endedTime,
        long elapsedMilliseconds,
        string? token,
        string? refreshToken,
        string? oldRefreshToken,
        string? ip,
        string? city,
        string? userAgent,
        string? browser,
        string? os,
        bool isSuccess,
        string? errorMessage,
        string? exception)
    {
        Type = type;
        UserId = userId;
        UserCode = userCode;
        UserName = userName;
        StartedTime = startedTime;
        EndedTime = endedTime;
        ElapsedMilliseconds = elapsedMilliseconds;
        Token = token;
        RefreshToken = refreshToken;
        OldRefreshToken = oldRefreshToken;
        Ip = ip;
        City = city;
        UserAgent = userAgent;
        Browser = browser;
        Os = os;
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
        Exception = exception;
    }

    /// <summary>
    /// 登录类型
    /// </summary>
    public string Type { get; private set; }

    /// <summary>
    /// 用户Id(可空)
    /// </summary>
    public long? UserId { get; private set; }

    /// <summary>
    /// 登录账号(可空)
    /// </summary>
    public string? UserCode { get; private set; }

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
    /// 访问令牌摘要(可空)
    /// </summary>
    public string? Token { get; private set; }

    /// <summary>
    /// 刷新令牌(可空)
    /// </summary>
    public string? RefreshToken { get; private set; }

    /// <summary>
    /// 旧刷新令牌(可空)
    /// </summary>
    public string? OldRefreshToken { get; private set; }

    /// <summary>
    /// IP地址(可空)
    /// </summary>
    public string? Ip { get; private set; }

    /// <summary>
    /// 客户端地点(可空)
    /// </summary>
    public string? City { get; private set; }

    /// <summary>
    /// 客户端 UserAgent(可空)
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
/// 添加登录日志处理器
/// </summary>
[TransientService]
public sealed class AddSignInLogCommandHandler : ICommandHandler<AddSignInLogCommand>
{
    private readonly ISignInLogRepository _repository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="repository">登录日志仓储</param>
    public AddSignInLogCommandHandler(ISignInLogRepository repository)
    {
        _repository = repository;
    }

    /// <inheritdoc />
    public async Task HandleAsync(AddSignInLogCommand command, CancellationToken cancellationToken)
    {
        var model = new SignInLog(
            command.Type,
            command.UserId,
            command.UserCode,
            command.UserName,
            command.StartedTime,
            command.EndedTime,
            command.ElapsedMilliseconds,
            command.Token,
            command.RefreshToken,
            command.OldRefreshToken,
            command.Ip,
            command.City,
            command.UserAgent,
            command.Browser,
            command.Os,
            command.IsSuccess,
            command.ErrorMessage,
            command.Exception);

        await _repository.InsertAsync(model, autoSave: true, cancellationToken: cancellationToken);
    }
}
