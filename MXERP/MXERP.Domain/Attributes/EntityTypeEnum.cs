using System.ComponentModel;

namespace MXERP.Domain.Attributes;

/// <summary>
/// 属性实体类型
/// </summary>
public enum EntityTypeEnum
{
    /// <summary>
    /// 产品
    /// </summary>
    [Description("产品")]
    Spu,

    /// <summary>
    /// Sku
    /// </summary>
    [Description("Sku")]
    Sku,

    /// <summary>
    /// 销售产品
    /// </summary>
    [Description("销售产品")]
    SalesSpu,

    /// <summary>
    /// 销售Sku
    /// </summary>
    [Description("销售Sku")]
    SalesSku
}
