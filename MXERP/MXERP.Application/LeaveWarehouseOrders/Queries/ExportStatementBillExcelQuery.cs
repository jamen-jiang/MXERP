using MXERP.Application.Abstractions.Reports;
using Snow.DependencyInjection;
using Snow.Http;
using MXERP.Common.Responses;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.LeaveWarehouseOrders.Queries;

/// <summary>
/// 导出对账单(Excel)查询: 对应 Java 的 ExportStatementBillExcelQuery(extends ExportStatementBillQuery)
/// </summary>
public sealed class ExportStatementBillExcelQuery : ExportStatementBillQuery
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="month">月份(yyyy-MM)</param>
    /// <param name="customerGroupId">客户组Id</param>
    /// <param name="isShowTitle">是否显示抬头(可空)</param>
    public ExportStatementBillExcelQuery(string? month, long customerGroupId, bool? isShowTitle)
        : base(month, customerGroupId, isShowTitle)
    {
    }
}

/// <summary>
/// 导出对账单(Excel)查询处理器: 与 FastReport 版同源取数, 但走 Excel 模板 StatementBill.xlsx, 单文件不打包
/// </summary>
[TransientService]
public sealed class ExportStatementBillExcelQueryHandler : IQueryHandler<ExportStatementBillExcelQuery, FileDto>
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

    /// <summary>
    /// Excel 模板名(不含 .xlsx)
    /// </summary>
    private const string TemplateName = "StatementBill";

    /// <summary>
    /// 模板明细区域变量名
    /// </summary>
    private const string RangeName = "item";

    /// <summary>
    /// 文件名时间戳格式
    /// </summary>
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private readonly ILeaveWarehouseOrderQueryService _queryService;

    private readonly IExcelReportRenderer _excelReportRenderer;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出仓单查询服务</param>
    /// <param name="excelReportRenderer">Excel 报表渲染器</param>
    public ExportStatementBillExcelQueryHandler(ILeaveWarehouseOrderQueryService queryService, IExcelReportRenderer excelReportRenderer)
    {
        _queryService = queryService;
        _excelReportRenderer = excelReportRenderer;
    }

    /// <summary>
    /// 处理导出对账单(Excel)查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件(xlsx)</returns>
    public async Task<FileDto> HandleAsync(ExportStatementBillExcelQuery query, CancellationToken cancellationToken = default)
    {
        StatementBillDto? bill = await _queryService.BuildStatementBillAsync(query.Month, query.CustomerGroupId, cancellationToken);
        if (bill is null)
        {
            throw new UserFriendlyException("对账单不存在!");
        }

        if (query.IsShowTitle ?? false)
        {
            bill.Title1 = Title1;
            bill.Title2 = Title2;
            bill.Title3 = Title3;
        }

        byte[] buffer = _excelReportRenderer.Render(TemplateName, bill, RangeName, bill.StatementItems);
        string fileName = "对账单" + DateTime.Now.ToString(FileTimeFormat) + ".xlsx";
        return new FileDto(fileName, buffer, MimeTypes.GetByFileName(fileName));
    }
}
