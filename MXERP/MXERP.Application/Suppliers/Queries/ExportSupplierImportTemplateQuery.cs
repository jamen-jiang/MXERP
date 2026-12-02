using System.Globalization;
using MXERP.Application.Suppliers.Services;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.Suppliers.Queries;

/// <summary>
/// 导出供应商导入模板
/// </summary>
public sealed class ExportSupplierImportTemplateQuery : IQuery<FileDto>
{
}

/// <summary>
/// 导出供应商导入模板处理器: 文件名带时间戳, 与 Java 侧一致
/// </summary>
public sealed class ExportSupplierImportTemplateQueryHandler : IQueryHandler<ExportSupplierImportTemplateQuery, FileDto>
{
    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelAccessor">Excel 读写端口</param>
    public ExportSupplierImportTemplateQueryHandler(IExcelAccessor excelAccessor)
    {
        _excelAccessor = excelAccessor;
    }

    /// <inheritdoc />
    public Task<FileDto> HandleAsync(ExportSupplierImportTemplateQuery query, CancellationToken cancellationToken)
    {
        byte[] buffer = _excelAccessor.WriteTemplateExcel<SupplierImportFormat>();
        string stamp = DateTime.Now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);
        string fileName = $"供应商导入模版{stamp}.xlsx";

        return Task.FromResult(new FileDto(fileName, buffer, ExcelContentType.Xlsx));
    }
}
