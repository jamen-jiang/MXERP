using MXERP.Application.Stores.Services;
using Snow.DependencyInjection;
using Snow.Excel;
using Snow.Http;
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
[TransientService]
public sealed class ExportStoreImportTemplateQueryHandler : IQueryHandler<ExportStoreImportTemplateQuery, FileDto>
{
    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelWriter">Excel 读写端口</param>
    public ExportStoreImportTemplateQueryHandler(IExcelWriter excelWriter)
    {
        _excelWriter = excelWriter;
    }

    /// <inheritdoc />
    public Task<FileDto> HandleAsync(ExportStoreImportTemplateQuery query, CancellationToken cancellationToken)
    {
        byte[] buffer = _excelWriter.Write<StoreImportFormat>();
        string stamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
        string fileName = $"门店导入模版{stamp}.xlsx";

        return Task.FromResult(new FileDto(fileName, buffer, MimeTypes.GetByFileName(fileName)));
    }
}
