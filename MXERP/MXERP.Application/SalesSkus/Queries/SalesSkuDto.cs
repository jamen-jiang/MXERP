using Snow.Application.Dtos;

using MXERP.Application.Common.Dtos;

namespace MXERP.Application.SalesSkus.Queries;

/// <summary>
/// 销售SKU响应
/// </summary>
public sealed class SalesSkuDto : AuditedEntityDto
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 客户组Id
    /// </summary>
    public long CustomerGroupId { get; set; }

    /// <summary>
    /// 客户组代码
    /// </summary>
    public string CustomerGroupCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户组名称
    /// </summary>
    public string CustomerGroupName { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long SalesSpuId { get; set; }

    /// <summary>
    /// 销售产品代码
    /// </summary>
    public string SalesSpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品名称
    /// </summary>
    public string SalesSpuName { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品描述
    /// </summary>
    public string? SalesSpuDescription { get; set; }

    /// <summary>
    /// Opc
    /// </summary>
    public string? Opc { get; set; }

    /// <summary>
    /// 销售产品属性值
    /// </summary>
    public SortedDictionary<string, object?>? SalesSpuAttributes { get; set; }

    /// <summary>
    /// 关键属性值
    /// </summary>
    public SpecAttributesDto? SpecAttributes { get; set; }

    /// <summary>
    /// 非关键属性值
    /// </summary>
    public SortedDictionary<string, object?>? OtherAttributes { get; set; }

    /// <summary>
    /// 属性值(关键属性 + 非关键属性合并, 对应 Java 侧 getAttributes())
    /// </summary>
    public SortedDictionary<string, object?> Attributes
    {
        get
        {
            var merged = new SortedDictionary<string, object?>(StringComparer.Ordinal);
            SpecAttributes?.AppendTo(merged);

            if (OtherAttributes is not null)
            {
                foreach (KeyValuePair<string, object?> pair in OtherAttributes)
                {
                    merged[pair.Key] = pair.Value;
                }
            }

            return merged;
        }
    }
}
