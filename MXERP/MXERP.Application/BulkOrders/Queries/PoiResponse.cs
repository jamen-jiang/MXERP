namespace MXERP.Application.BulkOrders.Queries;

/// <summary>
/// POI(VTable 报表)列模型
/// </summary>
/// <remarks>
/// 对应 Java 侧 PoiResponse 中当前实际导出的列。属性顺序即导出列顺序,
/// 属性类型决定 DataTable2MicrosoftExcel 的列类型(整数列写数值、日期列写日期、其余写文本)。
/// </remarks>
public sealed class PoiResponse
{
    /// <summary>
    /// SEQUENCE_NUM(批量订单号)
    /// </summary>
    public string SEQUENCE_NUM { get; set; } = string.Empty;

    /// <summary>
    /// OUT_GOOD(日)
    /// </summary>
    public string OUT_GOOD { get; set; } = string.Empty;

    /// <summary>
    /// OUT_GOODTIME
    /// </summary>
    public string OUT_GOODTIME { get; set; } = string.Empty;

    /// <summary>
    /// ORDER_NO
    /// </summary>
    public string ORDER_NO { get; set; } = string.Empty;

    /// <summary>
    /// RLENS_SIZE
    /// </summary>
    public int RLENS_SIZE { get; set; }

    /// <summary>
    /// RLENS_TYPE
    /// </summary>
    public string RLENS_TYPE { get; set; } = string.Empty;

    /// <summary>
    /// RSPH
    /// </summary>
    public int RSPH { get; set; }

    /// <summary>
    /// RCYL
    /// </summary>
    public int RCYL { get; set; }

    /// <summary>
    /// RAXIS
    /// </summary>
    public int RAXIS { get; set; }

    /// <summary>
    /// RADDS
    /// </summary>
    public int RADDS { get; set; }

    /// <summary>
    /// RQTY
    /// </summary>
    public int RQTY { get; set; }

    /// <summary>
    /// LLENS_SIZE
    /// </summary>
    public int LLENS_SIZE { get; set; }

    /// <summary>
    /// LLENS_TYPE
    /// </summary>
    public string LLENS_TYPE { get; set; } = string.Empty;

    /// <summary>
    /// LSPH
    /// </summary>
    public int LSPH { get; set; }

    /// <summary>
    /// LCYL
    /// </summary>
    public int LCYL { get; set; }

    /// <summary>
    /// LAXIS
    /// </summary>
    public int LAXIS { get; set; }

    /// <summary>
    /// LADDS
    /// </summary>
    public int LADDS { get; set; }

    /// <summary>
    /// LQTY
    /// </summary>
    public int LQTY { get; set; }

    /// <summary>
    /// INPUT_DATE
    /// </summary>
    public DateTime INPUT_DATE { get; set; }

    /// <summary>
    /// REMARK
    /// </summary>
    public string REMARK { get; set; } = string.Empty;

    /// <summary>
    /// LENS_MATERIAL
    /// </summary>
    public string LENS_MATERIAL { get; set; } = string.Empty;
}
