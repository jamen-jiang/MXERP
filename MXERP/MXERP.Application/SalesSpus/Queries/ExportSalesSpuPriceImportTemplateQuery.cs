using System.Globalization;
using MXERP.Application.SalesSpus.Services;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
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
public sealed class ExportSalesSpuPriceImportTemplateQueryHandler : IQueryHandler<ExportSalesSpuPriceImportTemplateQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssSSS";

    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelAccessor">Excel 读写访问器</param>
    public ExportSalesSpuPriceImportTemplateQueryHandler(IExcelAccessor excelAccessor)
    {
        _excelAccessor = excelAccessor;
    }

    /// <inheritdoc />
    public Task<FileDto> HandleAsync(ExportSalesSpuPriceImportTemplateQuery query, CancellationToken cancellationToken = default)
    {
        byte[] buffer = _excelAccessor.WriteTemplateExcel<SalesSpuPriceImportFormat>();
        string stamp = DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture);
        return Task.FromResult(new FileDto($"销售产品价格导入模版{stamp}.xlsx", buffer, ExcelContentType.Xlsx));
    }
}
