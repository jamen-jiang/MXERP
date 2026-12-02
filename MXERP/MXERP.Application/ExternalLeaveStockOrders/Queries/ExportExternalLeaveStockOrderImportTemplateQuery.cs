using System.Globalization;
using MXERP.Application.ExternalLeaveStockOrders.Services;
using MXERP.Application.Common.Excel;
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

    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelAccessor">Excel 访问器</param>
    public ExportExternalLeaveStockOrderImportTemplateQueryHandler(IExcelAccessor excelAccessor)
    {
        _excelAccessor = excelAccessor;
    }

    /// <inheritdoc />
    public Task<FileDto> HandleAsync(ExportExternalLeaveStockOrderImportTemplateQuery query, CancellationToken cancellationToken = default)
    {
        byte[] buffer = _excelAccessor.WriteTemplateExcel<ExternalLeaveStockOrderImportFormat>();
        string fileName = "外部出库单导入模版" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".xlsx";

        return Task.FromResult(new FileDto(fileName, buffer, ExcelContentType.Xlsx));
    }
}
