using System.Globalization;
using MXERP.Application.Employees.Services;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.Employees.Queries;

/// <summary>
/// 导出员工导入模板
/// </summary>
public sealed class ExportEmployeeImportTemplateQuery : IQuery<FileDto>
{
}

/// <summary>
/// 导出员工导入模板处理器: 文件名带时间戳, 与 Java 侧一致
/// </summary>
public sealed class ExportEmployeeImportTemplateQueryHandler : IQueryHandler<ExportEmployeeImportTemplateQuery, FileDto>
{
    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelAccessor">Excel 读写端口</param>
    public ExportEmployeeImportTemplateQueryHandler(IExcelAccessor excelAccessor)
    {
        _excelAccessor = excelAccessor;
    }

    /// <inheritdoc />
    public Task<FileDto> HandleAsync(ExportEmployeeImportTemplateQuery query, CancellationToken cancellationToken)
    {
        byte[] buffer = _excelAccessor.WriteTemplateExcel<EmployeeImportFormat>();
        string stamp = DateTime.Now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);
        string fileName = $"员工导入模版{stamp}.xlsx";

        return Task.FromResult(new FileDto(fileName, buffer, ExcelContentType.Xlsx));
    }
}
