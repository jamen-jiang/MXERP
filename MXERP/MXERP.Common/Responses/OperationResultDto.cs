namespace MXERP.Common.Responses;

/// <summary>
/// 批量操作的单条结果明细。接口在统一返回结构的 data 数组里按原顺序回传。
/// </summary>
public sealed class OperationResultDto
{
    /// <summary>
    /// 该条操作是否成功。
    /// </summary>
    public bool IsSuccess { get; init; }

    /// <summary>
    /// 该条操作的提示信息。
    /// </summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>
    /// 构造一条成功明细。
    /// </summary>
    /// <param name="message">提示信息。</param>
    /// <returns>成功明细。</returns>
    public static OperationResultDto Success(string message)
    {
        return new() { IsSuccess = true, Message = message };
    }

    /// <summary>
    /// 构造一条失败明细。
    /// </summary>
    /// <param name="message">提示信息。</param>
    /// <returns>失败明细。</returns>
    public static OperationResultDto Failure(string message)
    {
        return new() { IsSuccess = false, Message = message };
    }
}
