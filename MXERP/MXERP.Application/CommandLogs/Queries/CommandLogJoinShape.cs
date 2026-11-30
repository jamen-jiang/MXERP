using MXERP.Domain.CommandLogs;
using MXERP.Domain.OperationLogs;

namespace MXERP.Application.CommandLogs.Queries;

/// <summary>
/// 命令日志详情查询的中间形状: 命令日志左连接操作日志
/// <para>操作日志只用于补接口模块/名称/地址, 可能为空(命令没经过 HTTP 入口)。</para>
/// </summary>
public sealed class CommandLogJoinShape
{
    /// <summary>
    /// 命令日志
    /// </summary>
    public CommandLog CommandLog { get; set; } = null!;

    /// <summary>
    /// 操作日志(可空)
    /// </summary>
    public OperationLog? OperationLog { get; set; }
}
