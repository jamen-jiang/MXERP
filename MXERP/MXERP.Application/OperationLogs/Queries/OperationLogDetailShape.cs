using OperationLogEntity = MXERP.Domain.OperationLogs.OperationLog;

namespace MXERP.Application.OperationLogs.Queries;

/// <summary>
/// 操作日志详情查询的中间形状: 单表投影, 只有实体本身(带大字段原值)
/// </summary>
public sealed class OperationLogDetailShape
{
    /// <summary>
    /// 操作日志
    /// </summary>
    public OperationLogEntity OperationLog { get; set; } = null!;
}

