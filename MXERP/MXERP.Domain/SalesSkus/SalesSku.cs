using Snow.Domain.Entities;
using Snow.Exceptions;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Common.ValueObjects;

namespace MXERP.Domain.SalesSkus;

/// <summary>
/// 销售SKU
/// </summary>
public class SalesSku : AuditedAggregateRoot
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; private set; } = string.Empty;

    /// <summary>
    /// 公司Id
    /// </summary>
    public long CompanyId { get; private set; }

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long SalesSpuId { get; private set; }

    /// <summary>
    /// 属性标识码
    /// </summary>
    public string AttributesSignature { get; private set; } = string.Empty;

    /// <summary>
    /// Opc
    /// </summary>
    public string? Opc { get; private set; }

    /// <summary>
    /// 关键属性值(参与唯一性判断)
    /// </summary>
    public SpecAttributeVO? SpecAttributes { get; private set; }

    /// <summary>
    /// 非关键属性值(不参与唯一性判断)
    /// </summary>
    public SortedDictionary<string, object?>? OtherAttributes { get; private set; }

    /// <summary>
    /// 供EF使用的无参构造器
    /// </summary>
    protected SalesSku()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="companyId">公司Id</param>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="salesSpuCode">销售产品代码</param>
    /// <param name="opc">Opc</param>
    /// <param name="specAttributes">关键属性值</param>
    /// <param name="otherAttributes">非关键属性值</param>
    internal SalesSku(string productType, long companyId, long salesSpuId, string salesSpuCode, string? opc, SpecAttributeVO? specAttributes, SortedDictionary<string, object?>? otherAttributes)
    {
        ProductType = productType.ToEnumName<ProductTypeEnum>("产品类型");
        CompanyId = companyId;
        SalesSpuId = salesSpuId;
        Opc = opc;
        ChangeSpecAttributes(specAttributes);
        ChangeOtherAttributes(otherAttributes);
        AttributesSignature = CalculateSignature(salesSpuCode);
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="opc">Opc</param>
    /// <param name="otherAttributes">非关键属性值</param>
    internal void Modify(string? opc, SortedDictionary<string, object?>? otherAttributes)
    {
        Opc = opc;
        ChangeOtherAttributes(otherAttributes);
    }

    /// <summary>
    /// 是否有关键属性
    /// </summary>
    /// <returns>true 表示有关键属性</returns>
    public bool HasSpecAttributes()
    {
        return !AttributesSignature.IsNullOrWhiteSpace() && Id > 0;
    }

    /// <summary>
    /// 合并所有属性
    /// </summary>
    /// <returns>合并后的属性</returns>
    public SortedDictionary<string, object?> Attributes()
    {
        SortedDictionary<string, object?> all = new SortedDictionary<string, object?>();
        SpecAttributes?.AppendTo(all);

        if (OtherAttributes != null)
        {
            foreach (KeyValuePair<string, object?> pair in OtherAttributes)
            {
                all[pair.Key] = pair.Value;
            }
        }

        return all;
    }

    /// <summary>
    /// 静态工具方法: 在不创建实例的情况下计算特征值
    /// </summary>
    /// <param name="salesSpuCode">销售产品代码</param>
    /// <param name="specAttributes">关键属性值</param>
    /// <returns>特征值</returns>
    public static string CalculateSignature(string salesSpuCode, SpecAttributeVO? specAttributes)
    {
        string prefix = salesSpuCode.Trim();
        string suffix = specAttributes?.ToSignature() ?? string.Empty;
        if (prefix.Length == 0)
        {
            return suffix;
        }

        return suffix.Length == 0 ? prefix : prefix + "|" + suffix;
    }

    /// <summary>
    /// 计算特征值
    /// </summary>
    /// <returns>特征值</returns>
    private string CalculateSignature(string salesSpuCode)
    {
        return CalculateSignature(salesSpuCode, SpecAttributes);
    }


    /// <summary>
    /// 变更关键属性值(自动包装为有序字典)
    /// </summary>
    /// <param name="attributes">关键属性值</param>
    private void ChangeSpecAttributes(SpecAttributeVO? attributes)
    {
        SpecAttributes = attributes;
    }

    /// <summary>
    /// 变更非关键属性值(自动包装为有序字典)
    /// </summary>
    /// <param name="attributes">非关键属性值</param>
    private void ChangeOtherAttributes(SortedDictionary<string, object?>? attributes)
    {
        OtherAttributes = attributes == null ? null : new SortedDictionary<string, object?>(attributes);
    }
}
