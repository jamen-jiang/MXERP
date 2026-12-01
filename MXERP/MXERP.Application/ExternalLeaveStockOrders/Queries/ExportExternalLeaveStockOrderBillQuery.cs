using System.Globalization;
using ClosedXML.Excel;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using MXERP.Domain.ExternalLeaveStockOrders;
using Snow.Messaging;

namespace MXERP.Application.ExternalLeaveStockOrders.Queries;

/// <summary>
/// 导出外部出库单(对应 Java ExportExternalLeaveStockOrderBillQuery)
/// </summary>
/// <remarks>Java 侧用 FastReport(ReportGateway + ExternalLeaveStockOrderBill.frx) 输出 .fpx; .NET 侧没有报表网关,
/// 这里按同一份数据直接生成 xlsx, 文件名与异常文案保持一致。</remarks>
public sealed class ExportExternalLeaveStockOrderBillQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">外部出库单Id列表</param>
    public ExportExternalLeaveStockOrderBillQuery(List<long>? ids)
    {
        Ids = ids ?? [];
    }

    /// <summary>外部出库单Id列表</summary>
    public List<long> Ids { get; private set; }
}

/// <summary>
/// 导出外部出库单处理器
/// </summary>
public sealed class ExportExternalLeaveStockOrderBillQueryHandler : IQueryHandler<ExportExternalLeaveStockOrderBillQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const string FontName = "Calibri";

    private static readonly string[] Headers =
    [
        "单号", "产品类型", "客户单号", "客户PO号", "门店代码", "门店名称", "公司代码", "公司名称",
        "销售产品代码", "销售产品名称", "产品代码", "产品名称", "供应商代码", "来单数量", "出库数量",
        "状态", "订单时间", "预出货时间", "是否打印", "打印人", "打印时间", "完成人", "完成时间",
        "取消人", "取消时间", "备注",
    ];

    private readonly ICommandBus _commandBus;
    private readonly IExternalLeaveStockOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryService">外部出库单查询服务</param>
    public ExportExternalLeaveStockOrderBillQueryHandler(ICommandBus commandBus, IExternalLeaveStockOrderQueryService queryService)
    {
        _commandBus = commandBus;
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportExternalLeaveStockOrderBillQuery query, CancellationToken cancellationToken = default)
    {
        // 与 Java 一致: 导出前先逐张打打印标记
        foreach (long id in query.Ids)
        {
            await _commandBus.SendAsync(new Commands.PrintExternalLeaveStockOrderCommand(id), cancellationToken);
        }

        List<ExternalLeaveStockOrderDto> list = await _queryService.GetListByIdsAsync(query.Ids, cancellationToken);
        if (list.Count == 0)
        {
            throw new ApiException("外部出库单为空!");
        }

        try
        {
            using XLWorkbook workbook = new();
            ExcelUtils.ApplyCalibriFont(workbook);
            IXLWorksheet sheet = workbook.Worksheets.Add("ExternalLeaveStockOrder");

            for (int i = 0; i < Headers.Length; i++)
            {
                IXLCell cell = sheet.Cell(1, i + 1);
                cell.Value = Headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontName = FontName;
            }

            int rowIndex = 2;
            foreach (ExternalLeaveStockOrderDto item in list)
            {
                sheet.Cell(rowIndex, 1).Value = item.Number;
                sheet.Cell(rowIndex, 2).Value = item.ProductType;
                sheet.Cell(rowIndex, 3).Value = item.CustomerOrderNumber;
                sheet.Cell(rowIndex, 4).Value = item.CustomerPONumber ?? string.Empty;
                sheet.Cell(rowIndex, 5).Value = item.StoreCode ?? string.Empty;
                sheet.Cell(rowIndex, 6).Value = item.StoreName ?? string.Empty;
                sheet.Cell(rowIndex, 7).Value = item.CompanyCode ?? string.Empty;
                sheet.Cell(rowIndex, 8).Value = item.CompanyName ?? string.Empty;
                sheet.Cell(rowIndex, 9).Value = item.SalesSpuCode ?? string.Empty;
                sheet.Cell(rowIndex, 10).Value = item.SalesSpuName ?? string.Empty;
                sheet.Cell(rowIndex, 11).Value = item.SpuCode ?? string.Empty;
                sheet.Cell(rowIndex, 12).Value = item.SpuName ?? string.Empty;
                sheet.Cell(rowIndex, 13).Value = item.SupplierCode ?? string.Empty;
                sheet.Cell(rowIndex, 14).Value = item.OrderQty;
                sheet.Cell(rowIndex, 15).Value = item.Qty;
                sheet.Cell(rowIndex, 16).Value = item.Status;
                sheet.Cell(rowIndex, 17).Value = item.OrderOn.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                sheet.Cell(rowIndex, 18).Value = item.DeliveryOn?.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) ?? string.Empty;
                sheet.Cell(rowIndex, 19).Value = item.IsPrinted ? "是" : "否";
                sheet.Cell(rowIndex, 20).Value = item.PrintedByName ?? string.Empty;
                sheet.Cell(rowIndex, 21).Value = item.PrintedOn?.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) ?? string.Empty;
                sheet.Cell(rowIndex, 22).Value = item.FinishedByName ?? string.Empty;
                sheet.Cell(rowIndex, 23).Value = item.FinishedOn?.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) ?? string.Empty;
                sheet.Cell(rowIndex, 24).Value = item.CanceledByName ?? string.Empty;
                sheet.Cell(rowIndex, 25).Value = item.CanceledOn?.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) ?? string.Empty;
                sheet.Cell(rowIndex, 26).Value = item.Remark ?? string.Empty;
                rowIndex++;
            }

            ExcelUtils.AutoSetWidth(sheet);
            ExcelUtils.AutoSetBorder(sheet);

            byte[] buffer = ExcelUtils.ToBytes(workbook);
            string fileName = "外部出库单" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".xlsx";

            return new FileDto(fileName, buffer, ExcelContentType.Xlsx);
        }
        catch (Exception exception) when (exception is not ApiException)
        {
            throw new ApiException("外部出库单生成失败:" + exception.Message);
        }
    }
}
