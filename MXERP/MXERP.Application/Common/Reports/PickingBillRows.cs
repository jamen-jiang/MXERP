namespace MXERP.Application.Common.Reports;

/// <summary>
/// 成品捡料单行: 属性名与 wwwroot/Reports/EndProductPickingBill.frx 的 Bills 数据源列名逐字一致
/// </summary>
public sealed class EndProductPickingBillRow
{
    /// <summary>
    /// 行Id(模板不打印, 仅用于报表脚本区分)
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// 类型(抽仓 / 订购)
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// 出库批次号
    /// </summary>
    public string? BatchNumber { get; set; }

    /// <summary>
    /// 业务单号
    /// </summary>
    public string? OrderNumber { get; set; }

    /// <summary>
    /// 客户单号
    /// </summary>
    public string? CustomerOrderNumber { get; set; }

    /// <summary>
    /// 订单参考号
    /// </summary>
    public string? OrderRef { get; set; }

    /// <summary>
    /// 客户PO号
    /// </summary>
    public string? CustomerPONumber { get; set; }

    /// <summary>
    /// 运输方式
    /// </summary>
    public string? TransportWay { get; set; }

    /// <summary>
    /// 门店代码
    /// </summary>
    public string? StoreCode { get; set; }

    /// <summary>
    /// 门店名称
    /// </summary>
    public string? StoreName { get; set; }

    /// <summary>
    /// 客户组代码
    /// </summary>
    public string? CustomerGroupCode { get; set; }

    /// <summary>
    /// 客户组名称
    /// </summary>
    public string? CustomerGroupName { get; set; }

    /// <summary>
    /// 销售产品代码
    /// </summary>
    public string? SalesSpuCode { get; set; }

    /// <summary>
    /// 销售产品名称
    /// </summary>
    public string? SalesSpuName { get; set; }

    /// <summary>
    /// 销售产品描述
    /// </summary>
    public string? SalesSpuDescription { get; set; }

    /// <summary>
    /// 客人产品代码
    /// </summary>
    public string? CustomerSpuCode { get; set; }

    /// <summary>
    /// 客人产品镜袋编号
    /// </summary>
    public string? CustomerSpuBagNumber { get; set; }

    /// <summary>
    /// 品牌代码
    /// </summary>
    public string? BrandCode { get; set; }

    /// <summary>
    /// 品牌名称
    /// </summary>
    public string? BrandName { get; set; }

    /// <summary>
    /// 产品代码
    /// </summary>
    public string? SpuCode { get; set; }

    /// <summary>
    /// 产品名称
    /// </summary>
    public string? SpuName { get; set; }

    /// <summary>
    /// 供应商代码
    /// </summary>
    public string? SupplierCode { get; set; }

    /// <summary>
    /// 供应商名称
    /// </summary>
    public string? SupplierName { get; set; }

    /// <summary>
    /// 供应商编号
    /// </summary>
    public string? SupplierNumber { get; set; }

    /// <summary>
    /// 仓库代码
    /// </summary>
    public string? WarehouseCode { get; set; }

    /// <summary>
    /// 仓库名称
    /// </summary>
    public string? WarehouseName { get; set; }

    /// <summary>
    /// 度数类型(+/-, -/-)
    /// </summary>
    public string? DegreesType { get; set; }

    /// <summary>
    /// 包装信息
    /// </summary>
    public string? PacketInfo { get; set; }

    /// <summary>
    /// 批量订单备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 批量订单项备注
    /// </summary>
    public string? DetailRemark { get; set; }

    /// <summary>
    /// 交货日期
    /// </summary>
    public DateTime? DeliveryOn { get; set; }

    /// <summary>
    /// 下单日期
    /// </summary>
    public DateTime? OrderOn { get; set; }

    /// <summary>
    /// 合计数量
    /// </summary>
    public int Total { get; set; }

    /// <summary>
    /// 订单数量
    /// </summary>
    public int Qty { get; set; }

    /// <summary>
    /// 扣减数量
    /// </summary>
    public int DeductQty { get; set; }

    /// <summary>
    /// 定制数量
    /// </summary>
    public int CustomizedQty { get; set; }

