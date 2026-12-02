using System.Globalization;
using MXERP.Application.Companies.Services;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.Companies.Queries;

/// <summary>
/// 导出公司导入模板
/// </summary>
public sealed class ExportCompanyImportTemplateQuery : IQuery<FileDto>
{
}

/// <summary>
/// 导出公司导入模板处理器: 文件名带时间戳, 与 Java 侧一致
/// </summary>
public sealed class ExportCompanyImportTemplateQueryHandler : IQueryHandler<ExportCompanyImportTemplateQuery, FileDto>
{
    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelAccessor">Excel 读写端口</param>
    public ExportCompanyImportTemplateQueryHandler(IExcelAccessor excelAccessor)
    {
        _excelAccessor = excelAccessor;
    }

    /// <inheritdoc />
    public Task<FileDto> HandleAsync(ExportCompanyImportTemplateQuery query, CancellationToken cancellationToken)
    {
        byte[] buffer = _excelAccessor.WriteTemplateExcel<CompanyImportFormat>();
        string stamp = DateTime.Now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);
        string fileName = $"公司导入模版{stamp}.xlsx";

        return Task.FromResult(new FileDto(fileName, buffer, ExcelContentType.Xlsx));
    }
}
