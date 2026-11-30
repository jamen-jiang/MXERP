using ClosedXML.Excel;
using MXERP.Application.Common.Contracts;
using MXERP.Domain.Common.Enums;

namespace MXERP.Application.Common.Excel;

/// <summary>
/// Sku 明细 Excel 生成/解析服务: 对应 Java 侧 SkuInfoService
/// </summary>
/// <remarks>
/// <para>方法全部按工作表(IXLWorksheet)粒度返回, 调用方可以自己往同一个 XLWorkbook 里叠加多张表,
/// 再决定是写单文件还是打包成 zip。</para>
/// <para>成品是 SPH x CYL 矩阵(行 SPH / 列 CYL, 步长 25 度, 末行末列 SUM 公式, 按直径上色);
/// 半成品是按 (EyeType, Diameter, Base, Add) 汇总的表格, R / L / RL 三列分开写。</para>
/// </remarks>
public interface ISkuInfoService
{
    /// <summary>
    /// 生成成品范围 Excel(新建工作簿): 对应 Java 侧 generateEndProductExcel
    /// </summary>
    /// <param name="skuInfos">明细行</param>
    /// <param name="salesSpuId">销售产品Id(可空)</param>
    /// <param name="spuId">产品Id(可空)</param>
    /// <param name="sheetName">sheet 名前缀(可空)</param>
    /// <param name="qtyType">数量口径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>.xlsx 字节内容</returns>
    Task<byte[]> GenerateEndProductExcelAsync(
        IReadOnlyList<SkuInfoDto> skuInfos,
        long? salesSpuId,
        long? spuId,
        string? sheetName,
        QtyTypeEnum? qtyType,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 生成单张成品 sheet(按明细行首条的产品判定): 对应 Java 侧 generateEndProductSheet
    /// </summary>
    /// <param name="workbook">工作簿</param>
    /// <param name="skuInfos">明细行</param>
    /// <param name="degreesType">度数类型(+/- 或 -/-)</param>
    /// <param name="qtyType">数量口径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工作表, 非成品或无数值返回 null</returns>
    Task<IXLWorksheet?> GenerateEndProductSheetAsync(
        XLWorkbook workbook,
        IReadOnlyList<SkuInfoDto> skuInfos,
        string degreesType,
        QtyTypeEnum? qtyType,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 生成成品 sheet(负散 + 正散两张): 对应 Java 侧 generateEndProductSheets
    /// </summary>
    /// <param name="workbook">工作簿</param>
    /// <param name="skuInfos">明细行</param>
    /// <param name="salesSpuId">销售产品Id(可空)</param>
    /// <param name="spuId">产品Id(可空)</param>
    /// <param name="sheetName">sheet 名前缀(可空, 缺省取产品代码)</param>
    /// <param name="isZeroGenerate">是否生成数量全为 0 的 sheet</param>
    /// <param name="qtyType">数量口径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工作表列表, 非成品返回空列表</returns>
    Task<List<IXLWorksheet>> GenerateEndProductSheetsAsync(
        XLWorkbook workbook,
        IReadOnlyList<SkuInfoDto> skuInfos,
        long? salesSpuId,
        long? spuId,
        string? sheetName,
        bool isZeroGenerate,
        QtyTypeEnum? qtyType,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 按产品Ids批量生成成品 sheet: 对应 Java 侧 generateSpuEndProductSheets
    /// </summary>
    /// <param name="workbook">工作簿</param>
    /// <param name="skuInfos">明细行</param>
    /// <param name="sheetName">sheet 名前缀</param>
    /// <param name="spuIds">产品Id集合</param>
    /// <param name="isZeroGenerate">是否生成数量全为 0 的 sheet</param>
    /// <param name="qtyType">数量口径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工作表列表</returns>
    Task<List<IXLWorksheet>> GenerateSpuEndProductSheetsAsync(
        XLWorkbook workbook,
        IReadOnlyList<SkuInfoDto> skuInfos,
        string? sheetName,
        long[] spuIds,
        bool isZeroGenerate,
        QtyTypeEnum? qtyType,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 按销售产品Ids批量生成成品 sheet: 对应 Java 侧 generateSalesSpuEndProductSheets
    /// </summary>
    /// <param name="workbook">工作簿</param>
    /// <param name="skuInfos">明细行</param>
    /// <param name="sheetName">sheet 名前缀</param>
    /// <param name="salesSpuIds">销售产品Id集合</param>
    /// <param name="isZeroGenerate">是否生成数量全为 0 的 sheet</param>
    /// <param name="qtyType">数量口径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工作表列表</returns>
    Task<List<IXLWorksheet>> GenerateSalesSpuEndProductSheetsAsync(
        XLWorkbook workbook,
        IReadOnlyList<SkuInfoDto> skuInfos,
        string? sheetName,
        long[] salesSpuIds,
        bool isZeroGenerate,
        QtyTypeEnum? qtyType,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 生成半成品 sheet(单产品): 对应 Java 侧 generateSemiProductSheet
    /// </summary>
    /// <param name="workbook">工作簿</param>
    /// <param name="skuInfos">明细行</param>
    /// <param name="salesSpuId">销售产品Id(可空)</param>
    /// <param name="spuId">产品Id(可空)</param>
    /// <param name="sheetName">sheet 名(可空, 缺省取产品代码)</param>
    /// <param name="qtyType">数量口径</param>
    /// <param name="isShowEmpty">是否显示数量为 0 的行</param>
    /// <param name="beginRow">表头所在行(1-based)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工作表</returns>
    Task<IXLWorksheet> GenerateSemiProductSheetAsync(
        XLWorkbook workbook,
        IReadOnlyList<SkuInfoDto> skuInfos,
        long? salesSpuId,
        long? spuId,
        string? sheetName,
        QtyTypeEnum? qtyType,
        bool isShowEmpty,
        int beginRow,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// 生成半成品 sheet(多产品, 带 SpuCode 列): 对应 Java 侧 generateSpuSemiProductSheet
    /// </summary>
    /// <param name="skuInfos">明细行</param>
    /// <param name="workbook">工作簿</param>
    /// <param name="sheetName">sheet 名</param>
    /// <param name="spuIds">产品Id集合</param>
    /// <param name="qtyType">数量口径</param>
    /// <param name="isShowEmpty">是否显示数量为 0 的行</param>
    /// <param name="beginRow">表头所在行(1-based)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工作表</returns>
    Task<IXLWorksheet> GenerateSpuSemiProductSheetAsync(
        IReadOnlyList<SkuInfoDto> skuInfos,
        XLWorkbook workbook,
        string? sheetName,
        long[] spuIds,
        QtyTypeEnum? qtyType,
        bool isShowEmpty,
        int beginRow,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Excel 转成品/半成品明细: 对应 Java 侧 convertToRanges
    /// </summary>
    /// <param name="stream">Excel 内容</param>
    /// <param name="salesSpuId">销售产品Id(可空)</param>
    /// <param name="spuId">产品Id(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>明细行列表</returns>
    Task<List<SkuInfoDto>> ConvertToRangesAsync(
        Stream stream,
        long? salesSpuId,
        long? spuId,
        CancellationToken cancellationToken = default);
}
