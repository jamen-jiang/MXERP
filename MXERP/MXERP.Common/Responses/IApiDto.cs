namespace MXERP.Common.Responses;

/// <summary>
/// 统一响应信封的非泛型视图: 供包装过滤器判断一个结果是否已经是信封
/// </summary>
public interface IApiDto
{
    /// <summary>
    /// 状态码
    /// </summary>
    int Status { get; }

    /// <summary>
    /// 提示信息
    /// </summary>
    string Message { get; }

    /// <summary>
    /// 业务数据
    /// </summary>
    object? Data { get; }

    /// <summary>
    /// 是否成功
    /// </summary>
    bool IsSuccess { get; }
}
