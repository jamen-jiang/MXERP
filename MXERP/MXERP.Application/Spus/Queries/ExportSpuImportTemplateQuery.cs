using System.Globalization;
using MXERP.Application.Attributes.Queries;
using MXERP.Application.Common.Excel;
using MXERP.Application.Spus.Services;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using MXERP.Domain.Attributes;
using Snow.Excel;
using Snow.Messaging;

namespace MXERP.Application.Spus.Queries;

/// <summary>
/// 导出产品导入模板
/// </summary>
public sealed class ExportSpuImportTemplateQuery : IQuery<FileDto>
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;
}

/// <summary>
/// 导出产品导入模板查询处理器
/// </summary>
/// <remarks>
/// 对应 Java 侧 writeTemplateExcel(SpuImportFormat.class, productType): 固定列由 <see cref="SpuImportFormat"/>
/// 的 ExcelProperty 声明, 属性列由 ExcelAttributeColumns 按「产品类型 + Spu 范围」展开, 列顺序与导入侧单行表头对齐。
/// </remarks>
public sealed class ExportSpuImportTemplateQueryHandler : IQueryHandler<ExportSpuImportTemplateQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssSSS";

    private readonly IExcelWriter _excelWriter;
    private readonly IAttributeQueryService _attributeQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="excelWriter">Excel 访问器</param>
    /// <param name="attributeQueryService">属性查询服务</param>
    public ExportSpuImportTemplateQueryHandler(IExcelWriter excelWriter, IAttributeQueryService attributeQueryService)
    {
        _excelWriter = excelWriter;
        _attributeQueryService = attributeQueryService;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportSpuImportTemplateQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        List<AttributeDto> attributes = await _attributeQueryService.GetListByProductTypeAndScopeAsync(
            query.ProductType,
            AttributeScopeEnum.Spu,
            cancellationToken);
        byte[] buffer = _excelWriter.Write<SpuImportFormat>(attributes.ToExcelColumns());
        string stamp = DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture);
        return new FileDto($"产品导入模版{stamp}.xlsx", buffer, ExcelContentType.Xlsx);
    }
}
