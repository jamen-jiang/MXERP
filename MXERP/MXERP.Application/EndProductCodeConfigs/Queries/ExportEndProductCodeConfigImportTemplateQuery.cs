using MXERP.Application.EndProductCodeConfigs.Services;
using Snow.DependencyInjection;
using Snow.Excel;
using Snow.Http;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.EndProductCodeConfigs.Queries;

/// <summary>
/// 导出成品代码配置导入模板(对应 Java 的 ExportEndProductCodeConfigImportTemplateQuery)
/// </summary>
public sealed class ExportEndProductCodeConfigImportTemplateQuery : IQuery<FileDto>
{
}

/// <summary>
/// 导出成品代码配置导入模板处理器: 文件名带时间戳, 与 Java 侧一致
/// </summary>
[TransientService]
public sealed class ExportEndProductCodeConfigImportTemplateQueryHandler : IQueryHandler<ExportEndProductCodeConfigImportTemplateQuery, FileDto>
{
    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelWriter">Excel 读写端口</param>
    public ExportEndProductCodeConfigImportTemplateQueryHandler(IExcelWriter excelWriter)
    {
        _excelWriter = excelWriter;
    }

    /// <inheritdoc />
    public Task<FileDto> HandleAsync(ExportEndProductCodeConfigImportTemplateQuery query, CancellationToken cancellationToken)
    {
        byte[] buffer = _excelWriter.Write<EndProductCodeConfigImportFormat>();
        string stamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
        string fileName = $"成品代码配置导入模版{stamp}.xlsx";

        return Task.FromResult(new FileDto(fileName, buffer, MimeTypes.GetByFileName(fileName)));
    }
}
