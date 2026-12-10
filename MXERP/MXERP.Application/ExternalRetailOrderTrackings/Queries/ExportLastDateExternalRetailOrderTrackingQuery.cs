using System.Globalization;
using Snow.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.ExternalRetailOrderTrackings.Queries;

/// <summary>
/// 导出最新时间外部散镜订单跟踪
/// </summary>
public sealed class ExportLastDateExternalRetailOrderTrackingQuery : IQuery<FileDto>
{
}

/// <summary>
/// 导出最新时间外部散镜订单跟踪处理器
/// </summary>
public sealed class ExportLastDateExternalRetailOrderTrackingQueryHandler : IQueryHandler<ExportLastDateExternalRetailOrderTrackingQuery, FileDto>
{
    private readonly IExternalRetailOrderTrackingQueryService _queryService;
    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">查询服务</param>
    /// <param name="excelWriter">Excel 读写器</param>
    public ExportLastDateExternalRetailOrderTrackingQueryHandler(IExternalRetailOrderTrackingQueryService queryService, IExcelWriter excelWriter)
    {
        _queryService = queryService;
        _excelWriter = excelWriter;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportLastDateExternalRetailOrderTrackingQuery query, CancellationToken cancellationToken = default)
    {
        List<ExternalRetailOrderTrackingDto> list = await _queryService.GetLastDateListAsync(cancellationToken);

        // 导出列模型与查询 DTO 分开: Excel 列要中文标题, 且不需要审计字段
        List<ExternalRetailOrderTrackingExportFormat> rows = list.Select(x => new ExternalRetailOrderTrackingExportFormat
        {
            ExternalRetailOrderNumber = x.ExternalRetailOrderNumber,
            OutDepartmentName = x.OutDepartmentName,
            InDepartmentName = x.InDepartmentName,
            WorkStepName = x.WorkStepName,
            Reason = x.Reason,
            EmployeeName = x.EmployeeName,
            CreationTime = x.CreationTime,
        }).ToList();

        byte[] buffer = _excelWriter.Write(rows);
        string fileName = $"最新时间外部散镜订单跟踪列表{DateTime.Now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture)}.xlsx";

        return new FileDto(fileName, buffer, ExcelContentType.Xlsx);
    }
}
