using MXERP.Application.Attributes.Queries;
using MXERP.Application.SpecAttributes.Queries;
using MXERP.Application.Common.Excel;
using MXERP.Application.SalesSkus.Services;
using Snow.DependencyInjection;
using Snow.Http;
using MXERP.Common.Responses;
using MXERP.Domain.Attributes;
using Snow.Excel;
using Snow.Messaging;

namespace MXERP.Application.SalesSkus.Queries;

/// <summary>
/// 导出销售Sku导入模板
/// </summary>
public sealed class ExportSalesSkuImportTemplateQuery : IQuery<FileDto>
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;
}

/// <summary>
/// 导出销售Sku导入模板查询处理器
/// </summary>
/// <remarks>
/// 对应 Java 侧 writeTemplateExcel(SalesSkuImportFormat.class, productType): 固定列由 <see cref="SalesSkuImportFormat"/>
/// 的 ExcelProperty 声明, 属性列由 ExcelAttributeColumns 按「产品类型」的属性 + 规格属性展开, 列顺序与导入侧单行表头对齐。
/// </remarks>
[TransientService]
public sealed class ExportSalesSkuImportTemplateQueryHandler : IQueryHandler<ExportSalesSkuImportTemplateQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssSSS";

    private readonly IExcelWriter _excelWriter;
    private readonly IAttributeQueryService _attributeQueryService;
    private readonly ISpecAttributeQueryService _specAttributeQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelWriter">Excel 访问器</param>
    /// <param name="attributeQueryService">属性查询服务</param>
    /// <param name="specAttributeQueryService">规格属性查询服务</param>
    public ExportSalesSkuImportTemplateQueryHandler(
        IExcelWriter excelWriter,
        IAttributeQueryService attributeQueryService,
        ISpecAttributeQueryService specAttributeQueryService)
    {
        _excelWriter = excelWriter;
        _attributeQueryService = attributeQueryService;
        _specAttributeQueryService = specAttributeQueryService;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportSalesSkuImportTemplateQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        List<AttributeDto> attributes = await _attributeQueryService.GetListByProductTypeAndEntityTypeAsync(
            query.ProductType,
            EntityTypeEnum.SalesSku,
            cancellationToken);
        List<SpecAttributeDto> specAttributes = await _specAttributeQueryService.GetListByProductTypeAsync(
            query.ProductType,
            cancellationToken);
        byte[] buffer = _excelWriter.Write<SalesSkuImportFormat>(specAttributes.ToExcelColumns(attributes));
        string stamp = DateTime.Now.ToString(FileTimeFormat);
        return new FileDto($"销售Sku导入模版{stamp}.xlsx", buffer, MimeTypes.GetByExtension("xlsx"));
    }
}
