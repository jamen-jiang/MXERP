using Snow.Application.Dtos;

namespace MXERP.Application.Suppliers.Queries;

/// <summary>
/// 供应商响应: 与 Java 侧 SupplierResponse 字段一致
/// <para>继承 <see cref="AuditedEntityDto"/>: 主键与创建/更新审计字段由基类提供, 这里只声明业务字段。</para>
/// <para><see cref="TaxRateCode"/>/<see cref="TaxRateName"/> 不在聚合上, 由查询服务 JOIN 税率表填进来。</para>
/// </summary>
public sealed class SupplierDto : AuditedEntityDto
{
    /// <summary>
    /// 供应商代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 供应商旧代码(可空)
    /// </summary>
    public string? OldCode { get; set; }

    /// <summary>
    /// 供应商名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 数字代码(可空)
    /// </summary>
    public string? Number { get; set; }

    /// <summary>
    /// 供应商简称(可空)
    /// </summary>
    public string? ShortName { get; set; }

    /// <summary>
    /// 地址(可空)
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// 电话号码(可空)
    /// </summary>
    public string? Telephone { get; set; }

    /// <summary>
    /// 传真(可空)
    /// </summary>
    public string? Fax { get; set; }

    /// <summary>
    /// 邮箱(可空)
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// 负责人(可空)
    /// </summary>
    public string? ContactPerson { get; set; }

    /// <summary>
    /// 税率Id(可空)
    /// </summary>
    public long? TaxRateId { get; set; }

    /// <summary>
    /// 税率代码
    /// </summary>
    public string TaxRateCode { get; set; } = string.Empty;

    /// <summary>
    /// 税率名称
    /// </summary>
    public string TaxRateName { get; set; } = string.Empty;

    /// <summary>
    /// 支付方式(可空)
    /// </summary>
    public string? PayMode { get; set; }

    /// <summary>
    /// 交货方式(可空)
    /// </summary>
    public string? DeliveryMode { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }
}
