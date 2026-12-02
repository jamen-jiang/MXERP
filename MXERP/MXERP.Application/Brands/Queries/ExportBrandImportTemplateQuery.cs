using System.Globalization;
using MXERP.Application.Brands.Services;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.Brands.Queries;

/// <summary>
/// 导出品牌导入模板
/// </summary>
public sealed class ExportBrandImportTemplateQuery : IQuery<FileDto>
{
}

/// <summary>
/// 导出品牌导入模板处理器: 文件名带时间戳, 与 Java 侧一致
/// </summary>
public sealed class ExportBrandImportTemplateQueryHandler : IQueryHandler<ExportBrandImportTemplateQuery, FileDto>
{
    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelAccessor">Excel 读写端口</param>
    public ExportBrandImportTemplateQueryHandler(IExcelAccessor excelAccessor)
    {
        _excelAccessor = excelAccessor;
    }

    /// <inheritdoc />
    public Task<FileDto> HandleAsync(ExportBrandImportTemplateQuery query, CancellationToken cancellationToken)
    {
        byte[] buffer = _excelAccessor.WriteTemplateExcel<BrandImportFormat>();
        string stamp = DateTime.Now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);
        string fileName = $"品牌导入模版{stamp}.xlsx";

        return Task.FromResult(new FileDto(fileName, buffer, ExcelContentType.Xlsx));
    }
}