    /// <summary>
    /// 出库数量
    /// </summary>
    public int LeaveStockQty { get; set; }

    /// <summary>
    /// 欠货数量
    /// </summary>
    public int OweQty { get; set; }

    /// <summary>
    /// 货架(负散取 Shelf1, 正散取 Shelf2)
    /// </summary>
    public string? Shelf { get; set; }

    /// <summary>
    /// 度数矩阵明细
    /// </summary>
    public List<EndProductPickingSkuRow> SkuInfos { get; set; } = [];

    /// <summary>
    /// 镜袋图片
    /// </summary>
    public List<PickingGlassesBagRow> GlassesBags { get; set; } = [];

    /// <summary>
    /// 镜片直径颜色
    /// </summary>
    public List<PickingDiameterRow> Diameters { get; set; } = [];

    /// <summary>
    /// 工序
    /// </summary>
    public List<PickingWorkStepRow> WorkSteps { get; set; } = [];
}

/// <summary>
/// 成品捡料单度数矩阵行
/// </summary>
public sealed class EndProductPickingSkuRow
{
    /// <summary>
    /// 度数类型
    /// </summary>
    public string? DegreesType { get; set; }

    /// <summary>
    /// 球镜(×100)
    /// </summary>
    public int SPH { get; set; }

    /// <summary>
    /// 柱镜(×100)
    /// </summary>
    public int CYL { get; set; }

    /// <summary>
    /// 单元格背景色
    /// </summary>
    public string? Color { get; set; }

    /// <summary>
    /// 单元格字色
    /// </summary>
    public string? FontColor { get; set; }

    /// <summary>
    /// 数量(空格子为 null)
    /// </summary>
    public int? Qty { get; set; }
}

/// <summary>
/// 半成品捡料单行: 属性名与 wwwroot/Reports/SemiProductPickingBill.frx 的 Bills 数据源列名逐字一致
/// </summary>
public sealed class SemiProductPickingBillRow
{
    /// <summary>
    /// 行Id(模板不打印, 仅用于报表脚本区分)
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// 类型(抽仓 / 订购)
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// 出库批次号
    /// </summary>
    public string? BatchNumber { get; set; }

    /// <summary>
    /// 业务单号
    /// </summary>
    public string? OrderNumber { get; set; }

    /// <summary>
    /// 客户单号
    /// </summary>
    public string? CustomerOrderNumber { get; set; }

    /// <summary>
    /// 订单参考号
    /// </summary>
    public string? OrderRef { get; set; }

    /// <summary>
    /// 客户PO号
    /// </summary>
    public string? CustomerPONumber { get; set; }

    /// <summary>
    /// 运输方式
    /// </summary>
    public string? TransportWay { get; set; }

    /// <summary>
    /// 门店代码
    /// </summary>
    public string? StoreCode { get; set; }

    /// <summary>
    /// 门店名称
    /// </summary>
    public string? StoreName { get; set; }

    /// <summary>
    /// 客户组代码
    /// </summary>
    public string? CustomerGroupCode { get; set; }

    /// <summary>
    /// 客户组名称
    /// </summary>
    public string? CustomerGroupName { get; set; }

    /// <summary>
    /// 销售产品代码
    /// </summary>
    public string? SalesSpuCode { get; set; }

    /// <summary>
    /// 销售产品名称
    /// </summary>
    public string? SalesSpuName { get; set; }

    /// <summary>
    /// 销售产品描述
    /// </summary>
    public string? SalesSpuDescription { get; set; }

    /// <summary>
    /// 客人产品代码
    /// </summary>
    public string? CustomerSpuCode { get; set; }

    /// <summary>
    /// 客人产品镜袋编号
    /// </summary>
    public string? CustomerSpuBagNumber { get; set; }

    /// <summary>
    /// 品牌代码
    /// </summary>
    public string? BrandCode { get; set; }

    /// <summary>
    /// 品牌名称
    /// </summary>
    public string? BrandName { get; set; }

    /// <summary>
    /// 产品代码
    /// </summary>
    public string? SpuCode { get; set; }

