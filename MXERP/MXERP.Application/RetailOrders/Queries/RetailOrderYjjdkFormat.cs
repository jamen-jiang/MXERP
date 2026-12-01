namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// 散镜订单 YJJDK 格式(对应 Java 的 RetailOrderYjjdkFormat)
/// <para>属性名沿用外部系统的中文列名: 导入时按表头同名取列, 外部接口按同名 JSON 字段绑定。</para>
/// </summary>
public sealed class RetailOrderYjjdkFormat
{
    /// <summary>
    /// 流水號
    /// </summary>
    public string 流水號 { get; set; } = string.Empty;

    /// <summary>
    /// 传出区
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
    /// 擬出時段(可空)
    /// </summary>
    public string? 擬出時段 { get; set; }

    /// <summary>
    /// 客户单号
    /// </summary>
    public string 客戶單號 { get; set; } = string.Empty;

    /// <summary>
    /// 瞳距(可空)
    /// </summary>
    public string? PD { get; set; }

    /// <summary>
    /// 镜种类(R)
    /// </summary>
    public string 鏡種類R { get; set; } = string.Empty;

    /// <summary>
    /// 客人镜种(R)(可空)
    /// </summary>
    public string? 客人鏡種R { get; set; }

    /// <summary>
    /// 附加内容(R)(可空)
    /// </summary>
    public string? 附加內容R { get; set; }

    /// <summary>
    /// SPH(R)
    /// </summary>
    public int? SPHR { get; set; }

    /// <summary>
    /// CYL(R)
    /// </summary>
    public int? CYLR { get; set; }

    /// <summary>
    /// 轴位(R)
    /// </summary>
    public int? AXISR { get; set; }

    /// <summary>
    /// ADD(R)
    /// </summary>
    public int? ADDR { get; set; }

    /// <summary>
    /// 片数(R)
    /// </summary>
    public int? 片數R { get; set; }

    /// <summary>
    /// 镜种类(L)(可空)
    /// </summary>
    public string? 鏡種類L { get; set; }

    /// <summary>
    /// 客人镜种(L)(可空)
    /// </summary>
    public string? 客人鏡種L { get; set; }

    /// <summary>
    /// 附加内容(L)(可空)
    /// </summary>
    public string? 附加內容L { get; set; }

    /// <summary>
    /// SPH(L)
    /// </summary>
    public int? SPHL { get; set; }

    /// <summary>
    /// CYL(L)
    /// </summary>
    public int? CYLL { get; set; }

    /// <summary>
    /// 轴位(L)
    /// </summary>
    public int? AXISL { get; set; }

    /// <summary>
    /// ADD(L)
    /// </summary>
    public int? ADDL { get; set; }

    /// <summary>
    /// 片数(L)
    /// </summary>
    public int? 片數L { get; set; }

    /// <summary>
    /// 焗色(可空)
    /// </summary>
    public string? 焗色 { get; set; }

    /// <summary>
    /// 茶色(可空)
    /// </summary>
    public string? 茶色 { get; set; }

    /// <summary>
    /// 水银(可空)
    /// </summary>
    public string? 水銀 { get; set; }

    /// <summary>
    /// 染色代号(可空)
    /// </summary>
    public string? 染色代號 { get; set; }

    /// <summary>
    /// 染色名称(可空)
    /// </summary>
    public string? 染色名稱 { get; set; }

    /// <summary>
    /// UV(可空)
    /// </summary>
    public bool? UV { get; set; }

    /// <summary>
    /// 抛光(可空)
    /// </summary>
    public bool? 拋光 { get; set; }

    /// <summary>
    /// 彩边(可空)
    /// </summary>
    public string? 彩邊 { get; set; }

    /// <summary>
    /// 加硬(可空)
    /// </summary>
    public bool? 加硬 { get; set; }

    /// <summary>
    /// 车边代号(可空)
    /// </summary>
    public string? 車邊代號 { get; set; }

    /// <summary>
    /// 开坑代号(可空)
    /// </summary>
    public string? 開坑代號 { get; set; }

    /// <summary>
    /// 批花代号(可空)
    /// </summary>
    public string? 批花代號 { get; set; }

