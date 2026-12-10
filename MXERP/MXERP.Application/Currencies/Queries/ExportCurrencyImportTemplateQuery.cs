using System.Globalization;
using MXERP.Application.Currencies.Services;
using Snow.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.Currencies.Queries;

/// <summary>
/// 导出币种导入模板
/// </summary>
public sealed class ExportCurrencyImportTemplateQuery : IQuery<FileDto>
{
}

/// <summary>
/// 导出币种导入模板处理器: 文件名带时间戳, 与 Java 侧一致
/// </summary>
public sealed class ExportCurrencyImportTemplateQueryHandler : IQueryHandler<ExportCurrencyImportTemplateQuery, FileDto>
{
    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelWriter">Excel 读写端口</param>
    public ExportCurrencyImportTemplateQueryHandler(IExcelWriter excelWriter)
    {
        _excelWriter = excelWriter;
    }

    /// <inheritdoc />
    public Task<FileDto> HandleAsync(ExportCurrencyImportTemplateQuery query, CancellationToken cancellationToken)
    {
        byte[] buffer = _excelWriter.Write<CurrencyImportFormat>();
        string stamp = DateTime.Now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);
        string fileName = $"币种导入模版{stamp}.xlsx";

        return Task.FromResult(new FileDto(fileName, buffer, ExcelContentType.Xlsx));
    }
}
