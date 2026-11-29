using MXERP.Common.Responses;

namespace MXERP.Common.Exceptions;

/// <summary>
/// 业务异常: 与 Java 侧 ApiException 一致
/// <para>由全局异常过滤器转成 status + message 的响应信封, HTTP 状态码仍是 200。</para>
/// </summary>
public sealed class ApiException : Exception
{
    /// <summary>
    /// 构造器: 按应用程序错误处理
    /// </summary>
    /// <param name="message">提示信息</param>
    public ApiException(string message)
        : this(ApiStatus.AppError, message)
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="status">状态码</param>
    public ApiException(ApiStatus status)
        : this(status, null)
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="status">状态码</param>
    /// <param name="message">提示信息, 为空时回退到状态码名称</param>
    public ApiException(ApiStatus status, string? message)
        : base(string.IsNullOrWhiteSpace(message) ? status.GetDescription() : message)
    {
        Code = (int)status;
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="code">状态码数值</param>
    /// <param name="message">提示信息</param>
    public ApiException(int code, string message)
        : base(message)
    {
        Code = code == 0 ? (int)ApiStatus.AppError : code;
    }

    /// <summary>
    /// 状态码: 默认 98(应用程序错误)
    /// </summary>
    public int Code { get; }
}
