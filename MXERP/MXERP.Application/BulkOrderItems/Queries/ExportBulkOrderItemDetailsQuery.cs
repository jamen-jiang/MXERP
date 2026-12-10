using Snow.Excel;
using System.Globalization;
using MXERP.Application.Common.Contracts;
using MXERP.Application.Common.Excel;
using MXERP.Common.Responses;
using MXERP.Domain.Common.Enums;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.BulkOrderItems.Queries;

/// <summary>
/// 导出批量订单项明细列表(对应 Java ExportBulkOrderItemDetailsQuery)
/// </summary>
public sealed class ExportBulkOrderItemDetailsQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public ExportBulkOrderItemDetailsQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">批量订单项Id集合</param>
    public ExportBulkOrderItemDetailsQuery(List<long>? ids)
    {
        Ids = ids ?? [];
    }

    /// <summary>
    /// 批量订单项Id集合
    /// </summary>
    public List<long> Ids { get; set; } = [];
}

/// <summary>
/// 导出批量订单项明细列表处理器
/// </summary>
public sealed class ExportBulkOrderItemDetailsQueryHandler : IQueryHandler<ExportBulkOrderItemDetailsQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private readonly IBulkOrderItemQueryService _bulkOrderItemQueryService;
    private readonly ISkuInfoService _skuInfoService;
    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderItemQueryService">批量订单项查询服务</param>
    /// <param name="skuInfoService">Sku信息服务</param>
    /// <param name="excelWriter">Excel 写端口</param>
    public ExportBulkOrderItemDetailsQueryHandler(
        IBulkOrderItemQueryService bulkOrderItemQueryService,
        ISkuInfoService skuInfoService,
        IExcelWriter excelWriter)
    {
        _bulkOrderItemQueryService = bulkOrderItemQueryService;
        _skuInfoService = skuInfoService;
        _excelWriter = excelWriter;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportBulkOrderItemDetailsQuery query, CancellationToken cancellationToken)
    {
        List<BulkOrderItemViewResponse> list = await _bulkOrderItemQueryService.GetListByIdsAsync(query.Ids, cancellationToken);

        try
        {
            ExcelWorkbook workbook = new();
            WriteSummarySheet(workbook, list);

            // 1. 明细总数: 批量订单项按销售产品汇总, 清空 SpuId 以走 SalesSpuId
            List<SkuInfoDto> allSkuInfos = [.. list
                .SelectMany(x => x.SkuInfos)
                .Cast<SkuInfoDto>()
                .Select(x => x.WithProduct(x.SalesSpuId, null))];

            if (allSkuInfos.Count > 0)
            {
                List<ExcelSheet> totalSheets = await _skuInfoService.WriteEndProductSheetsAsync(allSkuInfos, "明细总数", isZeroGenerate: false, QtyTypeEnum.Qty, cancellationToken);
                ExcelUtils.AddSheets(workbook, totalSheets);
            }

            foreach (BulkOrderItemViewResponse item in list)
            {
                string rawName = (item.Number ?? string.Empty) + "(" + (item.SalesSpuCode ?? string.Empty) + ")";
                string sheetName = rawName.Length > 30 ? rawName[..30] : rawName;

                List<SkuInfoDto> skuInfos = item.SkuInfos.Cast<SkuInfoDto>().ToList();
                List<ExcelSheet> sheets = await _skuInfoService.WriteEndProductSheetsAsync(skuInfos, sheetName, false, QtyTypeEnum.Qty, cancellationToken);
                ExcelUtils.AddSheets(workbook, sheets);
                foreach (ExcelSheet sheet in sheets)
                {
                    sheet.Cell(1, 2).Value = "客人单号:";
                    sheet.Cell(1, 3).Value = item.CustomerOrderNumber ?? string.Empty;
                    sheet.Cell(1, 5).Value = "销售镜种:";
                    sheet.Cell(1, 6).Value = item.SalesSpuCode ?? string.Empty;
                    sheet.Cell(1, 11).Value = "客人镜种:";
                    sheet.Cell(1, 12).Value = item.CustomerSpuCode ?? string.Empty;
                    sheet.Cell(1, 14).Value = "来单时间:";
                    sheet.Cell(1, 15).Value = item.CreationTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                    ExcelUtils.AutoSetWidth(sheet);
                    ExcelUtils.AutoSetBorder(sheet);
                }
            }

            byte[] buffer = _excelWriter.Write(workbook);
            string fileName = "批量订单项明细列表" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".xlsx";
            return new FileDto(fileName, buffer);
        }
        catch (Exception exception) when (exception is not BusinessException and not OperationCanceledException)
        {
            throw new UserFriendlyException("导出批量订单项明细失败: " + exception.Message);
        }
    }

    /// <summary>
    /// 写总表
    /// </summary>
    /// <param name="workbook">工作簿</param>
    /// <param name="list">订单项列表</param>
    private static void WriteSummarySheet(ExcelWorkbook workbook, IReadOnlyList<BulkOrderItemViewResponse> list)
    {
        ExcelSheet sheet = workbook.AddSheet(ExcelUtils.SafeSheetName(workbook, "总表"));
        string[] headers = ["客人单号", "门店", "公司", "销售镜种", "客人镜种", "来单时间", "近视", "老花", "总数"];

        for (int i = 0; i < headers.Length; i++)
        {
            ExcelCell cell = sheet.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.FontBold = true;
        }

        int rowIndex = 2;
        foreach (BulkOrderItemViewResponse item in list)
        {
            sheet.Cell(rowIndex, 1).Value = item.CustomerOrderNumber ?? string.Empty;
            sheet.Cell(rowIndex, 2).Value = item.StoreCode ?? string.Empty;
            sheet.Cell(rowIndex, 3).Value = item.CompanyCode ?? string.Empty;
            sheet.Cell(rowIndex, 4).Value = item.SalesSpuCode ?? string.Empty;
            sheet.Cell(rowIndex, 5).Value = item.CustomerSpuCode ?? string.Empty;
            sheet.Cell(rowIndex, 6).Value = item.CreationTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

            double near = item.SkuInfos.Where(x => ToInt(GetSph(x)) <= 0).Sum(x => x.Qty);
            double presbyopia = item.SkuInfos.Where(x => ToInt(GetSph(x)) > 0).Sum(x => x.Qty);
            double total = item.SkuInfos.Sum(x => x.Qty);

            sheet.Cell(rowIndex, 7).Value = near;
            sheet.Cell(rowIndex, 8).Value = presbyopia;
            sheet.Cell(rowIndex, 9).Value = total;
            rowIndex++;
        }

        ExcelUtils.AutoSetWidth(sheet);
        ExcelUtils.AutoSetBorder(sheet);
    }

    /// <summary>
    /// 取 Sku 属性中的 SPH
    /// </summary>
    /// <param name="skuInfo">销售Sku行</param>
    /// <returns>SPH 原始值(可空)</returns>
    private static object? GetSph(SkuInfoDto skuInfo)
    {
        return skuInfo.SkuAttributes?.Sph;
    }

    /// <summary>
    /// 安全转 int
    /// </summary>
    /// <param name="value">原始值</param>
    /// <returns>整数值, 无法解析返回 0</returns>
    private static int ToInt(object? value)
    {
        if (value == null)
        {
            return 0;
        }

        return value switch
        {
            int intValue => intValue,
            long longValue => (int)longValue,
            double doubleValue => (int)doubleValue,
            decimal decimalValue => (int)decimalValue,
            _ => int.TryParse(value.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out int parsed) ? parsed : 0,
        };
    }
}