    /// <summary>
    /// 输入日期(可空)
    /// </summary>
    public DateTime? 輸入日期 { get; set; }

    /// <summary>
    /// 收货日期(可空)
    /// </summary>
    public DateTime? 收貨日期 { get; set; }

    /// <summary>
    /// 出货日期(可空)
    /// </summary>
    public DateTime? 出貨日期 { get; set; }

    /// <summary>
    /// 已扣账(可空)
    /// </summary>
    public bool? 已扣帳 { get; set; }

    /// <summary>
    /// 取消单(可空)
    /// </summary>
    public bool? 取消單 { get; set; }

    /// <summary>
    /// 中心厚度(R)(可空)
    /// </summary>
    public string? 中心R { get; set; }

    /// <summary>
    /// 中心厚度(L)(可空)
    /// </summary>
    public string? 中心L { get; set; }

    /// <summary>
    /// 刀边(R)(可空)
    /// </summary>
    public bool? 刀邊R { get; set; }

    /// <summary>
    /// 刀边(L)(可空)
    /// </summary>
    public bool? 刀邊L { get; set; }

    /// <summary>
    /// 面弯(R)(可空)
    /// </summary>
    public string? 面灣R { get; set; }

    /// <summary>
    /// 面弯(L)(可空)
    /// </summary>
    public string? 面灣L { get; set; }

    /// <summary>
    /// 镜架模式(可空)
    /// </summary>
    public string? 鏡架模式 { get; set; }

    /// <summary>
    /// 移心(R)(可空)
    /// </summary>
    public string? 移中心R { get; set; }

    /// <summary>
    /// 移心(L)(可空)
    /// </summary>
    public string? 移中心L { get; set; }

    /// <summary>
    /// 棱镜度(R)(可空)
    /// </summary>
    public string? 稜鏡度R { get; set; }

    /// <summary>
    /// 棱镜度(L)(可空)
    /// </summary>
    public string? 稜鏡度L { get; set; }

    /// <summary>
    /// 车房(可空)
    /// </summary>
    public bool? 車房 { get; set; }

    /// <summary>
    /// 客户名称(可空)
    /// </summary>
    public string? 客戶名稱 { get; set; }

    /// <summary>
    /// 客户代号
    /// </summary>
    public string 客戶代號 { get; set; } = string.Empty;

    /// <summary>
    /// 玻璃胶片
    /// </summary>
    public string 玻璃膠片 { get; set; } = string.Empty;

    /// <summary>
    /// 跟单条码
    /// </summary>
    public string 跟單條碼 { get; set; } = string.Empty;

    /// <summary>
    /// 特别注明(可空)
    /// </summary>
    public string? 特別注明 { get; set; }

    /// <summary>
    /// 已列印(可空)
    /// </summary>
    public bool? 已列印 { get; set; }

    /// <summary>
    /// 已处理(可空)
    /// </summary>
    public bool? 已處理 { get; set; }

    /// <summary>
    /// 镜架代码(可空)
    /// </summary>
    public string? FRAME_CODE { get; set; }

    /// <summary>
    /// 镜架数量(可空)
    /// </summary>
    public int? FRAME_QTY { get; set; }

    /// <summary>
    /// 最后更新时间(可空)
    /// </summary>
    public DateTime? LAST_UPDATE_DATE { get; set; }

    /// <summary>
    /// 最后更新人(可空)
    /// </summary>
    public string? LAST_UPDATED_BY_NAME { get; set; }

    /// <summary>
    /// 扩展属性1(可空)
    /// </summary>
    public string? ATTRIBUTE1 { get; set; }

    /// <summary>
    /// 扩展属性2(可空)
    /// </summary>
    public string? ATTRIBUTE2 { get; set; }

    /// <summary>
    /// 扩展属性3(可空)
    /// </summary>
    public string? ATTRIBUTE3 { get; set; }

    /// <summary>
    /// 扩展属性4(可空)
    /// </summary>
    public string? ATTRIBUTE4 { get; set; }

    /// <summary>
    /// 扩展属性5(可空)
    /// </summary>
    public string? ATTRIBUTE5 { get; set; }
}
