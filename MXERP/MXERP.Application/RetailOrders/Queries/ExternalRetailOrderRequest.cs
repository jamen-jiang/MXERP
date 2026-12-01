using System.Text.Json.Serialization;

namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// 外部散镜订单请求(对应 Java 的 ExternalRetailOrderRequest)
/// <para>字段名沿用外部系统的 UPPER_SNAKE 写法, 用 <see cref="JsonPropertyNameAttribute"/> 固定线上名称, 不随序列化策略变化。</para>
/// </summary>
public sealed class ExternalRetailOrderRequest
{
    /// <summary>
    /// 流水号
    /// </summary>
    [JsonPropertyName("SEQUENCE_NUM")]
    public string SEQUENCE_NUM { get; set; } = string.Empty;

    /// <summary>
    /// 订单号
    /// </summary>
    [JsonPropertyName("ORDER_NO")]
    public string ORDER_NO { get; set; } = string.Empty;

    /// <summary>
    /// 擬出貨
    /// </summary>
    [JsonPropertyName("OUT_GOOD")]
    public int OUT_GOOD { get; set; }

    /// <summary>
    /// 擬出時段(可空)
    /// </summary>
    [JsonPropertyName("OUT_GOODTIME")]
    public string? OUT_GOODTIME { get; set; }

    /// <summary>
    /// 右眼直径(可空)
    /// </summary>
    [JsonPropertyName("RLENS_SIZE")]
    public int? RLENS_SIZE { get; set; }

    /// <summary>
    /// 右眼镜种
    /// </summary>
    [JsonPropertyName("RLENS_TYPE")]
    public string RLENS_TYPE { get; set; } = string.Empty;

    /// <summary>
    /// SPH(R)
    /// </summary>
    [JsonPropertyName("RSPH")]
    public int RSPH { get; set; }

    /// <summary>
    /// CYL(R)
    /// </summary>
    [JsonPropertyName("RCYL")]
    public int RCYL { get; set; }

    /// <summary>
    /// 轴位(R)(可空)
    /// </summary>
    [JsonPropertyName("RAXIS")]
    public int? RAXIS { get; set; }

    /// <summary>
    /// ADD(R)(可空)
    /// </summary>
    [JsonPropertyName("RADDS")]
    public int? RADDS { get; set; }

    /// <summary>
    /// 数量(R)
    /// </summary>
    [JsonPropertyName("RQTY")]
    public int RQTY { get; set; }

    /// <summary>
    /// 左眼直径(可空)
    /// </summary>
    [JsonPropertyName("LLENS_SIZE")]
    public int? LLENS_SIZE { get; set; }

    /// <summary>
    /// 左眼镜种
    /// </summary>
    [JsonPropertyName("LLENS_TYPE")]
    public string LLENS_TYPE { get; set; } = string.Empty;

    /// <summary>
    /// SPH(L)
    /// </summary>
    [JsonPropertyName("LSPH")]
    public int LSPH { get; set; }

    /// <summary>
    /// CYL(L)
    /// </summary>
    [JsonPropertyName("LCYL")]
    public int LCYL { get; set; }

    /// <summary>
    /// 轴位(L)(可空)
    /// </summary>
    [JsonPropertyName("LAXIS")]
    public int? LAXIS { get; set; }

    /// <summary>
    /// ADD(L)(可空)
    /// </summary>
    [JsonPropertyName("LADDS")]
    public int? LADDS { get; set; }

    /// <summary>
    /// 数量(L)
    /// </summary>
    [JsonPropertyName("LQTY")]
    public int LQTY { get; set; }

    /// <summary>
    /// 染色代号(可空)
    /// </summary>
    [JsonPropertyName("TINT_CODE")]
    public string? TINT_CODE { get; set; }

    /// <summary>
    /// 染色内容(可空)
    /// </summary>
    [JsonPropertyName("TINT_CONTENT")]
    public string? TINT_CONTENT { get; set; }

    /// <summary>
    /// UV(可空)
    /// </summary>
    [JsonPropertyName("UV")]
    public bool? UV { get; set; }

    /// <summary>
    /// 加硬(可空)
    /// </summary>
    [JsonPropertyName("HARD")]
    public bool? HARD { get; set; }

    /// <summary>
    /// 焗色(可空)
    /// </summary>
    [JsonPropertyName("COATING")]
    public string? COATING { get; set; }

    /// <summary>
    /// BR(可空)
    /// </summary>
    [JsonPropertyName("BR")]
    public string? BR { get; set; }

    /// <summary>
    /// 水银(可空)
    /// </summary>
    [JsonPropertyName("MIR")]
    public string? MIR { get; set; }

    /// <summary>
    /// 中心厚度(R)(可空)
    /// </summary>
    [JsonPropertyName("RCP")]
    public double? RCP { get; set; }

    /// <summary>
    /// 中心厚度(L)(可空)
    /// </summary>
    [JsonPropertyName("LCP")]
    public double? LCP { get; set; }

    /// <summary>
    /// 面弯(R)(可空)
    /// </summary>
    [JsonPropertyName("RBASE")]
    public string? RBASE { get; set; }

    /// <summary>
    /// 面弯(L)(可空)
    /// </summary>
    [JsonPropertyName("LBASE")]
    public string? LBASE { get; set; }

    /// <summary>
    /// 刀边(R)(可空)
    /// </summary>
    [JsonPropertyName("RKNIFE_SIDER")]
    public bool? RKNIFE_SIDER { get; set; }

    /// <summary>
    /// 刀边(L)(可空)
    /// </summary>
    [JsonPropertyName("LKNIFE_SIDER")]
    public bool? LKNIFE_SIDER { get; set; }

