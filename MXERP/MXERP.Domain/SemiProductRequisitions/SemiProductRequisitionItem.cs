using Snow.Domain.Entities;

namespace MXERP.Domain.SemiProductRequisitions;

/// <summary>
/// 半成品采购申请明细行(半成品代码/直径/基弧/供应商/预测数量/申请编号/单价)。
/// </summary>
public class SemiProductRequisitionItem : DeletionAuditedEntity
{
    /// <summary>
    /// 半成品采购申请Id
    /// </summary>
    public long SemiProductRequisitionId { get; private set; }

    /// <summary>
    /// 半成品代码
    /// </summary>
    public string SemiFinishCode { get; private set; } = string.Empty;

    /// <summary>
    /// 直径
    /// </summary>
    public int Diameter { get; private set; }

    /// <summary>
    /// 基弧
    /// </summary>
    public int Base { get; private set; }

    /// <summary>
    /// 供应商Id
    /// </summary>
    public long SupplierId { get; private set; }

    /// <summary>
    /// 预测数量
    /// </summary>
    public double Forecast { get; private set; }

    /// <summary>
    /// 申请编号
    /// </summary>
    public string RequisitionNumber { get; private set; } = string.Empty;

    /// <summary>
    /// 单价
    /// </summary>
    public decimal Price { get; private set; }

    /// <summary>
    /// 构造器(供 EF 使用)
    /// </summary>
    protected SemiProductRequisitionItem()
    {
    }

    /// <summary>
    /// 业务创建入口
    /// </summary>
    internal SemiProductRequisitionItem(
        long semiProductRequisitionId,
        string semiFinishCode,
        int diameter,
        int @base,
        long supplierId,
        double forecast,
        string requisitionNumber,
        decimal price)
    {
        SemiProductRequisitionId = semiProductRequisitionId;
        SemiFinishCode = semiFinishCode;
        Diameter = diameter;
        Base = @base;
        SupplierId = supplierId;
        Forecast = forecast;
        RequisitionNumber = requisitionNumber;
        Price = price;
    }
}
