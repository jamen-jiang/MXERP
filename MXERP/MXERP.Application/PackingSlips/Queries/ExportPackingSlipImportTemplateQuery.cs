using System.Globalization;
using MXERP.Application.PackingSlips.Services;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.PackingSlips.Queries;

/// <summary>
/// 导出装箱单导入模版(对应 Java ExportPackingSlipImportTemplateQuery)
/// </summary>
public sealed class ExportPackingSlipImportTemplateQuery : IQuery<FileDto>
{
}

/// <summary>
/// 导出装箱单导入模版处理器
/// </summary>
public sealed class ExportPackingSlipImportTemplateQueryHandler : IQueryHandler<ExportPackingSlipImportTemplateQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelAccessor">Excel 访问器</param>
    public ExportPackingSlipImportTemplateQueryHandler(IExcelAccessor excelAccessor)
    {
        _excelAccessor = excelAccessor;
    }

    /// <inheritdoc />
    public Task<FileDto> HandleAsync(ExportPackingSlipImportTemplateQuery query, CancellationToken cancellationToken = default)
    {
        byte[] buffer = _excelAccessor.WriteTemplateExcel<PackingSlipImportFormat>();
        string fileName = "装箱单导入模版" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".xlsx";

        return Task.FromResult(new FileDto(fileName, buffer, ExcelContentType.Xlsx));
    }
}
