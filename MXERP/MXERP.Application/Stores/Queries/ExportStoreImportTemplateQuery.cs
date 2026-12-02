using System.Globalization;
using MXERP.Application.Stores.Services;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.Stores.Queries;

/// <summary>
/// 导出门店导入模板
/// </summary>
public sealed class ExportStoreImportTemplateQuery : IQuery<FileDto>
{
}

/// <summary>
/// 导出门店导入模板处理器: 文件名带时间戳, 与 Java 侧一致
/// </summary>
public sealed class ExportStoreImportTemplateQueryHandler : IQueryHandler<ExportStoreImportTemplateQuery, FileDto>
{
    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelAccessor">Excel 读写端口</param>
    public ExportStoreImportTemplateQueryHandler(IExcelAccessor excelAccessor)
    {
        _excelAccessor = excelAccessor;
    }

    /// <inheritdoc />
    public Task<FileDto> HandleAsync(ExportStoreImportTemplateQuery query, CancellationToken cancellationToken)
    {
        byte[] buffer = _excelAccessor.WriteTemplateExcel<StoreImportFormat>();
        string stamp = DateTime.Now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);
        string fileName = $"门店导入模版{stamp}.xlsx";

        return Task.FromResult(new FileDto(fileName, buffer, ExcelContentType.Xlsx));
    }
}
