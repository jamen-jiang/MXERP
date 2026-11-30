using MXERP.Domain.CommandLogs;
using MXERP.Domain.OperationLogs;

namespace MXERP.Application.CommandLogs.Queries;

/// <summary>
/// 命令日志分页查询的中间形状: 命令日志左连接操作日志
/// <para>与 <see cref="CommandLogJoinShape"/> 结构相同, 但映射到 DTO 时只算 Has* 标记、不带大字段内容,
/// 所以单独一个形状对应单独一条映射规则。</para>
/// </summary>
public sealed class CommandLogPageShape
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
