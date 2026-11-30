using OperationLogEntity = MXERP.Domain.OperationLogs.OperationLog;

namespace MXERP.Application.OperationLogs.Queries;

/// <summary>
/// 操作日志分页查询的中间形状: 单表投影, 只有实体本身
/// <para>和 <see cref="OperationLogDetailShape"/> 分开是因为同一个 (源, 目标) 类型对只能有一套 Mapster 规则:
/// 分页不带 Request / Response / ErrorMessage / Exception 原值, 只算 Has* 标记;
/// 详情带原值(对应 Java 侧 OperationLogQueryMapper.xml 的 getPage 与 getById 两段 SQL)。</para>
/// </summary>
public sealed class OperationLogPageShape
{
    /// <summary>
    /// 操作日志
    /// </summary>
    public OperationLogEntity OperationLog { get; set; } = null!;
}

