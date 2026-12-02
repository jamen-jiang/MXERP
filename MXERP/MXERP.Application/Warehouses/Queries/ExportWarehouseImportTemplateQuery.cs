using System.Globalization;
using MXERP.Application.Warehouses.Services;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.Warehouses.Queries;

/// <summary>
/// 导出仓库导入模板
/// </summary>
public sealed class ExportWarehouseImportTemplateQuery : IQuery<FileDto>
{
}

/// <summary>
/// 导出仓库导入模板处理器: 文件名带时间戳, 与 Java 侧一致
/// </summary>
public sealed class ExportWarehouseImportTemplateQueryHandler : IQueryHandler<ExportWarehouseImportTemplateQuery, FileDto>
{
    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelAccessor">Excel 读写端口</param>
    public ExportWarehouseImportTemplateQueryHandler(IExcelAccessor excelAccessor)
    {
        _excelAccessor = excelAccessor;
    }

    /// <inheritdoc />
    public Task<FileDto> HandleAsync(ExportWarehouseImportTemplateQuery query, CancellationToken cancellationToken)
    {
        byte[] buffer = _excelAccessor.WriteTemplateExcel<WarehouseImportFormat>();
        string stamp = DateTime.Now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);
        string fileName = $"仓库导入模版{stamp}.xlsx";

        return Task.FromResult(new FileDto(fileName, buffer, ExcelContentType.Xlsx));
    }
}
