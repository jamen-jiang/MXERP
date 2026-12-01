namespace MXERP.Application.BulkOrders.Queries;

/// <summary>
/// 车房眼镜袋(SJDLDC 报表)列模型
/// </summary>
/// <remarks>
/// 对应 Java 侧 CfyjjdkResponse。属性顺序即导出列顺序, 属性类型决定 DataTable2MicrosoftExcel 的列类型
/// (整数列写数值、日期列写日期、其余写文本), 不要随意调整顺序或改类型。
/// </remarks>
public sealed class CfyjjdkResponse
{
    /// <summary>
    /// 流水號(批量订单号)
    /// </summary>
    public string 流水號 { get; set; } = string.Empty;

    /// <summary>
    /// 擬出貨(日)
    /// </summary>
    public string 擬出貨 { get; set; } = string.Empty;

    /// <summary>
    /// 擬出時段
    /// </summary>
    public string 擬出時段 { get; set; } = string.Empty;

    /// <summary>
    /// 客戶單號
    /// </summary>
    public string 客戶單號 { get; set; } = string.Empty;

    /// <summary>
    /// 鏡大(右)
    /// </summary>
    public int 鏡大R { get; set; }

    /// <summary>
    /// 鏡種類(右)
    /// </summary>
    public string 鏡種類R { get; set; } = string.Empty;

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
    /// 片數(右)
    /// </summary>
    public int 片數R { get; set; }

    /// <summary>
    /// 鏡大(左)
    /// </summary>
    public int 鏡大L { get; set; }

    /// <summary>
    /// 鏡種類(左)
    /// </summary>
    public string 鏡種類L { get; set; } = string.Empty;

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
    /// 片數(左)
    /// </summary>
    public int 片數L { get; set; }

    /// <summary>
    /// 輸入日期(批量订单创建时间)
    /// </summary>
    public DateTime 輸入日期 { get; set; }

    /// <summary>
    /// 特別注明
    /// </summary>
    public string 特別注明 { get; set; } = string.Empty;

    /// <summary>
    /// 玻璃膠片
    /// </summary>
    public string 玻璃膠片 { get; set; } = string.Empty;
}
