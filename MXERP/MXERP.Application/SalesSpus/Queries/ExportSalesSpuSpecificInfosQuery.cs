using System.Globalization;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.SalesSpus.Queries;

/// <summary>
/// 导出销售产品具体信息(按分配项展开)
/// </summary>
public sealed class ExportSalesSpuSpecificInfosQuery : IQuery<FileDto>
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public ExportSalesSpuSpecificInfosQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">销售产品Id列表</param>
    public ExportSalesSpuSpecificInfosQuery(List<long> ids)
    {
        Ids = ids;
    }

    /// <summary>
    /// 销售产品Id列表
    /// </summary>
    public List<long> Ids { get; set; } = [];
}

/// <summary>
/// 导出销售产品具体信息查询处理器
/// </summary>
public sealed class ExportSalesSpuSpecificInfosQueryHandler : IQueryHandler<ExportSalesSpuSpecificInfosQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssSSS";

    private readonly ISalesSpuQueryService _queryService;
    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">销售产品查询服务</param>
    /// <param name="excelAccessor">Excel 读写访问器</param>
    public ExportSalesSpuSpecificInfosQueryHandler(ISalesSpuQueryService queryService, IExcelAccessor excelAccessor)
    {
        _queryService = queryService;
        _excelAccessor = excelAccessor;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportSalesSpuSpecificInfosQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        List<SalesSpuSpecificInfoDto> items = await _queryService.GetSpecificInfosAsync(query.Ids ?? [], cancellationToken);
        byte[] buffer = _excelAccessor.WriteExcel(items);
        string stamp = DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture);
        return new FileDto($"销售产品具体信息{stamp}.xlsx", buffer, ExcelContentType.Xlsx);
    }
}