    /// <summary>
    /// 产品名称
    /// </summary>
    public string? SpuName { get; set; }

    /// <summary>
    /// 供应商代码
    /// </summary>
    public string? SupplierCode { get; set; }

    /// <summary>
    /// 供应商名称
    /// </summary>
    public string? SupplierName { get; set; }

    /// <summary>
    /// 供应商编号
    /// </summary>
    public string? SupplierNumber { get; set; }

    /// <summary>
    /// 仓库代码
    /// </summary>
    public string? WarehouseCode { get; set; }

    /// <summary>
    /// 仓库名称
    /// </summary>
    public string? WarehouseName { get; set; }

    /// <summary>
    /// 包装信息
    /// </summary>
    public string? PacketInfo { get; set; }

    /// <summary>
    /// 批量订单备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 批量订单项备注
    /// </summary>
    public string? DetailRemark { get; set; }

    /// <summary>
    /// 交货日期
    /// </summary>
    public DateTime? DeliveryOn { get; set; }

    /// <summary>
    /// 下单日期
    /// </summary>
    public DateTime? OrderOn { get; set; }

    /// <summary>
    /// 合计数量
    /// </summary>
    public int Total { get; set; }

    /// <summary>
    /// 订单数量
    /// </summary>
    public int Qty { get; set; }

    /// <summary>
    /// 扣减数量
    /// </summary>
    public int DeductQty { get; set; }

    /// <summary>
    /// 定制数量
    /// </summary>
    public int CustomizedQty { get; set; }

    /// <summary>
    /// 出库数量
    /// </summary>
    public int LeaveStockQty { get; set; }

    /// <summary>
    /// 欠货数量
    /// </summary>
    public int OweQty { get; set; }

    /// <summary>
    /// 半成品区间明细
    /// </summary>
    public List<SemiProductPickingRangeRow> Ranges { get; set; } = [];

    /// <summary>
    /// 镜袋图片
    /// </summary>
    public List<PickingGlassesBagRow> GlassesBags { get; set; } = [];

    /// <summary>
    /// 工序
    /// </summary>
    public List<PickingWorkStepRow> WorkSteps { get; set; } = [];
}

/// <summary>
/// 半成品区间行
/// </summary>
public sealed class SemiProductPickingRangeRow
{
    /// <summary>
    /// 眼别
    /// </summary>
    public string? EyeType { get; set; }

    /// <summary>
    /// 直径(×100)
    /// </summary>
    public int Diameter { get; set; }

    /// <summary>
    /// 基弧(×100)
    /// </summary>
    public int Base { get; set; }

    /// <summary>
    /// 加光(×100)
    /// </summary>
    public int Add { get; set; }

    /// <summary>
    /// 客户订单号
    /// </summary>
    public string? CustomerOrderCode { get; set; }

    /// <summary>
    /// 双眼数量
    /// </summary>
    public int? RLQty { get; set; }

    /// <summary>
    /// 右眼数量
    /// </summary>
    public int? RQty { get; set; }

    /// <summary>
    /// 左眼数量
    /// </summary>
    public int? LQty { get; set; }
}

/// <summary>
/// 镜片直径颜色行
/// </summary>
public sealed class PickingDiameterRow
{
    /// <summary>
    /// 直径
    /// </summary>
    public int Size { get; set; }

    /// <summary>
    /// 背景色
    /// </summary>
    public string? Color { get; set; }

    /// <summary>
    /// 字色
    /// </summary>
    public string? FontColor { get; set; }
}

/// <summary>
/// 镜袋图片行
/// </summary>
public sealed class PickingGlassesBagRow
{
    /// <summary>
    /// 图片字节
    /// </summary>
    public byte[]? File { get; set; }
}

/// <summary>
/// 工序行
/// </summary>
public sealed class PickingWorkStepRow
{
    /// <summary>
    /// 顺序
    /// </summary>
    public int Sequence { get; set; }

    /// <summary>
    /// 工序代码
    /// </summary>
    public string? WorkStepCode { get; set; }

    /// <summary>
    /// 工序名称
    /// </summary>
    public string? WorkStepName { get; set; }
}
