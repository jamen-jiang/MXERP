using System.Net;
using System.Text.Json.Serialization;

namespace MXERP.Common.Responses;

/// <summary>
/// 统一响应信封: 与 Java 侧 ApiDataResponse 结构一致
/// <para>字段名必须是 status / message / data / results / isSuccess —— 前端 alova 的 onSuccess 直接 switch 这几个字段。</para>
/// </summary>
/// <typeparam name="T">业务数据类型</typeparam>
public sealed class ApiDto<T>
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
    /// <para>显式声明永不忽略: Snow 的 ISnowJsonSerializer 默认忽略 null, 不加这条的话失败信封会少掉 data 字段,
    /// 与 MVC 成功信封的 data:null 形状不一致。</para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public T? Data { get; init; }

    /// <summary>
    /// 逐条操作结果: 批量/导入类接口用它回传每一行的成败, 普通接口不输出该字段
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<OperationResultDto>? Results { get; init; }

    /// <summary>
    /// 是否成功
    /// </summary>
    public bool IsSuccess => Status == (int)HttpStatusCode.OK;

    /// <summary>
    /// 成功(带数据)
    /// </summary>
    /// <param name="data">业务数据</param>
    /// <returns>响应信封</returns>
    public static ApiDto<T> Success(T? data)
    {
        return new ApiDto<T>
        {
            Status = (int)HttpStatusCode.OK,
            Message = "成功",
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
                ? string.Empty
                : message,
        };
    }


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
    /// 判断一个值是否已经是响应信封: 结果过滤器据此避免二次包装
    /// </summary>
    /// <param name="value">动作返回值</param>
    /// <returns>是 ApiDto 信封时返回 true</returns>
    public static bool IsApiDto(object? value)
    {
        return value is not null
            && value.GetType() is { IsGenericType: true } type
            && type.GetGenericTypeDefinition() == typeof(ApiDto<>);
    }
}
