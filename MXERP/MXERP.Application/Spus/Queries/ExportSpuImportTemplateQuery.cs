using System.Globalization;
using ClosedXML.Excel;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using MXERP.Domain.Attributes;
using Attribute = MXERP.Domain.Attributes.Attribute;
using MXERP.Domain.Common.Enums;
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
/// 对应 Java 侧 writeTemplateExcel(SpuImportFormat.class, productType):
/// 固定十三列 + 按属性表 Spu 范围动态展开的属性列。
/// C# 的 IExcelAccessor 没有按产品类型展开属性的重载, 这里直接用 ClosedXML 拼。
/// </remarks>
public sealed class ExportSpuImportTemplateQueryHandler : IQueryHandler<ExportSpuImportTemplateQuery, FileDto>
{
    private const string HeaderBackgroundColor = "D9E1F2";
    private const string RequiredHeaderBackgroundColor = "FFC7CE";
    private const string FileTimeFormat = "yyyyMMddHHmmssSSS";

    private readonly IAttributeRepository _attributeRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="attributeRepository">属性仓储</param>
    public ExportSpuImportTemplateQueryHandler(IAttributeRepository attributeRepository)
    {
        _attributeRepository = attributeRepository;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportSpuImportTemplateQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        List<TemplateColumn> columns =
        [
            new TemplateColumn("组别", "group", false),
            new TemplateColumn("供应商代码", "supplierCode", true),
            new TemplateColumn("品牌代码", "brandCode", false),
            new TemplateColumn("产品代码", "code", true),
            new TemplateColumn("产品名称", "name", true),
            new TemplateColumn("产品描述", "description", false),
            new TemplateColumn("采购价格", "purchasePrice", true),
            new TemplateColumn("币种代码", "currencyCode", true),
            new TemplateColumn("单位代码", "unitCode", true),
            new TemplateColumn("税率代码", "taxRateCode", false),
            new TemplateColumn("起订量", "moq", false),
            new TemplateColumn("备注", "remark", false),
        ];

        if (Enum.TryParse(query.ProductType, ignoreCase: true, out ProductTypeEnum productType))
        {
            List<Attribute> attributes = await _attributeRepository.GetListByProductTypeAndScopeAsync(
                productType.ToString(),
                nameof(AttributeScopeEnum.Spu),
                cancellationToken);

            foreach (Attribute attribute in attributes.OrderBy(x => x.Sort ?? 0).ThenBy(x => x.Code, StringComparer.Ordinal))
            {
                columns.Add(new TemplateColumn(attribute.Name, attribute.Code, attribute.IsRequired));
            }
        }

        columns.Add(new TemplateColumn("公司代码", "companyCodes", false));

        byte[] buffer = BuildTemplate(columns);
        string stamp = DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture);
        return new FileDto($"产品导入模版{stamp}.xlsx", buffer, ExcelContentType.Xlsx);
    }

    private static byte[] BuildTemplate(IReadOnlyList<TemplateColumn> columns)
    {
        using XLWorkbook workbook = new();
        IXLWorksheet sheet = workbook.Worksheets.Add("Sheet1");

        for (int index = 0; index < columns.Count; index++)
        {
            TemplateColumn column = columns[index];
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

    private sealed record TemplateColumn(string Title, string Name, bool Required);
}
