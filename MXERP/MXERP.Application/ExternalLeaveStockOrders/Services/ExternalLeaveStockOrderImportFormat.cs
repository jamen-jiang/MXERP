using Snow.Excel;

namespace MXERP.Application.ExternalLeaveStockOrders.Services;

/// <summary>
/// 外部出库单导入模版行(对应 Java ExternalLeaveStockOrderImportFormat)
/// </summary>
/// <remarks>
/// 14 个工序标志在 Excel 里用 Y/N 字符串, 导入时按 "Y"(忽略大小写) 判定为真。
/// </remarks>
public sealed class ExternalLeaveStockOrderImportFormat
{
    /// <summary>
    /// 客户单号
    /// </summary>
    [ExcelColumn("客户单号")]
    public string? CustomerOrderNumber { get; set; }

    /// <summary>
    /// 客户PO号
    /// </summary>
    [ExcelColumn("客户PO号")]
    public string? CustomerPONumber { get; set; }

    /// <summary>
    /// 门店代码
    /// </summary>
    [ExcelColumn("门店代码", Required = true)]
    public string StoreCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品代码
    /// </summary>
    [ExcelColumn("销售产品代码", Required = true)]
    public string SalesSpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 订单时间
    /// </summary>
    [ExcelColumn("订单时间", Required = true)]
    public DateTime OrderOn { get; set; }

    /// <summary>
    /// 预出货时间
    /// </summary>
    [ExcelColumn("预出货时间")]
    public DateTime? DeliveryOn { get; set; }

    /// <summary>
    /// 来单数量
    /// </summary>
    [ExcelColumn("来单数量")]
    public int? OrderQty { get; set; }

    /// <summary>
    /// 出库数量
    /// </summary>
    [ExcelColumn("出库数量")]
    public int? Qty { get; set; }

    /// <summary>
    /// 送仓库
    /// </summary>
    [ExcelColumn("送仓库")]
    public string? SongCangKu { get; set; }

    /// <summary>
    /// 发料
    /// </summary>
    [ExcelColumn("发料")]
    public string? FaLiao { get; set; }

    /// <summary>
    /// 扣账
    /// </summary>
    [ExcelColumn("扣账")]
    public string? KouZhang { get; set; }

    /// <summary>
    /// 送包装
    /// </summary>
    [ExcelColumn("送包装")]
    public string? SongBaoZhuang { get; set; }

    /// <summary>
    /// ETC
    /// </summary>
    [ExcelColumn("ETC")]
    public string? Etc { get; set; }

    /// <summary>
    /// 打唛
    /// </summary>
    [ExcelColumn("打唛")]
    public string? DaMai { get; set; }

    /// <summary>
    /// 黄油
    /// </summary>
    [ExcelColumn("黄油")]
    public string? HuangYou { get; set; }

    /// <summary>
    /// 打印条码
    /// </summary>
    [ExcelColumn("打印条码")]
    public string? DaYinTiaoMa { get; set; }

    /// <summary>
    /// 换镜袋
    /// </summary>
    [ExcelColumn("换镜袋")]
    public string? HuanJingDai { get; set; }

    /// <summary>
    /// 贴背贴
    /// </summary>
    [ExcelColumn("贴背贴")]
    public string? TieBeiTie { get; set; }

    /// <summary>
    /// 打包
    /// </summary>
    [ExcelColumn("打包")]
    public string? DaBao { get; set; }

    /// <summary>
    /// 装箱明细
    /// </summary>
    [ExcelColumn("装箱明细")]
    public string? ZhuangXiangMingXi { get; set; }

    /// <summary>
    /// 出货检查
    /// </summary>
    [ExcelColumn("出货检查")]
    public string? ChuHuoJianCha { get; set; }

    /// <summary>
    /// 封箱
    /// </summary>
    [ExcelColumn("封箱")]
    public string? FengXiang { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [ExcelColumn("备注")]
    public string? Remark { get; set; }
}
