using System.Globalization;
using MXERP.Application.SalesSpuOtherAssignItems.Services;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.SalesSpuOtherAssignItems.Queries;

/// <summary>
/// 导出销售产品其他分配项导入模板
/// </summary>
public sealed class ExportSalesSpuOtherAssignItemImportTemplateQuery : IQuery<FileDto>
{
}

/// <summary>
/// 导出销售产品其他分配项导入模板查询处理器
/// </summary>
public sealed class ExportSalesSpuOtherAssignItemImportTemplateQueryHandler : IQueryHandler<ExportSalesSpuOtherAssignItemImportTemplateQuery, FileDto>
{
    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelAccessor">Excel 读写访问器</param>
    public ExportSalesSpuOtherAssignItemImportTemplateQueryHandler(IExcelAccessor excelAccessor)
    {
        _excelAccessor = excelAccessor;
    }

    /// <inheritdoc />
    public Task<FileDto> HandleAsync(ExportSalesSpuOtherAssignItemImportTemplateQuery query, CancellationToken cancellationToken = default)
    {
        byte[] buffer = _excelAccessor.WriteTemplateExcel<SalesSpuOtherAssignItemImportFormat>();
        string stamp = DateTime.Now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);
        string fileName = "销售产品其他分配项导入模版" + stamp + ".xlsx";
        return Task.FromResult(new FileDto(fileName, buffer, ExcelContentType.Xlsx));
    }
}
