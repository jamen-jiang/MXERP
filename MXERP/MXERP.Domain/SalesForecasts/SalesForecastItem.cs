using System.ComponentModel.DataAnnotations.Schema;
using Snow.Domain.Entities;

namespace MXERP.Domain.SalesForecasts;

/// <summary>
/// 销售预估产品行(对应 Excel 销售预估表单的 Product information 网格, 一单可多行)
/// </summary>
public class SalesForecastItem : DeletionAuditedEntity
{
    /// <summary>
    /// 销售预估Id
    /// </summary>
    public long SalesForecastId { get; private set; }

    /// <summary>
    /// 销售代码
    /// </summary>
    public string SalesCode { get; private set; } = string.Empty;

    /// <summary>
    /// 品种名称
    /// </summary>
    public string SalesName { get; private set; } = string.Empty;

    /// <summary>
    /// 品牌
    /// </summary>
    public string BrandCode { get; private set; } = string.Empty;

    /// <summary>
    /// 类型
    /// </summary>
    public string Type { get; private set; } = string.Empty;

    /// <summary>
    /// 第1个月数量
    /// </summary>
    public double Month1Qty { get; private set; }

    /// <summary>
    /// 第2个月数量
    /// </summary>
    public double Month2Qty { get; private set; }

    /// <summary>
    /// 第3个月数量
    /// </summary>
    public double Month3Qty { get; private set; }

    /// <summary>
    /// 第4个月数量
    /// </summary>
    public double Month4Qty { get; private set; }

    /// <summary>
    /// 第5个月数量
    /// </summary>
    public double Month5Qty { get; private set; }

    /// <summary>
    /// 第6个月数量
    /// </summary>
    public double Month6Qty { get; private set; }

    /// <summary>
    /// 总计
    /// </summary>
    [NotMapped]
    public double TotalQty => Month1Qty + Month2Qty + Month3Qty + Month4Qty + Month5Qty + Month6Qty;

    /// <summary>
    /// 构造器(供 EF 使用)
    /// </summary>
    protected SalesForecastItem() { }

    /// <summary>
    /// 业务创建入口
    /// </summary>
    internal SalesForecastItem(
        long salesForecastId,
        string salesCode,
        string salesName,
        string brandCode,
        string type,
        double month1Qty,
        double month2Qty,
        double month3Qty,
        double month4Qty,
        double month5Qty,
        double month6Qty
    )
    {
        SalesForecastId = salesForecastId;
        SalesCode = salesCode;
        SalesName = salesName;
        BrandCode = brandCode;
        Type = type;
        Month1Qty = month1Qty;
        Month2Qty = month2Qty;
        Month3Qty = month3Qty;
        Month4Qty = month4Qty;
        Month5Qty = month5Qty;
        Month6Qty = month6Qty;
    }
}
