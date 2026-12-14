using MXERP.Application.SalesSpus.Services;
using Snow.DependencyInjection;
using Snow.Excel;
using Snow.Http;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.SalesSpus.Queries;

/// <summary>
/// 导出销售产品价格导入模板(无参)
/// </summary>
public sealed class ExportSalesSpuPriceImportTemplateQuery : IQuery<FileDto>
{
}

/// <summary>
/// 导出销售产品价格导入模板查询处理器
/// </summary>
[TransientService]
public sealed class ExportSalesSpuPriceImportTemplateQueryHandler : IQueryHandler<ExportSalesSpuPriceImportTemplateQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssSSS";

    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelWriter">Excel 读写访问器</param>
    public ExportSalesSpuPriceImportTemplateQueryHandler(IExcelWriter excelWriter)
    {
        _excelWriter = excelWriter;
    }

    /// <inheritdoc />
    public Task<FileDto> HandleAsync(ExportSalesSpuPriceImportTemplateQuery query, CancellationToken cancellationToken = default)
    {
        byte[] buffer = _excelWriter.Write<SalesSpuPriceImportFormat>();
        string stamp = DateTime.Now.ToString(FileTimeFormat);
        return Task.FromResult(new FileDto($"销售产品价格导入模版{stamp}.xlsx", buffer, MimeTypes.GetByExtension("xlsx")));
    }
}
