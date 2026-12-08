using System.Globalization;
using MXERP.Application.Common.Excel;
using MXERP.Common.Compression;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.LeaveWarehouseOrders.Queries;

/// <summary>
/// 导出InvoiceBill(Excel打包zip)查询: 对应 Java 的 ExportInvoiceBillExcelQuery(extends ExportInvoiceBillQuery)
/// </summary>
public sealed class ExportInvoiceBillExcelQuery : ExportInvoiceBillQuery
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">出仓单Id列表</param>
    /// <param name="isShowTitle">是否显示抬头(可空)</param>
    public ExportInvoiceBillExcelQuery(List<long>? ids, bool? isShowTitle)
        : base(ids, isShowTitle)
    {
    }
}

/// <summary>
/// 导出InvoiceBill(Excel打包zip)查询处理器: 与 FastReport 版同源取数, 但走 Excel 模板 InvoiceBill.xlsx(ClosedXML.Report) 逐单渲染再打包 zip
/// </summary>
public sealed class ExportInvoiceBillExcelQueryHandler : IQueryHandler<ExportInvoiceBillExcelQuery, FileDto>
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
    private const string TemplateName = "InvoiceBill";

    /// <summary>
    /// 模板明细区域变量名
    /// </summary>
    private const string RangeName = "item";

    /// <summary>
    /// 文件名时间戳格式
    /// </summary>
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private readonly ILeaveWarehouseOrderQueryService _queryService;

    private readonly ExcelReportRenderer _excelReportRenderer;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出仓单查询服务</param>
    /// <param name="excelReportRenderer">Excel 报表渲染器</param>
    public ExportInvoiceBillExcelQueryHandler(ILeaveWarehouseOrderQueryService queryService, ExcelReportRenderer excelReportRenderer)
    {
        _queryService = queryService;
        _excelReportRenderer = excelReportRenderer;
    }

    /// <summary>
    /// 处理导出InvoiceBill(Excel打包zip)查询: 逐单渲染 xlsx 再打包 zip
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件(zip)</returns>
    public async Task<FileDto> HandleAsync(ExportInvoiceBillExcelQuery query, CancellationToken cancellationToken = default)
    {
        try
        {
            List<LeaveWarehouseOrderDto> orders = await _queryService.GetListByIdsAsync(query.Ids, cancellationToken);
            if (orders.Count == 0)
            {
                throw new UserFriendlyException("发票不存在!");
            }

            if (query.IsShowTitle ?? false)
            {
                foreach (LeaveWarehouseOrderDto order in orders)
                {
                    order.Title1 = Title1;
                    order.Title2 = Title2;
                    order.Title3 = Title3;
                }
            }

            using ZipPackage zipPackage = new();
            foreach (LeaveWarehouseOrderDto order in orders)
            {
                byte[] content = _excelReportRenderer.Render(TemplateName, order, RangeName, order.LeaveWarehouseOrderItems);
                zipPackage.AddEntry(order.Number + ".xlsx", content);
            }

            string fileName = "发票列表" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".zip";
            return new FileDto(fileName, zipPackage.ToArray(), ExcelContentType.Zip);
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"打包发票 Excel 失败: {exception.Message}");
        }
    }
}
