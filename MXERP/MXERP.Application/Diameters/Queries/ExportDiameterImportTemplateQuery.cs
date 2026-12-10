using System.Globalization;
using MXERP.Application.Diameters.Services;
using Snow.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.Diameters.Queries;

/// <summary>
/// 导出直径导入模版(对应 Java 的 ExportDiameterImportTemplateQuery)
/// </summary>
public sealed class ExportDiameterImportTemplateQuery : IQuery<FileDto>
{
}

/// <summary>
/// 导出直径导入模版处理器
/// </summary>
public sealed class ExportDiameterImportTemplateQueryHandler : IQueryHandler<ExportDiameterImportTemplateQuery, FileDto>
{
    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelWriter">Excel 访问器</param>
    public ExportDiameterImportTemplateQueryHandler(IExcelWriter excelWriter)
    {
        _excelWriter = excelWriter;
    }

    /// <inheritdoc />
    public Task<FileDto> HandleAsync(ExportDiameterImportTemplateQuery query, CancellationToken cancellationToken)
    {
        byte[] buffer = _excelWriter.Write<DiameterImportFormat>();

        // 与 Java 一致: 直径导入模版 + yyyyMMddHHmmssSSS
        string fileName = $"直径导入模版{DateTime.Now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture)}.xlsx";

        return Task.FromResult(new FileDto(fileName, buffer, ExcelContentType.Xlsx));
    }
}
