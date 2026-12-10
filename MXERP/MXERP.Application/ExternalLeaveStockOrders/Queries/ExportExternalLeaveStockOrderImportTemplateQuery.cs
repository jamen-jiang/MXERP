using System.Globalization;
using MXERP.Application.ExternalLeaveStockOrders.Services;
using Snow.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.ExternalLeaveStockOrders.Queries;

/// <summary>
/// 导出外部出库单导入模版(对应 Java ExportExternalLeaveStockOrderImportTemplateQuery)
/// </summary>
public sealed class ExportExternalLeaveStockOrderImportTemplateQuery : IQuery<FileDto>
{
}

/// <summary>
/// 导出外部出库单导入模版处理器
/// </summary>
public sealed class ExportExternalLeaveStockOrderImportTemplateQueryHandler : IQueryHandler<ExportExternalLeaveStockOrderImportTemplateQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelWriter">Excel 访问器</param>
    public ExportExternalLeaveStockOrderImportTemplateQueryHandler(IExcelWriter excelWriter)
    {
        _excelWriter = excelWriter;
    }

    /// <inheritdoc />
    public Task<FileDto> HandleAsync(ExportExternalLeaveStockOrderImportTemplateQuery query, CancellationToken cancellationToken = default)
    {
        byte[] buffer = _excelWriter.Write<ExternalLeaveStockOrderImportFormat>();
        string fileName = "外部出库单导入模版" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".xlsx";

        return Task.FromResult(new FileDto(fileName, buffer, ExcelContentType.Xlsx));
    }
}
