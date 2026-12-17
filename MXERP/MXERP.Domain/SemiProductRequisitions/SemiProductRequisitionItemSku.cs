using MXERP.Domain.Common.ValueObjects;
using Snow.Domain.Entities;

namespace MXERP.Domain.SemiProductRequisitions;

/// <summary>
/// 半成品备货申请明细规格行(毛料代码/直径/面弯/Add/眼型/供应商/预测数量/备货数量/单价)。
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
    /// Sku关键属性值(直径/面弯/Add/眼型)
    /// </summary>
    public SpecAttributeVO? SpecAttributes { get; private set; }

    /// <summary>
    /// 供应商Id
    /// </summary>
    public long SupplierId { get; private set; }

    /// <summary>
    /// 预测数量(片/月)
    /// </summary>
    public double Forecast { get; private set; }

    /// <summary>
    /// 单价
    /// </summary>
    public decimal Price { get; private set; }

    /// <summary>
    /// 备货数量 = 预测数量 × 3
    /// </summary>
    public double RequisitionQty => Forecast * 3;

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
        SpecAttributeVO? specAttributes,
        long supplierId,
        double forecast,
        decimal price)
    {
        SemiProductRequisitionItemId = semiProductRequisitionItemId;
        SpuCode = spuCode;
        SpecAttributes = specAttributes;
        SupplierId = supplierId;
        Forecast = forecast;
        Price = price;
    }

    /// <summary>
    /// 修改规格行
    /// </summary>
    internal void Modify(
        string spuCode,
        SpecAttributeVO? specAttributes,
        long supplierId,
        double forecast,
        decimal price)
    {
        SpuCode = spuCode;
        SpecAttributes = specAttributes;
        SupplierId = supplierId;
        Forecast = forecast;
        Price = price;
    }
}
