using System.Globalization;
using MXERP.Application.Common.Reports;
using MXERP.Common.Responses;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.LeaveWarehouseOrders.Queries;

/// <summary>
/// 导出发票查询
/// </summary>
/// <remarks>
/// 与 Java 的 ExportInvoiceBillQueryHandler 一致: 按 FastReport 模板 InvoiceBill.frx 一次性渲染多张发票。
/// </remarks>
public class ExportInvoiceBillQuery : IQuery<FileDto>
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

    private const string TemplateName = "InvoiceBill";

    private const string ContentType = "application/octet-stream";

    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private readonly ILeaveWarehouseOrderQueryService _queryService;

    private readonly IFastReportRenderer _renderer;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出仓单查询服务</param>
    /// <param name="renderer">FastReport 渲染器</param>
    public ExportInvoiceBillQueryHandler(ILeaveWarehouseOrderQueryService queryService, IFastReportRenderer renderer)
    {
        _queryService = queryService;
        _renderer = renderer;
    }

    /// <summary>
    /// 处理导出发票查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件(fpx)</returns>
    public async Task<FileDto> HandleAsync(ExportInvoiceBillQuery query, CancellationToken cancellationToken = default)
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

            MemoryStream stream = _renderer.Render(TemplateName, orders, "发票模板不存在!", "发票模板加载失败: ");
            if (stream.Length == 0)
            {
                throw new UserFriendlyException("发票生成失败!");
            }

            string fileName = "发票" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".fpx";
            return new FileDto(fileName, stream.ToArray(), ContentType);
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"发票生成失败: {exception.Message}");
        }
    }
}
