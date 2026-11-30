using System.Globalization;
using ClosedXML.Excel;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using MXERP.Domain.SalesSpus;
using Snow.Messaging;

namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// 导出散镜订单 RX 镜袋: 对齐 Java 侧 ExportRetailOrderRXBagQueryHandler
/// <para>Java 走 FastReport(.fpx) 模板, .NET 无报表网关, 降级为 xlsx。</para>
/// </summary>
public sealed class ExportRetailOrderRXBagQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="type">镜袋类型(Common)</param>
    /// <param name="number">散镜订单号</param>
    public ExportRetailOrderRXBagQuery(string? type, string? number)
    {
        Type = type ?? string.Empty;
        Number = number ?? string.Empty;
    }

    /// <summary>镜袋类型</summary>
    public string Type { get; private set; }

    /// <summary>散镜订单号</summary>
    public string Number { get; private set; }
}

/// <summary>
/// 导出散镜订单 RX 镜袋处理器
/// </summary>
public sealed class ExportRetailOrderRXBagQueryHandler : IQueryHandler<ExportRetailOrderRXBagQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const string FontName = "Calibri";

    private static readonly string[] Headers =
    [
        "客户单号", "客户PO号", "跟单条码", "门店", "公司", "销售产品(R)", "销售产品(L)",
        "SPH(R)", "CYL(R)", "ADD(R)", "SPH(L)", "CYL(L)", "ADD(L)", "数量", "镜袋类型",
    ];

    private readonly IRetailOrderQueryService _queryService;
    private readonly ISalesSpuRepository _salesSpuRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">散镜订单查询服务</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    public ExportRetailOrderRXBagQueryHandler(IRetailOrderQueryService queryService, ISalesSpuRepository salesSpuRepository)
    {
        _queryService = queryService;
        _salesSpuRepository = salesSpuRepository;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportRetailOrderRXBagQuery query, CancellationToken cancellationToken)
    {
        RetailOrderDto? model = await _queryService.GetByNumberAsync(query.Number, cancellationToken);
        if (model is null)
        {
            throw new ApiException($"散镜订单{query.Number}不存在!");
        }

        string? salesSpuType = null;
        if (model.SalesSpuIdR is not null)
        {
            SalesSpu? salesSpu = await _salesSpuRepository.FindAsync(model.SalesSpuIdR.Value, true, cancellationToken);
            if (salesSpu?.Attributes is not null && salesSpu.Attributes.TryGetValue("Type", out object? typeValue))
            {
                salesSpuType = typeValue?.ToString();
            }
        }

        if (salesSpuType is null || salesSpuType == "STOCK")
        {
            throw new ApiException("不支持STOCK销售镜种!");
        }

        if (!string.Equals(query.Type, "Common", StringComparison.OrdinalIgnoreCase))
        {
            throw new ApiException($"不支持的镜袋类型: {query.Type}");
        }

        using XLWorkbook workbook = new();
        ExcelUtils.ApplyCalibriFont(workbook);
        IXLWorksheet sheet = workbook.Worksheets.Add("RX镜袋");

        for (int i = 0; i < Headers.Length; i++)
        {
            IXLCell cell = sheet.Cell(1, i + 1);
            cell.Value = Headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontName = FontName;
        }

        sheet.Cell(2, 1).Value = model.CustomerOrderNumber;
        sheet.Cell(2, 2).Value = model.CustomerPONumber ?? string.Empty;
        sheet.Cell(2, 3).Value = model.DocumentaryBarCode ?? string.Empty;
        sheet.Cell(2, 4).Value = model.StoreCode;
        sheet.Cell(2, 5).Value = model.CompanyCode;
        sheet.Cell(2, 6).Value = model.SalesSpuCodeR;
        sheet.Cell(2, 7).Value = model.SalesSpuCodeL;
        sheet.Cell(2, 8).Value = model.SphR;
        sheet.Cell(2, 9).Value = model.CylR;
        sheet.Cell(2, 10).Value = model.AddR?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        sheet.Cell(2, 11).Value = model.SphL;
        sheet.Cell(2, 12).Value = model.CylL;
        sheet.Cell(2, 13).Value = model.AddL?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        sheet.Cell(2, 14).Value = model.QtyR + model.QtyL;
        sheet.Cell(2, 15).Value = query.Type;

        ExcelUtils.AutoSetBorder(sheet);
        ExcelUtils.AutoSetWidth(sheet);

        string fileName = "镜袋" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".xlsx";
        return new FileDto(fileName, ExcelUtils.ToBytes(workbook), ExcelContentType.Xlsx);
    }
}
