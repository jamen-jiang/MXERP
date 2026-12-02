using System.Globalization;
using MXERP.Application.CustomersSpus.Services;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.CustomersSpus.Queries;

/// <summary>
/// 导出客人产品导入模板(对应 Java ExportCustomerSpuImportTemplateQuery)
/// </summary>
public sealed class ExportCustomerSpuImportTemplateQuery : IQuery<FileDto>
{
}

/// <summary>
/// 导出客人产品导入模板处理器: 文件名带时间戳, 与 Java 侧一致
/// </summary>
public sealed class ExportCustomerSpuImportTemplateQueryHandler : IQueryHandler<ExportCustomerSpuImportTemplateQuery, FileDto>
{
    private readonly IExcelAccessor _excelAccessor;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelAccessor">Excel 读写端口</param>
    public ExportCustomerSpuImportTemplateQueryHandler(IExcelAccessor excelAccessor)
    {
        _excelAccessor = excelAccessor;
    }

    /// <inheritdoc />
    public Task<FileDto> HandleAsync(ExportCustomerSpuImportTemplateQuery query, CancellationToken cancellationToken)
    {
        byte[] buffer = _excelAccessor.WriteTemplateExcel<CustomerSpuImportFormat>();
        string stamp = DateTime.Now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);
        string fileName = $"客人产品导入模版{stamp}.xlsx";

        return Task.FromResult(new FileDto(fileName, buffer, ExcelContentType.Xlsx));
    }
}
