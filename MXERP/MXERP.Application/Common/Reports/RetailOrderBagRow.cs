namespace MXERP.Application.Common.Reports;

/// <summary>
/// 散镜订单镜袋报表行(对应 wwwroot/Reports 下 RodenstockBagBill / PhBagBill / RXCommonBagBill 模板的列绑定)
/// </summary>
/// <remarks>
/// 模板里通过 [Bills.XXX] 绑定字段, 属性名必须与 .frx 中出现的字段名一致(含 SPHR 这类大写命名与 *Decimal 数值列)。
/// </remarks>
public sealed class RetailOrderBagRow
{
    /// <summary>
    /// 客户单号
    /// </summary>
    public string CustomerOrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// 门店代码
    /// </summary>
    public string StoreCode { get; set; } = string.Empty;

    /// <summary>
    /// 门店名称
    /// </summary>
    public string StoreName { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品代码(右)
    /// </summary>
    public string SalesSpuCodeR { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品名称(右)
    /// </summary>
    public string SalesSpuNameR { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品代码(左)
    /// </summary>
    public string SalesSpuCodeL { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品名称(左)
    /// </summary>
    public string SalesSpuNameL { get; set; } = string.Empty;

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// SPH(右)
    /// </summary>
    public int SPHR { get; set; }

    /// <summary>
    /// CYL(右)
    /// </summary>
    public int CYLR { get; set; }

    /// <summary>
    /// AXIS(右)
    /// </summary>
    public int AXISR { get; set; }

    /// <summary>
    /// ADD(右)
    /// </summary>
    public int ADDR { get; set; }

    /// <summary>
    /// SPH(左)
    /// </summary>
    public int SPHL { get; set; }

    /// <summary>
    /// CYL(左)
    /// </summary>
    public int CYLL { get; set; }

    /// <summary>
    /// AXIS(左)
    /// </summary>
    public int AXISL { get; set; }

    /// <summary>
    /// ADD(左)
    /// </summary>
    public int ADDL { get; set; }

    /// <summary>
    /// SPH(右) 小数值
    /// </summary>
    public decimal SPHRDecimal { get; set; }

    /// <summary>
    /// CYL(右) 小数值
    /// </summary>
    public decimal CYLRDecimal { get; set; }

    /// <summary>
    /// AXIS(右) 小数值
    /// </summary>
    public decimal AXISRDecimal { get; set; }

    /// <summary>
    /// ADD(右) 小数值
    /// </summary>
    public decimal ADDRDecimal { get; set; }

    /// <summary>
    /// SPH(左) 小数值
    /// </summary>
    public decimal SPHLDecimal { get; set; }

    /// <summary>
    /// CYL(左) 小数值
    /// </summary>
    public decimal CYLLDecimal { get; set; }

    /// <summary>
    /// AXIS(左) 小数值
    /// </summary>
    public decimal AXISLDecimal { get; set; }

    /// <summary>
    /// ADD(左) 小数值
    /// </summary>
    public decimal ADDLDecimal { get; set; }

    /// <summary>
    /// 创建人
    /// </summary>
    public string? Creator { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime? CreationTime { get; set; }
}
