using System.Globalization;
using MXERP.Application.Common.Excel;
using MXERP.Application.TaxRates.Services;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.TaxRates.Queries;

/// <summary>
/// 导出税率导入模板
/// </summary>
public sealed class ExportTaxRateImportTemplateQuery : IQuery<FileDto>
{
}

/// <summary>
/// 导出税率导入模板处理器: 文件名带时间戳, 与其他导入模板一致
/// </summary>
public sealed class ExportTaxRateImportTemplateQueryHandler : IQueryHandler<ExportTaxRateImportTemplateQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelAccessor">Excel 读写端口</param>
    public ExportTaxRateImportTemplateQueryHandler(IExcelAccessor excelAccessor)
    {
        _excelAccessor = excelAccessor;
    }

    /// <inheritdoc />
    public Task<FileDto> HandleAsync(ExportTaxRateImportTemplateQuery query, CancellationToken cancellationToken)
    {
        byte[] buffer = _excelAccessor.WriteTemplateExcel<TaxRateImportFormat>();
        string stamp = DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture);

        return Task.FromResult(new FileDto($"税率导入模版{stamp}.xlsx", buffer, ExcelContentType.Xlsx));
    }
}
