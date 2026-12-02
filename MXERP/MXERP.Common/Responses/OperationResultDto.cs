namespace MXERP.Common.Responses;

/// <summary>
/// 操作结果明细: 批量/导入类接口在信封的 results 里逐条回传
/// </summary>
public sealed class OperationResultDto
{
    /// <summary>
    /// 是否成功
    /// </summary>
    public bool IsSuccess { get; init; }

    /// <summary>
    /// 提示信息
    /// </summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>
    /// 成功结果
    /// </summary>
    /// <param name="message">提示信息</param>
    /// <returns>结果明细</returns>
    public static OperationResultDto Success(string message)
    {
        return new OperationResultDto
        {
            IsSuccess = true,
            Message = message,
        };
    }

    /// <summary>
    /// 失败结果
    /// </summary>
    /// <param name="message">提示信息</param>
    /// <returns>结果明细</returns>
    public static OperationResultDto Failure(string message)
    {
        return new OperationResultDto
        {
            IsSuccess = false,
            Message = message,
        };
    }
}
