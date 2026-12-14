using MXERP.Application.SpuBrands.Services;
using Snow.DependencyInjection;
using Snow.Excel;
using Snow.Http;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.SpuBrands.Queries;

/// <summary>
/// 导出产品品牌导入模板
/// </summary>
public sealed class ExportSpuBrandImportTemplateQuery : IQuery<FileDto>
{
}

/// <summary>
/// 导出产品品牌导入模板处理器
/// </summary>
[TransientService]
public sealed class ExportSpuBrandImportTemplateQueryHandler : IQueryHandler<ExportSpuBrandImportTemplateQuery, FileDto>
{
    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelWriter">Excel 读写访问器</param>
    public ExportSpuBrandImportTemplateQueryHandler(IExcelWriter excelWriter)
    {
        _excelWriter = excelWriter;
    }

    /// <inheritdoc />
    public Task<FileDto> HandleAsync(ExportSpuBrandImportTemplateQuery query, CancellationToken cancellationToken)
    {
        byte[] buffer = _excelWriter.Write<SpuBrandImportFormat>();
        string stamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
        string fileName = $"产品品牌导入模版{stamp}.xlsx";
        return Task.FromResult(new FileDto(fileName, buffer, MimeTypes.GetByFileName(fileName)));
    }
}
