using System.Globalization;
using MXERP.Application.Common.Reports;
using MXERP.Common.Responses;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.LeaveWarehouseOrders.Queries;

/// <summary>
/// 导出对账单查询
/// </summary>
/// <remarks>
/// 与 Java 的 ExportStatementBillQueryHandler 一致: 按 FastReport 模板 StatementBill.frx 渲染对账单。
/// </remarks>
public class ExportStatementBillQuery : IQuery<FileDto>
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

    private const string TemplateName = "StatementBill";

    private const string ContentType = "application/octet-stream";

    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private readonly ILeaveWarehouseOrderQueryService _queryService;

    private readonly IFastReportRenderer _renderer;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出仓单查询服务</param>
    /// <param name="renderer">FastReport 渲染器</param>
    public ExportStatementBillQueryHandler(ILeaveWarehouseOrderQueryService queryService, IFastReportRenderer renderer)
    {
        _queryService = queryService;
        _renderer = renderer;
    }

    /// <summary>
    /// 处理导出对账单查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件(fpx)</returns>
    public async Task<FileDto> HandleAsync(ExportStatementBillQuery query, CancellationToken cancellationToken = default)
    {
        StatementBillDto? bill = await _queryService.BuildStatementBillAsync(query.Month, query.CompanyId, cancellationToken);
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

        try
        {
            MemoryStream stream = _renderer.Render(TemplateName, new List<StatementBillDto> { bill }, "对账单模板不存在!", "对账单模板加载失败: ");
            if (stream.Length == 0)
            {
                throw new UserFriendlyException("对账单生成失败!");
            }

            string fileName = "对账单" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".fpx";
            return new FileDto(fileName, stream.ToArray(), ContentType);
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"对账单生成失败: {exception.Message}");
        }
    }
}
