using System.Globalization;
using MXERP.Application.Common.Attributes;
using ClosedXML.Excel;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockBatches.Queries;

/// <summary>
/// 导出出库批次装箱列表: 对齐 Java 侧 ExportLeaveStockBatchPackingListQueryHandler
/// </summary>
public sealed class ExportLeaveStockBatchPackingListQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">出库批次Id列表</param>
    public ExportLeaveStockBatchPackingListQuery(List<long> ids)
    {
        Ids = ids ?? [];
    }

    /// <summary>
    /// 出库批次Id列表
    /// </summary>
    public List<long> Ids { get; private set; }
}

/// <summary>
/// 导出出库批次装箱列表处理器
/// </summary>
public sealed class ExportLeaveStockBatchPackingListQueryHandler : IQueryHandler<ExportLeaveStockBatchPackingListQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private static readonly string[] Headers =
    [
        "PO number", "Diameter", "Sku", "HKO code", "Description", "Shipment qty/pc",
    ];

    private readonly ILeaveStockBatchQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出库批次查询服务</param>
    public ExportLeaveStockBatchPackingListQueryHandler(ILeaveStockBatchQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportLeaveStockBatchPackingListQuery query, CancellationToken cancellationToken)
    {
        try
        {
            List<LeaveStockBatchDto> list = await _queryService.GetListByIdsAsync(query.Ids, cancellationToken);

            using XLWorkbook workbook = new();
            IXLWorksheet sheet = workbook.Worksheets.Add("PackingList");

            for (int i = 0; i < Headers.Length; i++)
            {
                IXLCell cell = sheet.Cell(1, i + 1);
                cell.Value = Headers[i];
                cell.Style.Font.Bold = true;
            }

            int rowIndex = 2;
            foreach (LeaveStockBatchDto batch in list)
            {
                string? number = BuildPoNumber(batch);

                // 近视(SPH <= 0): CYL 降序、SPH 降序
                List<LeaveStockBatchItemDto> near = batch.SkuInfos
                    .Where(x => (x.SkuAttributes?.Sph ?? 0) <= 0)
                    .OrderByDescending(x => (x.SkuAttributes?.Cyl ?? 0))
                    .ThenByDescending(x => (x.SkuAttributes?.Sph ?? 0))
                    .ToList();
                rowIndex = WriteRows(sheet, rowIndex, near, batch, number);

                // 老花(SPH > 0): CYL 降序、SPH 升序
                List<LeaveStockBatchItemDto> presbyopia = batch.SkuInfos
                    .Where(x => (x.SkuAttributes?.Sph ?? 0) > 0)
                    .OrderByDescending(x => (x.SkuAttributes?.Cyl ?? 0))
                    .ThenBy(x => (x.SkuAttributes?.Sph ?? 0))
                    .ToList();
                rowIndex = WriteRows(sheet, rowIndex, presbyopia, batch, number);
            }

            ExcelUtils.AutoSetWidth(sheet);
            ExcelUtils.AutoSetBorder(sheet);

            byte[] buffer = ExcelUtils.ToBytes(workbook);
            string fileName = "出库批次装箱列表" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".xlsx";
            return new FileDto(fileName, buffer, ExcelContentType.Xlsx);
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"导出出库批次装箱列表失败: {exception.Message}");
        }
    }

    /// <summary>
    /// 写一批明细行
    /// </summary>
    /// <param name="sheet">工作表</param>
    /// <param name="rowIndex">起始行</param>
    /// <param name="items">明细</param>
    /// <param name="batch">出库批次</param>
    /// <param name="number">PO number</param>
    /// <returns>下一行号</returns>
    private static int WriteRows(IXLWorksheet sheet, int rowIndex, List<LeaveStockBatchItemDto> items, LeaveStockBatchDto batch, string? number)
    {
        foreach (LeaveStockBatchItemDto item in items)
        {
            if ((item.LeaveStockQty ?? 0) <= 0)
            {
                continue;
            }

            int sph = (item.SkuAttributes?.Sph ?? 0);
            int cyl = (item.SkuAttributes?.Cyl ?? 0);
            object? size = AttributeValueReader.Get(item.OtherAttributes, "Size");

            sheet.Cell(rowIndex, 1).Value = number ?? string.Empty;
            sheet.Cell(rowIndex, 2).Value = (size is null ? string.Empty : size.ToString()) + "mm";
            sheet.Cell(rowIndex, 3).Value = FormatSku(sph, cyl);
            sheet.Cell(rowIndex, 4).Value = batch.SalesSpuCode ?? string.Empty;
            sheet.Cell(rowIndex, 5).Value = batch.SalesSpuDescription ?? string.Empty;
            sheet.Cell(rowIndex, 6).Value = item.LeaveStockQty ?? 0;
            rowIndex++;
        }

        return rowIndex;
    }

    /// <summary>
    /// 组装 PO number
    /// </summary>
    /// <param name="batch">出库批次</param>
    /// <returns>PO number</returns>
    private static string? BuildPoNumber(LeaveStockBatchDto batch)
    {
        string? poNumber = batch.RelationCustomerPONumber;
        string? customerOrderNumber = batch.RelationCustomerOrderNumber;
        if (customerOrderNumber is not null)
        {
            string[] parts = customerOrderNumber.Split('-');
            if (parts.Length > 1)
            {
                return "#" + parts[1] + "(" + (poNumber ?? string.Empty) + ")";
            }
        }

        return poNumber;
    }

    /// <summary>
    /// 格式化 Sku
    /// </summary>
    /// <param name="sph">SPH</param>
    /// <param name="cyl">CYL</param>
    /// <returns>Sku 文本</returns>
    private static string FormatSku(int sph, int cyl)
    {
        string sphText = "S" + (sph > 0 ? "+" : "-") + (Math.Abs(sph) / 100d).ToString("0.00", CultureInfo.InvariantCulture);
        string cylText = "C-" + (Math.Abs(cyl) / 100d).ToString("0.00", CultureInfo.InvariantCulture);
        return sphText + ";" + cylText;
    }

}
