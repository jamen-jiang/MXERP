using System.Globalization;
using System.IO.Compression;
using ClosedXML.Excel;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.LeaveWarehouseOrders.Queries;

/// <summary>
/// 导出发票查询
/// </summary>
/// <remarks>
/// Java 侧走 FastReport 模板(InvoiceBill.xlsx) 逐单渲染再打包 zip, .NET 侧降级为 ClosedXML 生成。
/// </remarks>
public sealed class ExportInvoiceBillQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">出仓单Id列表</param>
    /// <param name="isShowTitle">是否显示抬头(可空)</param>
    public ExportInvoiceBillQuery(List<long>? ids, bool? isShowTitle)
    {
        Ids = ids ?? [];
        IsShowTitle = isShowTitle;
    }

    /// <summary>
    /// 出仓单Id列表
    /// </summary>
    public List<long> Ids { get; }

    /// <summary>
    /// 是否显示抬头(可空)
    /// </summary>
    public bool? IsShowTitle { get; }
}

/// <summary>
/// 导出发票查询处理器
/// </summary>
public sealed class ExportInvoiceBillQueryHandler : IQueryHandler<ExportInvoiceBillQuery, FileDto>
{
    /// <summary>
    /// 抬头: 公司中文名
    /// </summary>
    private const string Title1 = "珠海市茂信眼镜有限公司";

    /// <summary>
    /// 抬头: 公司英文名
    /// </summary>
    private const string Title2 = "Maxen (Zhuhai) Company Limited";

    /// <summary>
    /// 抬头: 公司地址
    /// </summary>
    private const string Title3 = "珠海市金湾区三灶镇定湾三路 118 号 1 栋 2 楼，TEL: 0755-28369469 , FAX:0755-29785058";

    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private readonly ILeaveWarehouseOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出仓单查询服务</param>
    public ExportInvoiceBillQueryHandler(ILeaveWarehouseOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <summary>
    /// 处理导出发票查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件(zip)</returns>
    public async Task<FileDto> HandleAsync(ExportInvoiceBillQuery query, CancellationToken cancellationToken = default)
    {
        try
        {
            List<LeaveWarehouseOrderDto> orders = await _queryService.GetListByIdsAsync(query.Ids, cancellationToken);
            bool isShowTitle = query.IsShowTitle ?? false;

            using MemoryStream buffer = new();
            using (ZipArchive archive = new(buffer, ZipArchiveMode.Create, leaveOpen: true))
            {
                foreach (LeaveWarehouseOrderDto order in orders)
                {
                    byte[] content = BuildWorkbook(order, isShowTitle);
                    ZipArchiveEntry entry = archive.CreateEntry(order.Number + ".xlsx");
                    using Stream entryStream = entry.Open();
                    entryStream.Write(content, 0, content.Length);
                }
            }

            string fileName = "发票列表" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".zip";
            return new FileDto(fileName, buffer.ToArray(), ExcelContentType.Zip);
        }
        catch (Exception exception) when (exception is not ApiException)
        {
            throw new ApiException($"打包发票 Excel 失败: {exception.Message}");
        }
    }

    /// <summary>
    /// 构建单个出仓单的发票工作簿
    /// </summary>
    /// <param name="order">出仓单</param>
    /// <param name="isShowTitle">是否显示抬头</param>
    /// <returns>工作簿字节</returns>
    private static byte[] BuildWorkbook(LeaveWarehouseOrderDto order, bool isShowTitle)
    {
        using XLWorkbook workbook = new();
        IXLWorksheet sheet = workbook.Worksheets.Add("Invoice");

        int row = 1;
        if (isShowTitle)
        {
            sheet.Cell(row, 1).Value = Title1;
            row++;
            sheet.Cell(row, 1).Value = Title2;
            row++;
            sheet.Cell(row, 1).Value = Title3;
            row++;
        }

        sheet.Cell(row, 1).Value = "发票号:";
        sheet.Cell(row, 2).Value = order.GetStatementNumber();
        sheet.Cell(row, 4).Value = "日期:";
        sheet.Cell(row, 5).Value = order.GetCreatedOnStr();
        row += 2;

        string[] headers = ["产品代码", "产品名称", "数量", "单价", "金额", "币种", "备注"];
        for (int column = 0; column < headers.Length; column++)
        {
            sheet.Cell(row, column + 1).Value = headers[column];
        }
        row++;

        foreach (LeaveWarehouseOrderItemDto item in order.LeaveWarehouseOrderItems)
        {
            sheet.Cell(row, 1).Value = item.SpuCode ?? string.Empty;
            sheet.Cell(row, 2).Value = item.SpuName ?? string.Empty;
            sheet.Cell(row, 3).Value = item.Qty;
            sheet.Cell(row, 4).Value = item.Price;
            sheet.Cell(row, 5).Value = item.GetMoney();
            sheet.Cell(row, 6).Value = item.CurrencyCode ?? string.Empty;
            sheet.Cell(row, 7).Value = item.Remark ?? string.Empty;
            row++;
        }

        sheet.Cell(row, 2).Value = "合计:";
        sheet.Cell(row, 3).Value = order.Qty;
        sheet.Cell(row, 5).Value = order.Money;

        ExcelUtils.AutoSetWidth(sheet);
        ExcelUtils.AutoSetBorder(sheet);
        return ExcelUtils.ToBytes(workbook);
    }
}