    /// <summary>
    /// 移心(R)(可空)
    /// </summary>
    [JsonPropertyName("RDECENTER")]
    public string? RDECENTER { get; set; }

    /// <summary>
    /// 移心(L)(可空)
    /// </summary>
    [JsonPropertyName("LDECENTER")]
    public string? LDECENTER { get; set; }

    /// <summary>
    /// 棱镜(R)(可空)
    /// </summary>
    [JsonPropertyName("RPRISM")]
    public string? RPRISM { get; set; }

    /// <summary>
    /// 棱镜(L)(可空)
    /// </summary>
    [JsonPropertyName("LPRISM")]
    public string? LPRISM { get; set; }

    /// <summary>
    /// 输入日期(可空)
    /// </summary>
    [JsonPropertyName("INPUT_DATE")]
    public DateTime? INPUT_DATE { get; set; }

    /// <summary>
    /// 出货日期(可空)
    /// </summary>
    [JsonPropertyName("OUTPUT_DATE")]
    public DateTime? OUTPUT_DATE { get; set; }

    /// <summary>
    /// 已列印(可空)
    /// </summary>
    [JsonPropertyName("PRINTED")]
    public bool? PRINTED { get; set; }

    /// <summary>
    /// 列印镜袋(可空)
    /// </summary>
    [JsonPropertyName("PRINT_BAG")]
    public bool? PRINT_BAG { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    [JsonPropertyName("REMARK")]
    public string? REMARK { get; set; }

    /// <summary>
    /// 玻璃胶片(可空)
    /// </summary>
    [JsonPropertyName("LENS_MATERIAL")]
    public string? LENS_MATERIAL { get; set; }

    /// <summary>
    /// 跟单条码(可空)
    /// </summary>
    [JsonPropertyName("BarCode")]
    public string? BarCode { get; set; }

    /// <summary>
    /// 瞳距(可空)
    /// </summary>
    [JsonPropertyName("PD")]
    public string? PD { get; set; }

    /// <summary>
    /// 抛光(外部传代码串, 非 JSON 布尔; 规则见 toPolishFlag)
    /// </summary>
    [JsonPropertyName("POLISH")]
    public string? POLISH { get; set; }

    /// <summary>
    /// 彩边(可空)
    /// </summary>
    [JsonPropertyName("AURO")]
    public string? AURO { get; set; }

    /// <summary>
    /// 车边(可空)
    /// </summary>
    [JsonPropertyName("EDGE")]
    public string? EDGE { get; set; }

    /// <summary>
    /// 开坑(可空)
    /// </summary>
    [JsonPropertyName("SUPER")]
    public string? SUPER { get; set; }

    /// <summary>
    /// 批花(可空)
    /// </summary>
    [JsonPropertyName("SPECIAL")]
    public string? SPECIAL { get; set; }

    /// <summary>
    /// 批花代号(可空)
    /// </summary>
    [JsonPropertyName("SPECIAL_CODE")]
    public string? SPECIAL_CODE { get; set; }

    /// <summary>
    /// 镜架(可空)
    /// </summary>
    [JsonPropertyName("FRAME_CODE")]
    public string? FRAME_CODE { get; set; }

    /// <summary>
    /// 供应商(可空)
    /// </summary>
    [JsonPropertyName("Supplier")]
    public string? Supplier { get; set; }

    /// <summary>
    /// 裁型(可空)
    /// </summary>
    [JsonPropertyName("F_Cut")]
    public bool? F_Cut { get; set; }

    /// <summary>
    /// 库存(可空)
    /// </summary>
    [JsonPropertyName("F_Stock")]
    public bool? F_Stock { get; set; }

    /// <summary>
    /// 订单类型(可空)
    /// </summary>
    [JsonPropertyName("Order_Type")]
    public int? Order_Type { get; set; }

    /// <summary>
    /// HKO 代码(R)(可空)
    /// </summary>
    [JsonPropertyName("RHKO_UNICODE")]
    public string? RHKO_UNICODE { get; set; }

    /// <summary>
    /// 品牌代码(R)(可空)
    /// </summary>
    [JsonPropertyName("RBRAND_CODE")]
    public string? RBRAND_CODE { get; set; }

    /// <summary>
    /// 品牌描述(R)(可空)
    /// </summary>
    [JsonPropertyName("RBRAND_DESC")]
    public string? RBRAND_DESC { get; set; }

    /// <summary>
    /// HKO 代码(L)(可空)
    /// </summary>
    [JsonPropertyName("LHKO_UNICODE")]
    public string? LHKO_UNICODE { get; set; }

    /// <summary>
    /// 品牌代码(L)(可空)
    /// </summary>
    [JsonPropertyName("LBRAND_CODE")]
    public string? LBRAND_CODE { get; set; }

    /// <summary>
    /// 品牌描述(L)(可空)
    /// </summary>
    [JsonPropertyName("LBRAND_DESC")]
    public string? LBRAND_DESC { get; set; }

    /// <summary>
    /// 客户代码(可空)
    /// </summary>
    [JsonPropertyName("CUSTOMER_CODE")]
    public string? CUSTOMER_CODE { get; set; }

    /// <summary>
    /// 传出区(可空)
    /// </summary>
    [JsonPropertyName("OUTAREA")]
    public string? OUTAREA { get; set; }

    /// <summary>
    /// 香港流水号(可空)
    /// </summary>
    [JsonPropertyName("HK_NUMBER")]
    public string? HK_NUMBER { get; set; }
}
