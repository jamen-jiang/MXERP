using MXERP.Application.PackingSlips.Services;
using Snow.DependencyInjection;
using Snow.Excel;
using Snow.Http;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.PackingSlips.Queries;

/// <summary>
/// 导出装箱单导入模版(对应 Java ExportPackingSlipImportTemplateQuery)
/// </summary>
public sealed class ExportPackingSlipImportTemplateQuery : IQuery<FileDto>
{
}

/// <summary>
/// 导出装箱单导入模版处理器
/// </summary>
[TransientService]
public sealed class ExportPackingSlipImportTemplateQueryHandler : IQueryHandler<ExportPackingSlipImportTemplateQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelWriter">Excel 访问器</param>
    public ExportPackingSlipImportTemplateQueryHandler(IExcelWriter excelWriter)
    {
        _excelWriter = excelWriter;
    }

    /// <inheritdoc />
    public Task<FileDto> HandleAsync(ExportPackingSlipImportTemplateQuery query, CancellationToken cancellationToken = default)
    {
        byte[] buffer = _excelWriter.Write<PackingSlipImportFormat>();
        string fileName = "装箱单导入模版" + DateTime.Now.ToString(FileTimeFormat) + ".xlsx";

        return Task.FromResult(new FileDto(fileName, buffer, MimeTypes.GetByFileName(fileName)));
    }
}
