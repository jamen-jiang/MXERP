using System.Globalization;
using ClosedXML.Excel;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.LeaveWarehouseOrders.Queries;

/// <summary>
/// 导出对账单查询
/// </summary>
/// <remarks>
/// Java 侧走 FastReport 模板(StatementBill.xlsx), .NET 侧降级为 ClosedXML 生成。
/// </remarks>
public sealed class ExportStatementBillQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="month">月份(yyyy-MM)</param>
    /// <param name="companyId">公司Id</param>
    /// <param name="isShowTitle">是否显示抬头(可空)</param>
    public ExportStatementBillQuery(string? month, long companyId, bool? isShowTitle)
    {
        Month = month ?? string.Empty;
        CompanyId = companyId;
        IsShowTitle = isShowTitle;
    }

    /// <summary>
    /// 月份(yyyy-MM)
    /// </summary>
    public string Month { get; }

    /// <summary>
    /// 公司Id
    /// </summary>
    public long CompanyId { get; }

    /// <summary>
    /// 是否显示抬头(可空)
    /// </summary>
    public bool? IsShowTitle { get; }
}

/// <summary>
/// 导出对账单查询处理器
/// </summary>
public sealed class ExportStatementBillQueryHandler : IQueryHandler<ExportStatementBillQuery, FileDto>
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
    public ExportStatementBillQueryHandler(ILeaveWarehouseOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <summary>
    /// 处理导出对账单查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件</returns>
    public async Task<FileDto> HandleAsync(ExportStatementBillQuery query, CancellationToken cancellationToken = default)
    {
        StatementBillDto? bill = await _queryService.BuildStatementBillAsync(query.Month, query.CompanyId, cancellationToken);
        if (bill is null)
        {
            throw new ApiException("对账单不存在!");
        }

        bool isShowTitle = query.IsShowTitle ?? false;
        if (isShowTitle)
        {
            bill.Title1 = Title1;
            bill.Title2 = Title2;
            bill.Title3 = Title3;
        }

        using XLWorkbook workbook = new();
        IXLWorksheet sheet = workbook.Worksheets.Add("对账单");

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

        sheet.Cell(row, 1).Value = "对账单号:";
        sheet.Cell(row, 2).Value = bill.GetStatementNumber();
        sheet.Cell(row, 4).Value = "账期:";
        sheet.Cell(row, 5).Value = bill.GetCurrentDateOfMonth();
        row += 2;

        string[] headers = ["出仓单号", "出库批次号", "关联号", "销售产品", "产品代码", "产品名称", "数量", "单价", "金额", "币种"];
        for (int column = 0; column < headers.Length; column++)
        {
            sheet.Cell(row, column + 1).Value = headers[column];
        }
        row++;

        foreach (StatementItemBillDto item in bill.StatementItems)
        {
            sheet.Cell(row, 1).Value = item.Number;
            sheet.Cell(row, 2).Value = item.LeaveStockBatchNumber ?? string.Empty;
            sheet.Cell(row, 3).Value = item.RelationNumber ?? string.Empty;
            sheet.Cell(row, 4).Value = item.SalesSpuCode ?? string.Empty;
            sheet.Cell(row, 5).Value = item.SpuCode ?? string.Empty;
            sheet.Cell(row, 6).Value = item.SpuName ?? string.Empty;
            sheet.Cell(row, 7).Value = item.Qty;
            sheet.Cell(row, 8).Value = item.Price;
            sheet.Cell(row, 9).Value = item.GetMoney();
            sheet.Cell(row, 10).Value = item.CurrencyCode ?? string.Empty;
            row++;
        }

        sheet.Cell(row, 6).Value = "合计:";
        sheet.Cell(row, 7).Value = bill.Qty;
        sheet.Cell(row, 9).Value = bill.Money;

        ExcelUtils.AutoSetWidth(sheet);
        ExcelUtils.AutoSetBorder(sheet);
        byte[] buffer = ExcelUtils.ToBytes(workbook);
        string fileName = "对账单" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".xlsx";
        return new FileDto(fileName, buffer, ExcelContentType.Xlsx);
    }
}
