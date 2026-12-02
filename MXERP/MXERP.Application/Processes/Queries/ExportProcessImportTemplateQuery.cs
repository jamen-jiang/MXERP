using System.Globalization;
using MXERP.Application.Processes.Services;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.Processes.Queries;

/// <summary>
/// 导出工序导入模板(对应 Java ExportProcessImportTemplateQuery)
/// </summary>
public sealed class ExportProcessImportTemplateQuery : IQuery<FileDto>
{
}

/// <summary>
/// 导出工序导入模板处理器: 文件名带时间戳, 与 Java 侧一致
/// </summary>
public sealed class ExportProcessImportTemplateQueryHandler : IQueryHandler<ExportProcessImportTemplateQuery, FileDto>
{
    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelAccessor">Excel 读写端口</param>
    public ExportProcessImportTemplateQueryHandler(IExcelAccessor excelAccessor)
    {
        _excelAccessor = excelAccessor;
    }

    /// <inheritdoc />
    public Task<FileDto> HandleAsync(ExportProcessImportTemplateQuery query, CancellationToken cancellationToken)
    {
        byte[] buffer = _excelAccessor.WriteTemplateExcel<ProcessImportFormat>();
        string stamp = DateTime.Now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);
        string fileName = $"工序导入模版{stamp}.xlsx";

        return Task.FromResult(new FileDto(fileName, buffer, ExcelContentType.Xlsx));
    }
}
