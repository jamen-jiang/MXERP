using MXERP.Application.Common.Contracts;

namespace MXERP.Application.Common.Contracts;

/// <summary>
/// 成品度数矩阵导出请求: 一个 (单据号, 产品, 仓库) 组合产出一个 zip 条目
/// </summary>
/// <remarks>
/// 对应 Java 侧 Export*DetailsQueryHandler 里逐单据逐 (SpuId, WarehouseId) 组合调
/// skuInfoService.generateEndProductSheets 的那一层入参。
/// </remarks>
public sealed class EndProductSheetExportRequest
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="number">单据号(写到每个 sheet 的第 1 行第 1 列)</param>
    /// <param name="spuId">产品Id, 为空时按 <paramref name="salesSpuId"/> 走销售产品</param>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="warehouseId">仓库Id</param>
    /// <param name="skuInfos">该组合下的明细行</param>
    /// <param name="sheetName">sheet 名前缀, 为空取产品代码</param>
    /// <param name="autoSetColumnWidth">是否自动列宽(采购单要, 入库单不要, 与 Java 两侧一致)</param>
    public EndProductSheetExportRequest(
        string number,
        long? spuId,
        long? salesSpuId,
        long? warehouseId,
        IReadOnlyList<SkuInfoDto> skuInfos,
        string? sheetName = null,
        bool autoSetColumnWidth = false)
    {
        Number = number;
        SpuId = spuId;
        SalesSpuId = salesSpuId;
        WarehouseId = warehouseId;
        SkuInfos = skuInfos ?? [];
        SheetName = sheetName;
        AutoSetColumnWidth = autoSetColumnWidth;
    }

    /// <summary>
    /// 单据号
    /// </summary>
    public string Number { get; }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long? SpuId { get; }

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long? SalesSpuId { get; }

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long? WarehouseId { get; }

    /// <summary>
    /// 明细行
    /// </summary>
    public IReadOnlyList<SkuInfoDto> SkuInfos { get; }

    /// <summary>
    /// sheet 名前缀
    /// </summary>
    public string? SheetName { get; }

    /// <summary>
    /// 是否自动列宽
    /// </summary>
    public bool AutoSetColumnWidth { get; }
}
