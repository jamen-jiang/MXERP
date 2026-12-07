using System.Globalization;
using MXERP.Application.Common.Reports;
using MXERP.Common.Responses;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.LeaveWarehouseOrders.Queries;

/// <summary>
/// 导出出仓单查询
/// </summary>
/// <remarks>
/// 与 Java 的 ExportLeaveWarehouseOrderBillQueryHandler 一致: 按 FastReport 模板 LeaveWarehouseOrderBill.frx 渲染出仓单。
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
    private const string TemplateName = "LeaveWarehouseOrderBill";

    private const string ContentType = "application/octet-stream";

    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private readonly ILeaveWarehouseOrderQueryService _queryService;

    private readonly IFastReportRenderer _renderer;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出仓单查询服务</param>
    /// <param name="renderer">FastReport 渲染器</param>
    public ExportLeaveWarehouseOrderBillQueryHandler(ILeaveWarehouseOrderQueryService queryService, IFastReportRenderer renderer)
    {
        _queryService = queryService;
        _renderer = renderer;
    }

    /// <summary>
    /// 处理导出出仓单查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件(fpx)</returns>
    public async Task<FileDto> HandleAsync(ExportLeaveWarehouseOrderBillQuery query, CancellationToken cancellationToken = default)
    {
        try
        {
            List<LeaveWarehouseOrderDto> orders = await _queryService.GetListByIdsAsync(query.Ids, cancellationToken);
            if (orders.Count == 0)
            {
                throw new UserFriendlyException("出仓单不存在!");
            }

            foreach (LeaveWarehouseOrderDto order in orders)
            {
                order.LeaveWarehouseOrderItems = [.. order.LeaveWarehouseOrderItems
                    .OrderByDescending(x => x.RelationCustomerOrderNumber ?? string.Empty, StringComparer.Ordinal)];
            }

            MemoryStream stream = _renderer.Render(TemplateName, orders, "出仓单模板不存在!", "出仓单模板加载失败: ");
            if (stream.Length == 0)
            {
                throw new UserFriendlyException("出仓单生成失败!");
            }

            string fileName = "出仓单" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".fpx";
            return new FileDto(fileName, stream.ToArray(), ContentType);
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"出仓单生成失败: {exception.Message}");
        }
    }
}
