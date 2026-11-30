using System.Globalization;
using ClosedXML.Excel;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.LeaveWarehouseOrders.Queries;

/// <summary>
/// 导出出仓单查询
/// </summary>
/// <remarks>
/// Java 侧走 FastReport(.fpx 模板), .NET 侧无报表网关, 降级为 ClosedXML 生成 xlsx。
/// </remarks>
public sealed class ExportLeaveWarehouseOrderBillQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">出仓单Id列表</param>
    public ExportLeaveWarehouseOrderBillQuery(List<long>? ids)
    {
        Ids = ids ?? [];
    }

    /// <summary>
    /// 出仓单Id列表
    /// </summary>
    public List<long> Ids { get; }
}

/// <summary>
/// 导出出仓单查询处理器
/// </summary>
public sealed class ExportLeaveWarehouseOrderBillQueryHandler : IQueryHandler<ExportLeaveWarehouseOrderBillQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private static readonly string[] Headers =
    [
        "出仓单号", "出仓日期", "公司", "发货公司", "收货公司", "出库批次号", "关联号",
        "销售产品", "产品代码", "产品名称", "数量", "单价", "金额", "币种", "备注"
    ];

    private readonly ILeaveWarehouseOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出仓单查询服务</param>
    public ExportLeaveWarehouseOrderBillQueryHandler(ILeaveWarehouseOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <summary>
    /// 处理导出出仓单查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件</returns>
    public async Task<FileDto> HandleAsync(ExportLeaveWarehouseOrderBillQuery query, CancellationToken cancellationToken = default)
    {
        try
        {
            List<LeaveWarehouseOrderDto> orders = await _queryService.GetListByIdsAsync(query.Ids, cancellationToken);
            if (orders.Count == 0)
            {
                throw new ApiException("出仓单不存在!");
            }

            using XLWorkbook workbook = new();
            IXLWorksheet sheet = workbook.Worksheets.Add("出仓单");
            for (int column = 0; column < Headers.Length; column++)
            {
                sheet.Cell(1, column + 1).Value = Headers[column];
            }

            int row = 2;
            foreach (LeaveWarehouseOrderDto order in orders)
            {
                foreach (LeaveWarehouseOrderItemDto item in order.LeaveWarehouseOrderItems)
                {
                    sheet.Cell(row, 1).Value = order.Number;
                    sheet.Cell(row, 2).Value = order.CreationTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                    sheet.Cell(row, 3).Value = order.CompanyName ?? string.Empty;
                    sheet.Cell(row, 4).Value = order.SendCompanyName ?? string.Empty;
                    sheet.Cell(row, 5).Value = order.DeliveryCompanyName ?? string.Empty;
                    sheet.Cell(row, 6).Value = item.LeaveStockBatchNumber ?? string.Empty;
                    sheet.Cell(row, 7).Value = item.RelationNumber ?? string.Empty;
                    sheet.Cell(row, 8).Value = item.SalesSpuCode ?? string.Empty;
                    sheet.Cell(row, 9).Value = item.SpuCode ?? string.Empty;
                    sheet.Cell(row, 10).Value = item.SpuName ?? string.Empty;
                    sheet.Cell(row, 11).Value = item.Qty;
                    sheet.Cell(row, 12).Value = item.Price;
                    sheet.Cell(row, 13).Value = item.GetMoney();
                    sheet.Cell(row, 14).Value = item.CurrencyCode ?? string.Empty;
                    sheet.Cell(row, 15).Value = item.Remark ?? string.Empty;
                    row++;
                }
            }

            ExcelUtils.AutoSetWidth(sheet);
            ExcelUtils.AutoSetBorder(sheet);
            byte[] buffer = ExcelUtils.ToBytes(workbook);
            string fileName = "出仓单" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".xlsx";
            return new FileDto(fileName, buffer, ExcelContentType.Xlsx);
        }
        catch (Exception exception) when (exception is not ApiException)
        {
            throw new ApiException($"出仓单生成失败: {exception.Message}");
        }
    }
}
