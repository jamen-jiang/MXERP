using System.Globalization;
using MXERP.Application.Common.Reports;
using MXERP.Common.Responses;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.TripleInvoices.Queries;

/// <summary>
/// 导出三联发票单据
/// </summary>
/// <remarks>对应 Java 侧 ExportTripleInvoiceBillQuery: FastReport 渲染 TripleInvoiceBill.frx 输出 .fpx。</remarks>
public sealed class ExportTripleInvoiceBillQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器(供反序列化使用)
    /// </summary>
    public ExportTripleInvoiceBillQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="retailOrderId">零售单Id</param>
    public ExportTripleInvoiceBillQuery(long retailOrderId)
    {
        RetailOrderId = retailOrderId;
    }

    /// <summary>
    /// 零售单Id
    /// </summary>
    public long RetailOrderId { get; set; }
}

/// <summary>
/// 导出三联发票单据处理器
/// </summary>
public sealed class ExportTripleInvoiceBillQueryHandler : IQueryHandler<ExportTripleInvoiceBillQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const string TemplateName = "TripleInvoiceBill";
    private const string FileNamePrefix = "三联发票";

    private readonly ITripleInvoiceQueryService _queryService;
    private readonly IFastReportRenderer _renderer;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">三联发票查询服务</param>
    /// <param name="renderer">FastReport 渲染器</param>
    public ExportTripleInvoiceBillQueryHandler(ITripleInvoiceQueryService queryService, IFastReportRenderer renderer)
    {
        _queryService = queryService;
        _renderer = renderer;
    }

    /// <summary>
    /// 处理
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>导出文件</returns>
    public async Task<FileDto> HandleAsync(ExportTripleInvoiceBillQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        TripleInvoiceDto model = await _queryService.GetByRetailOrderIdAsync(query.RetailOrderId, cancellationToken)
            ?? throw new UserFriendlyException("三联发票不存在!");

        using MemoryStream stream = _renderer.Render(
            TemplateName,
            [model],
            TemplateName + " 模板不存在!",
            TemplateName + " 模板加载失败: ");

        string fileName = FileNamePrefix + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".fpx";

        return new FileDto(fileName, stream.ToArray(), "application/octet-stream");
    }
}
