using System.Globalization;
using ClosedXML.Excel;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using MXERP.Domain.Attributes;
using MXERP.Domain.Common.Enums;
using Snow.Messaging;
using Attribute = MXERP.Domain.Attributes.Attribute;

namespace MXERP.Application.SalesSpus.Queries;

/// <summary>
/// 导出销售产品导入模板
/// </summary>
public sealed class ExportSalesSpuImportTemplateQuery : IQuery<FileDto>
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;
}

/// <summary>
/// 导出销售产品导入模板查询处理器
/// </summary>
/// <remarks>
/// 对应 Java 侧 writeTemplateExcel(SalesSpuImportFormat.class, productType):
/// 固定列 + 按属性表 SalesSpu 范围动态展开的属性列。
/// C# 的 IExcelAccessor 没有按产品类型展开属性的重载, 这里直接用 ClosedXML 拼。
/// </remarks>
public sealed class ExportSalesSpuImportTemplateQueryHandler : IQueryHandler<ExportSalesSpuImportTemplateQuery, FileDto>
{
    private const string HeaderBackgroundColor = "D9E1F2";
    private const string RequiredHeaderBackgroundColor = "FFC7CE";
    private const string FileTimeFormat = "yyyyMMddHHmmssSSS";

    private readonly IAttributeRepository _attributeRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="attributeRepository">属性仓储</param>
    public ExportSalesSpuImportTemplateQueryHandler(IAttributeRepository attributeRepository)
    {
        _attributeRepository = attributeRepository;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportSalesSpuImportTemplateQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        List<TemplateColumn> columns =
        [
            new TemplateColumn("客户代码", "customerCode", true),
            new TemplateColumn("销售产品代码", "code", true),
            new TemplateColumn("销售产品名称", "name", true),
            new TemplateColumn("销售产品描述", "description", false),
            new TemplateColumn("批量订单包装信息", "bulkOrderPacketInfo", false),
            new TemplateColumn("散镜订单包装信息", "retailOrderPacketInfo", false),
        ];

        if (Enum.TryParse(query.ProductType, ignoreCase: true, out ProductTypeEnum productType))
        {
            List<Attribute> attributes = await _attributeRepository.GetListByProductTypeAndScopeAsync(
                productType.ToString(),
                nameof(AttributeScopeEnum.SalesSpu),
                cancellationToken);

            foreach (Attribute attribute in attributes.OrderBy(x => x.Sort ?? 0).ThenBy(x => x.Code, StringComparer.Ordinal))
            {
                columns.Add(new TemplateColumn(attribute.Name, attribute.Code, attribute.IsRequired));
            }
        }

        columns.Add(new TemplateColumn("序列", "sequence", true));
        columns.Add(new TemplateColumn("产品代码", "spuCode", true));
        columns.Add(new TemplateColumn("仓库代码", "warehouseCode", true));
        columns.Add(new TemplateColumn("是否优先订购", "isPriorityCustomized", true));
        columns.Add(new TemplateColumn("工序(多个则以逗号隔开)", "workStepCodes", false));

        byte[] buffer = BuildTemplate(columns);
        string stamp = DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture);
        return new FileDto($"销售产品导入模版{stamp}.xlsx", buffer, ExcelContentType.Xlsx);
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
