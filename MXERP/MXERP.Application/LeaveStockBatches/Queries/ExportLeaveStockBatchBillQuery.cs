using System.Globalization;
using ClosedXML.Excel;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using MXERP.Domain.Common.Enums;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockBatches.Queries;

/// <summary>
/// 导出出库批次捡料单
/// </summary>
/// <remarks>
/// Java 侧用 FastReport(ReportGateway.exportFastReport + .fpx 模板) 输出; .NET 侧没有报表网关,
/// 这里按同一份数据(成品/半成品捡料单结构)直接生成 xlsx, 文件名与异常文案保持一致。
/// </remarks>
public sealed class ExportLeaveStockBatchBillQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">出库批次Id列表</param>
    public ExportLeaveStockBatchBillQuery(List<long> ids)
    {
        Ids = ids ?? [];
    }

    /// <summary>出库批次Id列表</summary>
    public List<long> Ids { get; private set; }
}

/// <summary>
/// 导出出库批次捡料单处理器
/// </summary>
public sealed class ExportLeaveStockBatchBillQueryHandler : IQueryHandler<ExportLeaveStockBatchBillQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const string FontName = "Calibri";

    private static readonly string[] Headers =
    [
        "批次号", "批量订单号", "客户单号", "公司订单编号", "客户PO号", "门店", "公司",
        "销售产品", "客人产品", "镜袋编号", "产品", "供应商", "仓库", "SPH", "CYL", "直径", "数量",
    ];

    private readonly ILeaveStockBatchQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出库批次查询服务</param>
    public ExportLeaveStockBatchBillQueryHandler(ILeaveStockBatchQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportLeaveStockBatchBillQuery query, CancellationToken cancellationToken)
    {
        List<LeaveStockBatchDto> list = await _queryService.GetListByIdsAsync(query.Ids, cancellationToken);
        if (list.Count == 0)
        {
            throw new ApiException("出库批次不存在!");
        }

        try
        {
            using XLWorkbook workbook = new();
            ExcelUtils.ApplyCalibriFont(workbook);
            IXLWorksheet sheet = workbook.Worksheets.Add("PickingBill");

            for (int i = 0; i < Headers.Length; i++)
            {
                IXLCell cell = sheet.Cell(1, i + 1);
                cell.Value = Headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontName = FontName;
            }

            int rowIndex = 2;
            foreach (LeaveStockBatchDto batch in list)
            {
                foreach (LeaveStockBatchItemDto item in batch.SkuInfos)
                {
                    sheet.Cell(rowIndex, 1).Value = batch.Number;
                    sheet.Cell(rowIndex, 2).Value = batch.RelationNumber;
                    sheet.Cell(rowIndex, 3).Value = batch.RelationCustomerOrderNumber ?? string.Empty;
                    sheet.Cell(rowIndex, 4).Value = batch.RelationOrderRef ?? string.Empty;
                    sheet.Cell(rowIndex, 5).Value = batch.RelationCustomerPONumber ?? string.Empty;
                    sheet.Cell(rowIndex, 6).Value = batch.StoreName ?? string.Empty;
                    sheet.Cell(rowIndex, 7).Value = batch.CompanyName ?? string.Empty;
                    sheet.Cell(rowIndex, 8).Value = batch.SalesSpuCode ?? string.Empty;
                    sheet.Cell(rowIndex, 9).Value = batch.CustomerSpuCode ?? string.Empty;
                    sheet.Cell(rowIndex, 10).Value = batch.CustomerSpuBagNumber ?? string.Empty;
                    sheet.Cell(rowIndex, 11).Value = item.SpuCode ?? string.Empty;
                    sheet.Cell(rowIndex, 12).Value = item.SupplierCode ?? string.Empty;
                    sheet.Cell(rowIndex, 13).Value = item.WarehouseCode ?? string.Empty;
                    sheet.Cell(rowIndex, 14).Value = ToInt(GetAttribute(item.SkuAttributes, "SPH"));
                    sheet.Cell(rowIndex, 15).Value = ToInt(GetAttribute(item.SkuAttributes, "CYL"));
                    sheet.Cell(rowIndex, 16).Value = GetAttribute(item.OtherAttributes, "Size")?.ToString() ?? string.Empty;
                    sheet.Cell(rowIndex, 17).Value = item.Qty;
                    rowIndex++;
                }
            }

            ExcelUtils.AutoSetWidth(sheet);
            ExcelUtils.AutoSetBorder(sheet);

            byte[] buffer = ExcelUtils.ToBytes(workbook);
            string fileName = "出库单" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".xlsx";
            return new FileDto(fileName, buffer, ExcelContentType.Xlsx);
        }
        catch (Exception exception) when (exception is not ApiException)
        {
            throw new ApiException($"出库单生成失败: {exception.Message}");
        }
    }

    /// <summary>
    /// 读取属性
    /// </summary>
    /// <param name="attributes">属性字典</param>
    /// <param name="key">键</param>
    /// <returns>属性值</returns>
    private static object? GetAttribute(SortedDictionary<string, object?>? attributes, string key)
    {
        if (attributes is null)
        {
            return null;
        }

        if (attributes.TryGetValue(key, out object? value))
        {
            return value;
        }

        // JSON 落库时键名可能被转成 camelCase(SPH -> sph), 这里按忽略大小写再兜一次
        foreach (KeyValuePair<string, object?> pair in attributes)
        {
            if (string.Equals(pair.Key, key, StringComparison.OrdinalIgnoreCase))
            {
                return pair.Value;
            }
        }

        return null;
    }

    /// <summary>
    /// 转整数
    /// </summary>
    /// <param name="value">值</param>
    /// <returns>整数</returns>
    private static int ToInt(object? value)
    {
        if (value is null)
        {
            return 0;
        }

        if (value is int intValue)
        {
            return intValue;
        }

        return int.TryParse(value.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed) ? parsed : 0;
    }
}
