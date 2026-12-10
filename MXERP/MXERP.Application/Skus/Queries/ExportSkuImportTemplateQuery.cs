using System.Globalization;
using MXERP.Application.Attributes.Queries;
using MXERP.Application.Common.Excel;
using MXERP.Application.Skus.Services;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using MXERP.Domain.Attributes;
using Snow.Excel;
using Snow.Messaging;

namespace MXERP.Application.Skus.Queries;

/// <summary>
/// 导出SKU导入模板
/// </summary>
public sealed class ExportSkuImportTemplateQuery : IQuery<FileDto>
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;
}

/// <summary>
/// 导出SKU导入模板查询处理器
/// </summary>
/// <remarks>
/// 对应 Java 侧 writeTemplateExcel(SkuImportFormat.class, productType): 固定列由 <see cref="SkuImportFormat"/>
/// 的 ExcelProperty 声明, 属性列由 ExcelAttributeColumns 按「产品类型 + Sku 范围」展开, 列顺序与导入侧单行表头对齐。
/// </remarks>
public sealed class ExportSkuImportTemplateQueryHandler : IQueryHandler<ExportSkuImportTemplateQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssSSS";

    private readonly IExcelWriter _excelWriter;
    private readonly IAttributeQueryService _attributeQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelWriter">Excel 访问器</param>
    /// <param name="attributeQueryService">属性查询服务</param>
    public ExportSkuImportTemplateQueryHandler(IExcelWriter excelWriter, IAttributeQueryService attributeQueryService)
    {
        _excelWriter = excelWriter;
        _attributeQueryService = attributeQueryService;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportSkuImportTemplateQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        List<AttributeDto> attributes = await _attributeQueryService.GetListByProductTypeAndScopeAsync(
            query.ProductType,
            AttributeScopeEnum.Sku,
            cancellationToken);
        byte[] buffer = _excelWriter.Write<SkuImportFormat>(attributes.ToExcelColumns());
        string stamp = DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture);
        return new FileDto($"Sku导入模版{stamp}.xlsx", buffer, ExcelContentType.Xlsx);
    }
}
