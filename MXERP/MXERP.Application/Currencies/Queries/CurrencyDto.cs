using Snow.Application.Dtos;

namespace MXERP.Application.Currencies.Queries;

/// <summary>
/// 币种响应: 与 Java 侧 CurrencyResponse 字段一致
/// <para>继承 <see cref="AuditedEntityDto"/>: 主键与创建/更新审计字段全部由基类提供, 这里只声明业务字段。</para>
/// </summary>
public sealed class CurrencyDto : AuditedEntityDto
{
    /// <summary>
    /// 币种代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 币种名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 币种符号
    /// </summary>
    public string Symbol { get; set; } = string.Empty;

    /// <summary>
    /// 汇率
    /// </summary>
    public decimal AcceptRate { get; set; }

    /// <summary>
    /// 调整率
    /// </summary>
    public decimal AdjustRate { get; set; }

    /// <summary>
    /// 是否本位币
    /// </summary>
    public bool IsStandard { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnable { get; set; }
}
