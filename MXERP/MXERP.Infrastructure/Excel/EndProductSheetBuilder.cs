using Snow.Excel;
using System.Globalization;
using MXERP.Application.Common.Contracts;
using MXERP.Application.Common.Excel;
using MXERP.Application.Warehouses.Queries;
using MXERP.Common.Compression;
using Snow.DependencyInjection;

namespace MXERP.Infrastructure.Excel;

/// <summary>
/// 成品度数矩阵导出器: 按 (单据号, 产品, 仓库) 组合打包 zip, 每个条目是一份多 sheet 的 xlsx
/// </summary>
/// <remarks>
/// <para>矩阵本身由 <see cref="ISkuInfoService"/> 生成(与 Java 侧 SkuInfoService 一一对应),
/// 这里只负责: 解析产品/仓库、拼条目名、写表头行、加边框与列宽、打包 zip。</para>
/// <para>非成品或没有数值的产品不出条目。</para>
/// </remarks>
[ScopedService]
public sealed class EndProductSheetBuilder : IEndProductSheetBuilder
{
    private const string NumberFormat = "0.####";

    private readonly ISkuInfoService _skuInfoService;
    private readonly IWarehouseQueryService _warehouseQueryService;
    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="skuInfoService">Sku 明细 Excel 服务</param>
    /// <param name="warehouseQueryService">仓库查询服务</param>
    /// <param name="excelWriter">Excel 写端口</param>
    public EndProductSheetBuilder(
        ISkuInfoService skuInfoService,
        IWarehouseQueryService warehouseQueryService,
        IExcelWriter excelWriter)
    {
        _skuInfoService = skuInfoService;
        _warehouseQueryService = warehouseQueryService;
        _excelWriter = excelWriter;
    }

    /// <inheritdoc />
    public async Task<byte[]> BuildZipAsync(IReadOnlyList<EndProductSheetExportRequest> requests, CancellationToken cancellationToken = default)
    {
        using ZipPackage zipPackage = new();

        foreach (EndProductSheetExportRequest request in requests)
        {
            byte[]? content = await BuildEntryAsync(request, cancellationToken);

            if (content is null)
            {
                continue;
            }

            string entryName = await BuildEntryNameAsync(request, cancellationToken);
            await zipPackage.AddEntryAsync(entryName, content, cancellationToken);
        }

        return zipPackage.ToArray();
    }

    /// <summary>
    /// 生成一个 (单据号, 产品, 仓库) 组合的 xlsx, 非成品或无数据返回 null
    /// </summary>
    /// <param name="request">导出请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>xlsx 字节流, 无需导出时为 null</returns>
    private async Task<byte[]?> BuildEntryAsync(EndProductSheetExportRequest request, CancellationToken cancellationToken)
    {
        long? spuId = request.SpuId ?? request.SkuInfos.Select(x => x.SpuId).FirstOrDefault(x => x is not null);

        if (request.SalesSpuId is null && spuId is null)
        {
            return null;
        }

        ExcelWorkbook workbook = new();

        // 非成品不出 sheet: 服务内部判定产品类型后返回空列表
        List<SkuInfoDto> endProductSkuInfos = [.. request.SkuInfos];

        if (request.SalesSpuId is not null && endProductSkuInfos.Count == 0)
        {
            endProductSkuInfos.Add(new SkuInfoDto { SalesSpuId = request.SalesSpuId });
        }

        if (request.SalesSpuId is null && spuId is not null)
        {
            if (endProductSkuInfos.Count == 0)
            {
                endProductSkuInfos.Add(new SkuInfoDto { SpuId = spuId });
            }
            else
            {
                endProductSkuInfos[0] = endProductSkuInfos[0].WithProduct(null, spuId);
            }
        }

        List<ExcelSheet> sheets = await _skuInfoService.WriteEndProductSheetsAsync(
            endProductSkuInfos,
            request.SheetName,
            isZeroGenerate: false,
            qtyType: null,
            cancellationToken);
        ExcelUtils.AddSheets(workbook, sheets);

        if (sheets.Count == 0)
        {
            return null;
        }

        foreach (ExcelSheet sheet in workbook.Sheets)
        {
            WriteHeadRow(sheet, request.Number, request.SkuInfos[0].SpuCode, request.SkuInfos[0].SpuName);
            ExcelUtils.AutoSetBorder(sheet);

            if (request.AutoSetColumnWidth)
            {
                ExcelUtils.AutoSetWidth(sheet);
            }
        }

        return _excelWriter.Write(workbook);
    }

    /// <summary>
    /// 组装 zip 条目名: 单据号-产品代码-产品名称-仓库代码-(数量).xlsx
    /// </summary>
    /// <param name="request">导出请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>条目名</returns>
    private async Task<string> BuildEntryNameAsync(EndProductSheetExportRequest request, CancellationToken cancellationToken)
    {
        string warehouseCode = string.Empty;

        if (request.WarehouseId is not null)
        {
            WarehouseDto? warehouse = await _warehouseQueryService.GetByIdAsync(request.WarehouseId.Value, cancellationToken);
            warehouseCode = warehouse?.Code ?? string.Empty;
        }

        double totalQty = request.SkuInfos.Sum(x => x.Qty);
        string qtyText = totalQty.ToString(NumberFormat, CultureInfo.InvariantCulture);

        return string.Concat(
            request.Number, "-",
            request.SkuInfos[0].SpuCode ?? string.Empty, "-",
            request.SkuInfos[0].SpuName ?? string.Empty, "-",
            warehouseCode, "-(", qtyText, ").xlsx");
    }

    /// <summary>
    /// 写表头行: A 列单据号, M 列产品代码, P 列产品名称(与 Java 的 cell(0)/cell(12)/cell(15) 对齐)
    /// </summary>
    /// <param name="sheet">工作表</param>
    /// <param name="number">单据号</param>
    /// <param name="spuCode">产品代码</param>
    /// <param name="spuName">产品名称</param>
    private static void WriteHeadRow(ExcelSheet sheet, string number, string? spuCode, string? spuName)
    {
        sheet.Cell(1, 1).Value = number ?? string.Empty;
        sheet.Cell(1, 13).Value = spuCode ?? string.Empty;
        sheet.Cell(1, 16).Value = spuName ?? string.Empty;
    }
}
