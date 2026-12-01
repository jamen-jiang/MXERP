using System.Globalization;
using ClosedXML.Excel;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using MXERP.Domain.Attributes;
using Attribute = MXERP.Domain.Attributes.Attribute;
using MXERP.Domain.Common.Enums;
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
/// 对应 Java 侧 writeTemplateExcel(SkuImportFormat.class, productType):
/// 固定七列(产品代码 / OPC / 采购价格 / 币种代码 / 单位代码 / 税率代码 / 起订量)
/// + 按属性表 Sku 范围动态展开的属性列。C# 的 IExcelAccessor 没有按产品类型展开属性的重载,
/// 这里直接用 ClosedXML 拼两行表头(第 1 行中文名, 第 2 行属性代码), 与导入侧 HeaderRowCount = 2 对齐。
/// </remarks>
public sealed class ExportSkuImportTemplateQueryHandler : IQueryHandler<ExportSkuImportTemplateQuery, FileDto>
{
    private const string HeaderBackgroundColor = "D9E1F2";
    private const string RequiredHeaderBackgroundColor = "FFC7CE";
    private const string FileTimeFormat = "yyyyMMddHHmmssSSS";

    private readonly IAttributeRepository _attributeRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="attributeRepository">属性仓储</param>
    public ExportSkuImportTemplateQueryHandler(IAttributeRepository attributeRepository)
    {
        _attributeRepository = attributeRepository;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportSkuImportTemplateQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        List<AttributeColumn> columns =
        [
            new AttributeColumn("产品代码", "spuCode", true),
            new AttributeColumn("OPC", "opc", false),
            new AttributeColumn("采购价格", "purchasePrice", false),
            new AttributeColumn("币种代码", "currencyCode", false),
            new AttributeColumn("单位代码", "unitCode", false),
            new AttributeColumn("税率代码", "taxRateCode", false),
            new AttributeColumn("起订量", "moq", false),
        ];

        if (Enum.TryParse(query.ProductType, ignoreCase: true, out ProductTypeEnum productType))
        {
            List<Attribute> attributes = await _attributeRepository.GetListByProductTypeAndScopeAsync(
                productType.ToString(),
                nameof(AttributeScopeEnum.Sku),
                cancellationToken);

            foreach (Attribute attribute in attributes.OrderBy(x => x.Sort ?? 0).ThenBy(x => x.Code, StringComparer.Ordinal))
            {
                columns.Add(new AttributeColumn(attribute.Name, attribute.Code, attribute.IsRequired));
            }
        }

        byte[] buffer = BuildTemplate(columns);
        string stamp = DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture);
        return new FileDto($"Sku导入模版{stamp}.xlsx", buffer, ExcelContentType.Xlsx);
    }

    private static byte[] BuildTemplate(IReadOnlyList<AttributeColumn> columns)
    {
        using XLWorkbook workbook = new();
        IXLWorksheet sheet = workbook.Worksheets.Add("Sheet1");

        for (int index = 0; index < columns.Count; index++)
        {
            AttributeColumn column = columns[index];
            int columnNumber = index + 1;

            IXLCell titleCell = sheet.Cell(1, columnNumber);
            titleCell.Value = column.Title;
            titleCell.Style.Font.Bold = true;
            titleCell.Style.Fill.BackgroundColor = XLColor.FromHtml(column.Required ? RequiredHeaderBackgroundColor : HeaderBackgroundColor);

            IXLCell nameCell = sheet.Cell(2, columnNumber);
            nameCell.Value = column.Name;
            nameCell.Style.Font.Bold = true;
            nameCell.Style.Fill.BackgroundColor = XLColor.FromHtml(HeaderBackgroundColor);

            sheet.Column(columnNumber).Width = Math.Min(60, ExcelUtils.DisplayWidth(column.Title) + 4);
        }

        return ExcelUtils.ToBytes(workbook);
    }

    private sealed record AttributeColumn(string Title, string Name, bool Required);
}
