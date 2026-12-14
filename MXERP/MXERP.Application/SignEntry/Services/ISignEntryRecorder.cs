using MXERP.Domain.SignInLogs;

namespace MXERP.Application.SignEntry.Services;

/// <summary>
/// 登录入口日志记录器: 记录登录与登出的结果, 由后台任务异步落库。
/// </summary>
public interface ISignEntryRecorder
{
    /// <summary>
    /// 记录一次登录或登出。
    /// </summary>
    /// <param name="type">入口类型</param>
    /// <param name="userId">用户Id(可空)</param>
    /// <param name="userCode">登录账号(可空)</param>
    /// <param name="userName">用户显示名(可空)</param>
    /// <param name="startedOn">开始时间</param>
    /// <param name="endedOn">结束时间</param>
    /// <param name="elapsedMilliseconds">耗时(毫秒)</param>
    /// <param name="token">访问令牌(可空)</param>
    /// <param name="isSuccess">是否成功</param>
    /// <param name="errorMessage">错误信息(可空)</param>
    /// <param name="exception">异常信息(可空)</param>
    /// <returns>日志入队任务</returns>
    Task RecordAsync(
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
        string? exception);
}
