namespace MXERP.Common.Responses;

/// <summary>
/// 统一响应信封: 与 Java 侧 ApiDataResponse 结构一致
/// <para>字段名必须是 status / message / data / isSuccess —— 前端 alova 的 onSuccess 直接 switch 这几个字段。</para>
/// </summary>
/// <typeparam name="T">业务数据类型</typeparam>
public sealed class ApiDto<T> : IApiDto
{
    /// <summary>
    /// 状态码
    /// </summary>
    public int Status { get; init; }

    /// <summary>
    /// 提示信息
    /// </summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>
    /// 业务数据
    /// </summary>
    public T? Data { get; init; }

    /// <summary>
    /// 是否成功
    /// </summary>
    public bool IsSuccess => Status == (int)ApiStatus.Success;

    /// <inheritdoc />
    object? IApiDto.Data => Data;

    /// <summary>
    /// 成功(带数据)
    /// </summary>
    /// <param name="data">业务数据</param>
    /// <returns>响应信封</returns>
    public static ApiDto<T> Success(T? data)
    {
        return new ApiDto<T>
        {
            Status = (int)ApiStatus.Success,
            Message = ApiStatus.Success.GetDescription(),
            Data = data,
        };
    }

    /// <summary>
    /// 成功(无数据)
    /// </summary>
    /// <returns>响应信封</returns>
    public static ApiDto<T> Success() => Success(default);

    /// <summary>
    /// 失败
    /// </summary>
    /// <param name="status">状态码</param>
    /// <param name="message">提示信息, 为空时回退到状态码名称</param>
    /// <returns>响应信封</returns>
    public static ApiDto<T> Error(int status, string? message)
    {
        return new ApiDto<T>
        {
            Status = status,
            Message = string.IsNullOrWhiteSpace(message)
                ? (Enum.IsDefined(typeof(ApiStatus), status) ? ((ApiStatus)status).GetDescription() : string.Empty)
                : message,
        };
    }

    /// <summary>
    /// 失败
    /// </summary>
    /// <param name="status">状态码</param>
    /// <param name="message">提示信息, 为空时回退到状态码名称</param>
    /// <returns>响应信封</returns>
    public static ApiDto<T> Error(ApiStatus status, string? message) => Error((int)status, message);
}

/// <summary>
/// 统一响应信封的非泛型工厂: 过滤器的返回类型在编译期未知时用它
/// </summary>
public static class ApiDto
{
    /// <summary>
    /// 成功(带数据)
    /// </summary>
    /// <param name="data">业务数据</param>
    /// <returns>响应信封</returns>
    public static ApiDto<object> Success(object? data) => ApiDto<object>.Success(data);

    /// <summary>
    /// 成功(无数据)
    /// </summary>
    /// <returns>响应信封</returns>
    public static ApiDto<object> Success() => ApiDto<object>.Success();

    /// <summary>
    /// 失败
    /// </summary>
    /// <param name="status">状态码</param>
    /// <param name="message">提示信息</param>
    /// <returns>响应信封</returns>
    public static ApiDto<object> Error(int status, string? message) => ApiDto<object>.Error(status, message);

    /// <summary>
    /// 失败
    /// </summary>
    /// <param name="status">状态码</param>
    /// <param name="message">提示信息</param>
    /// <returns>响应信封</returns>
    public static ApiDto<object> Error(ApiStatus status, string? message) => ApiDto<object>.Error(status, message);
}
