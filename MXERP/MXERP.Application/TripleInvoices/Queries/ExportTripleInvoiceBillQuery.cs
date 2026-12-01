using System.Globalization;
using ClosedXML.Excel;
using MXERP.Application.Common.Excel;
using MXERP.Application.TripleInvoices.Queries;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.TripleInvoices.Queries;

/// <summary>
/// 导出三联发票单据
/// </summary>
/// <remarks>
/// 对应 Java 侧 ExportTripleInvoiceBillQuery。Java 用 FastReport 的 frx 模板出 PDF,
/// .NET 侧没有报表网关, 统一降级为 ClosedXML 出 xlsx(与其他单据导出保持一致)。
/// </remarks>
public sealed class ExportTripleInvoiceBillQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器(供反序列化使用)
    /// </summary>
    public ExportTripleInvoiceBillQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="retailOrderId">零售单Id</param>
    public ExportTripleInvoiceBillQuery(long retailOrderId)
    {
        RetailOrderId = retailOrderId;
    }

    /// <summary>
    /// 零售单Id
    /// </summary>
    public long RetailOrderId { get; set; }
}

/// <summary>
/// 导出三联发票单据处理器
/// </summary>
public sealed class ExportTripleInvoiceBillQueryHandler : IQueryHandler<ExportTripleInvoiceBillQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private readonly ITripleInvoiceQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">三联发票查询服务</param>
    public ExportTripleInvoiceBillQueryHandler(ITripleInvoiceQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <summary>
    /// 处理
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>导出文件</returns>
    public async Task<FileDto> HandleAsync(ExportTripleInvoiceBillQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        try
        {
            TripleInvoiceDto model = await _queryService.GetByRetailOrderIdAsync(query.RetailOrderId, cancellationToken)
                ?? throw new ApiException("三联发票不存在!");

            using XLWorkbook workbook = new();
            ExcelUtils.ApplyCalibriFont(workbook);

            IXLWorksheet sheet = workbook.Worksheets.Add("三联发票");

            (string Label, string? Value)[] rows =
            [
                ("发票号", model.Number),
                ("客户发票抬头编号", model.CustomerInvoiceTitleNumber),
                ("零售单号", model.RetailOrderNumber),
                ("客户订单号", model.RetailOrderCustomerOrderNumber),
                ("客户PO号", model.RetailOrderCustomerPONumber),
                ("门店编码", model.StoreCode),
                ("门店名称", model.StoreName),
                ("门店编号", model.StoreNumber),
                ("门店发票抬头", model.StoreInvoiceTitle),
                ("门店地址", model.StoreAddress),
                ("门店电话", model.StoreTelephone),
                ("公司编码", model.CompanyCode),
                ("公司名称", model.CompanyName),
                ("备注", model.Remark),
            ];

            int rowNumber = 1;
            foreach ((string label, string? value) in rows)
            {
                sheet.Cell(rowNumber, 1).Value = label;
                sheet.Cell(rowNumber, 1).Style.Font.Bold = true;
                sheet.Cell(rowNumber, 2).Value = value ?? string.Empty;
                rowNumber++;
            }

            rowNumber++;
            string[] headers =
            [
                "眼别", "销售产品代码", "销售产品名称", "客户产品代码", "客户产品袋号", "品牌名称",
                "产品代码", "产品名称", "供应商代码", "仓库代码", "球镜类型", "球镜", "柱镜", "下加光",
                "直径", "轴位", "瞳距", "瞳高", "基弧", "中心厚度", "刀边", "偏心", "棱镜", "数量",
            ];

            for (int column = 0; column < headers.Length; column++)
            {
                IXLCell cell = sheet.Cell(rowNumber, column + 1);
                cell.Value = headers[column];
                cell.Style.Font.Bold = true;
            }

            rowNumber++;

            (string Eye, TripleInvoiceDto Model, string Side)[] details =
            [
                ("右眼", model, "R"),
                ("左眼", model, "L"),
            ];

            foreach ((string eye, TripleInvoiceDto item, string side) in details)
            {
                bool isRight = side == "R";
                object?[] values =
                [
                    eye,
                    isRight ? item.SalesSpuCodeR : item.SalesSpuCodeL,
                    isRight ? item.SalesSpuNameR : item.SalesSpuNameL,
                    isRight ? item.CustomerSpuCodeR : item.CustomerSpuCodeL,
                    isRight ? item.CustomerSpuBagNumberR : item.CustomerSpuBagNumberL,
                    isRight ? item.BrandNameR : item.BrandNameL,
                    isRight ? item.SpuCodeR : item.SpuCodeL,
                    isRight ? item.SpuNameR : item.SpuNameL,
                    isRight ? item.SupplierCodeR : item.SupplierCodeL,
                    isRight ? item.WarehouseCodeR : item.WarehouseCodeL,
                    isRight ? item.DegreesTypeR : item.DegreesTypeL,
                    isRight ? item.SphRDecimal : item.SphLDecimal,
                    isRight ? item.CylRDecimal : item.CylLDecimal,
                    isRight ? item.AddRDecimal : item.AddLDecimal,
                    isRight ? item.DiameterR : item.DiameterL,
                    isRight ? item.Axisr : item.Axisl,
                    isRight ? item.Pdr : item.Pdl,
                    isRight ? item.Phr : item.Phl,
                    isRight ? item.BaseR : item.BaseL,
                    isRight ? item.CenterThicknessR : item.CenterThicknessL,
                    isRight ? item.KnifeSideR : item.KnifeSideL,
                    isRight ? item.DecenterR : item.DecenterL,
                    isRight ? item.PrismR : item.PrismL,
                    isRight ? item.QtyR : item.QtyL,
                ];

                for (int column = 0; column < values.Length; column++)
                {
                    sheet.Cell(rowNumber, column + 1).Value = values[column] switch
                    {
                        null => Blank.Value,
                        decimal value => value,
                        double value => value,
                        int value => value,
                        bool value => value,
                        _ => Convert.ToString(values[column], CultureInfo.InvariantCulture),
                    };
                }

                rowNumber++;
            }

            ExcelUtils.AutoSetBorder(sheet);
            ExcelUtils.AutoSetWidth(sheet);

            string fileName = "三联发票" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".xlsx";
            return new FileDto(fileName, ExcelUtils.ToBytes(workbook), ExcelContentType.Xlsx);
        }
        catch (Exception exception) when (exception is not ApiException)
        {
            throw new ApiException("三联发票单据生成失败: " + exception.Message);
        }
    }
}
