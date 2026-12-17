using MXERP.Domain.Common.ValueObjects;
using Snow.Domain.Entities;

namespace MXERP.Domain.SemiProductRequisitions;

/// <summary>
/// 半成品备货申请明细规格行(毛料代码/产品描述/直径/面弯/Add/眼型/供应商/申请数量/单价)。
/// </summary>
public class SemiProductRequisitionItemSku : DeletionAuditedEntity
{
    /// <summary>
    /// 半成品备货申请明细Id
    /// </summary>
    public long SemiProductRequisitionItemId { get; private set; }

    /// <summary>
    /// 毛料代码
    /// </summary>
    public string SpuCode { get; private set; } = string.Empty;

    /// <summary>
    /// 产品描述
    /// </summary>
    public string? SpuDescription { get; private set; }

    /// <summary>
    /// 供应商Id
    /// </summary>
    public long SupplierId { get; private set; }

    /// <summary>
    /// Sku关键属性值(直径/面弯/Add/眼型)
    /// </summary>
    public SpecAttributeVO? SpecAttributes { get; private set; }

    /// <summary>
    /// 申请数量
    /// </summary>
    public double Qty { get; private set; }

    /// <summary>
    /// 单价
    /// </summary>
    public decimal Price { get; private set; }

    /// <summary>
    /// 构造器(供 EF 使用)
    /// </summary>
    protected SemiProductRequisitionItemSku() { }

    /// <summary>
    /// 业务创建入口
    /// </summary>
    internal SemiProductRequisitionItemSku(
        long semiProductRequisitionItemId,
        string spuCode,
        string? spuDescription,
        long supplierId,
        SpecAttributeVO? specAttributes,
        double qty,
        decimal price)
    {
        SemiProductRequisitionItemId = semiProductRequisitionItemId;
        SpuCode = spuCode;
        SpuDescription = spuDescription;
        SupplierId = supplierId;
        SpecAttributes = specAttributes;
        Qty = qty;
        Price = price;
    }

    /// <summary>
    /// 修改规格行
    /// </summary>
    internal void Modify(
        string spuCode,
        string? spuDescription,
        long supplierId,
        SpecAttributeVO? specAttributes,
        double qty,
        decimal price)
    {
        SpuCode = spuCode;
        SpuDescription = spuDescription;
        SupplierId = supplierId;
        SpecAttributes = specAttributes;
        Qty = qty;
        Price = price;
    }
}
