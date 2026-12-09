namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// Yjjdk(出貨明細)导出行: 列名与顺序对齐 AS500 出貨明細格式, 也即旧系统 YjjdkResponse
/// <para>列类型决定 <see cref="MXERP.Application.Common.Excel.DataTableExcelExporter"/> 写入的单元格类型:
/// 数字列写数值、DateTime 列写日期、其余写文本。</para>
/// </summary>
public sealed class YjjdkResponse
{
    /// <summary>
    /// 流水號
    /// </summary>
    public string 流水號 { get; set; } = string.Empty;

    /// <summary>
    /// 傳出區
    /// </summary>
    public string 傳出區 { get; set; } = string.Empty;

    /// <summary>
    /// 流水號HK
    /// </summary>
    public string 流水號HK { get; set; } = string.Empty;

    /// <summary>
    /// 擬出貨
    /// </summary>
    public string 擬出貨 { get; set; } = string.Empty;

    /// <summary>
    /// 擬出時段
    /// </summary>
    public string 擬出時段 { get; set; } = string.Empty;

    /// <summary>
    /// 客戶單號
    /// </summary>
    public string? 客戶單號 { get; set; }

    /// <summary>
    /// PD
    /// </summary>
    public string? PD { get; set; }

    /// <summary>
    /// 鏡種類R
    /// </summary>
    public string 鏡種類R { get; set; } = string.Empty;

    /// <summary>
    /// 附加內容R
    /// </summary>
    public string 附加內容R { get; set; } = string.Empty;

    /// <summary>
    /// SPHR
    /// </summary>
    public int SPHR { get; set; }

    /// <summary>
    /// CYLR
    /// </summary>
    public int CYLR { get; set; }

    /// <summary>
    /// AXISR
    /// </summary>
    public int AXISR { get; set; }

    /// <summary>
    /// ADDR
    /// </summary>
    public int ADDR { get; set; }

    /// <summary>
    /// 片數R
    /// </summary>
    public double 片數R { get; set; }

    /// <summary>
    /// 鏡種類L
    /// </summary>
    public string 鏡種類L { get; set; } = string.Empty;

    /// <summary>
    /// 附加內容L
    /// </summary>
    public string 附加內容L { get; set; } = string.Empty;

    /// <summary>
    /// SPHL
    /// </summary>
    public int SPHL { get; set; }

    /// <summary>
    /// CYLL
    /// </summary>
    public int CYLL { get; set; }

    /// <summary>
    /// AXISL
    /// </summary>
    public int AXISL { get; set; }

    /// <summary>
    /// ADDL
    /// </summary>
    public int ADDL { get; set; }

    /// <summary>
    /// 片數L
    /// </summary>
    public double 片數L { get; set; }

    /// <summary>
    /// 焗色
    /// </summary>
    public string? 焗色 { get; set; }

    /// <summary>
    /// 茶色
    /// </summary>
    public string? 茶色 { get; set; }

    /// <summary>
    /// 水銀
    /// </summary>
    public string? 水銀 { get; set; }

    /// <summary>
    /// 染色代號
    /// </summary>
    public string? 染色代號 { get; set; }

    /// <summary>
    /// 染色名稱
    /// </summary>
    public string? 染色名稱 { get; set; }

    /// <summary>
    /// UV
    /// </summary>
    public bool UV { get; set; }

    /// <summary>
    /// 拋光
    /// </summary>
    public bool 拋光 { get; set; }

    /// <summary>
    /// 彩邊
    /// </summary>
    public string? 彩邊 { get; set; }

    /// <summary>
    /// 加硬
    /// </summary>
    public bool 加硬 { get; set; }

    /// <summary>
    /// 車邊代號
    /// </summary>
    public string? 車邊代號 { get; set; }

    /// <summary>
    /// 開坑代號
    /// </summary>
    public string? 開坑代號 { get; set; }

    /// <summary>
    /// 批花代號
    /// </summary>
    public string? 批花代號 { get; set; }

    /// <summary>
    /// 輸入日期
    /// </summary>
    public DateTime 輸入日期 { get; set; }

    /// <summary>
    /// 收貨日期
    /// </summary>
    public DateTime 收貨日期 { get; set; }

    /// <summary>
    /// 出貨日期
    /// </summary>
    public DateTime? 出貨日期 { get; set; }

    /// <summary>
    /// 已扣帳
    /// </summary>
    public bool 已扣帳 { get; set; }

    /// <summary>
    /// 取消單
    /// </summary>
    public bool 取消單 { get; set; }

    /// <summary>
    /// 中心R
    /// </summary>
    public string? 中心R { get; set; }

    /// <summary>
    /// 中心L
    /// </summary>
    public string? 中心L { get; set; }

    /// <summary>
    /// 刀邊R
    /// </summary>
    public string? 刀邊R { get; set; }

    /// <summary>
    /// 刀邊L
    /// </summary>
    public string? 刀邊L { get; set; }

    /// <summary>
    /// 面灣R
    /// </summary>
    public string? 面灣R { get; set; }

    /// <summary>
    /// 面灣L
    /// </summary>
    public string? 面灣L { get; set; }

    /// <summary>
    /// 鏡架模式
    /// </summary>
    public string 鏡架模式 { get; set; } = string.Empty;

    /// <summary>
    /// 移中心R
    /// </summary>
    public string? 移中心R { get; set; }

    /// <summary>
    /// 移中心L
    /// </summary>
    public string? 移中心L { get; set; }

    /// <summary>
    /// 稜鏡度R
    /// </summary>
    public string? 稜鏡度R { get; set; }

    /// <summary>
    /// 稜鏡度L
    /// </summary>
    public string? 稜鏡度L { get; set; }

    /// <summary>
    /// 車房
    /// </summary>
    public bool 車房 { get; set; }

    /// <summary>
    /// 客戶名稱
    /// </summary>
    public string? 客戶名稱 { get; set; }

    /// <summary>
    /// 客戶代號
    /// </summary>
    public string? 客戶代號 { get; set; }

    /// <summary>
    /// 玻璃膠片
    /// </summary>
    public string 玻璃膠片 { get; set; } = string.Empty;

    /// <summary>
    /// 跟單條碼
    /// </summary>
    public string 跟單條碼 { get; set; } = string.Empty;

    /// <summary>
    /// 特別注明
    /// </summary>
    public string? 特別注明 { get; set; }

    /// <summary>
    /// 已列印
    /// </summary>
    public bool 已列印 { get; set; }

    /// <summary>
    /// 已處理
    /// </summary>
    public bool 已處理 { get; set; }

    /// <summary>
    /// FRAME_CODE
    /// </summary>
    public string FRAME_CODE { get; set; } = string.Empty;

    /// <summary>
    /// FRAME_QTY
    /// </summary>
    public int FRAME_QTY { get; set; }

    /// <summary>
    /// LAST_UPDATE_DATE
    /// </summary>
    public DateTime? LAST_UPDATE_DATE { get; set; }

    /// <summary>
    /// LAST_UPDATED_BY_NAME
    /// </summary>
    public string? LAST_UPDATED_BY_NAME { get; set; }
}
