using System.Globalization;
using MXERP.Application.Common.Reports;
using MXERP.Common.Responses;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.ExternalLeaveStockOrders.Queries;

/// <summary>
/// 导出外部出库单(对应 Java ExportExternalLeaveStockOrderBillQuery)
/// </summary>
/// <remarks>Java 侧用 FastReport 渲染 ExternalLeaveStockOrderBill.frx 输出 .fpx, 这里走同一个渲染器。</remarks>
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

    /// <summary>
    /// 外部出库单Id列表
    /// </summary>
    public List<long> Ids { get; private set; }
}

/// <summary>
/// 导出外部出库单处理器
/// </summary>
public sealed class ExportExternalLeaveStockOrderBillQueryHandler : IQueryHandler<ExportExternalLeaveStockOrderBillQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const string TemplateName = "ExternalLeaveStockOrderBill";
    private const string FileNamePrefix = "外部出库单";

    private readonly ICommandBus _commandBus;
    private readonly IExternalLeaveStockOrderQueryService _queryService;
    private readonly IFastReportRenderer _renderer;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="queryService">外部出库单查询服务</param>
    /// <param name="renderer">FastReport 渲染器</param>
    public ExportExternalLeaveStockOrderBillQueryHandler(
        ICommandBus commandBus,
        IExternalLeaveStockOrderQueryService queryService,
        IFastReportRenderer renderer)
    {
        _commandBus = commandBus;
        _queryService = queryService;
        _renderer = renderer;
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
            throw new UserFriendlyException("外部出库单为空!");
        }

        using MemoryStream stream = _renderer.Render(
            TemplateName,
            list,
            FileNamePrefix + "模板不存在!",
            FileNamePrefix + "模板加载失败: ");

        if (stream.Length == 0)
        {
            throw new UserFriendlyException(FileNamePrefix + "生成失败!");
        }

        string fileName = FileNamePrefix + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".fpx";

        return new FileDto(fileName, stream.ToArray(), "application/octet-stream");
    }
}
