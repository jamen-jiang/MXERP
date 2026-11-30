using System.Globalization;
using ClosedXML.Excel;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// 导出散镜订单质保卡: 对齐 Java 侧 ExportRetailOrderWarrantyCardQueryHandler
/// <para>Java 走 FastReport(.fpx) 模板, .NET 无报表网关, 降级为 xlsx。</para>
/// </summary>
public sealed class ExportRetailOrderWarrantyCardQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="type">质保卡类型(AFC/ASAHI/VAT/HKVAT/SEA/SMD/KH)</param>
    /// <param name="number">散镜订单号</param>
    public ExportRetailOrderWarrantyCardQuery(string? type, string? number)
    {
        Type = type ?? string.Empty;
        Number = number ?? string.Empty;
    }

    /// <summary>质保卡类型</summary>
    public string Type { get; private set; }

    /// <summary>散镜订单号</summary>
    public string Number { get; private set; }
}

/// <summary>
/// 导出散镜订单质保卡处理器
/// </summary>
public sealed class ExportRetailOrderWarrantyCardQueryHandler : IQueryHandler<ExportRetailOrderWarrantyCardQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const string FontName = "Calibri";

    private static readonly string[] Headers =
    [
        "客户单号", "客户PO号", "跟单条码", "门店", "公司", "销售产品(R)", "销售产品(L)",
        "SPH(R)", "CYL(R)", "SPH(L)", "CYL(L)", "数量", "完成时间", "质保卡类型",
    ];

    private readonly IRetailOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">散镜订单查询服务</param>
    public ExportRetailOrderWarrantyCardQueryHandler(IRetailOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportRetailOrderWarrantyCardQuery query, CancellationToken cancellationToken)
    {
        RetailOrderDto? model = await _queryService.GetByNumberAsync(query.Number, cancellationToken);
        if (model is null)
        {
            throw new ApiException($"散镜订单{query.Number}不存在!");
        }

        if (!WarrantyCardTypes.Contains(query.Type, StringComparer.OrdinalIgnoreCase))
        {
            throw new ApiException($"不支持的质保卡类型: {query.Type}");
        }

        using XLWorkbook workbook = new();
        ExcelUtils.ApplyCalibriFont(workbook);
        IXLWorksheet sheet = workbook.Worksheets.Add("质保卡");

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
        sheet.Cell(2, 10).Value = model.SphL;
        sheet.Cell(2, 11).Value = model.CylL;
        sheet.Cell(2, 12).Value = model.QtyR + model.QtyL;
        sheet.Cell(2, 13).Value = model.FinishedOn?.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) ?? string.Empty;
        sheet.Cell(2, 14).Value = query.Type;

        ExcelUtils.AutoSetBorder(sheet);
        ExcelUtils.AutoSetWidth(sheet);

        string fileName = "质保卡" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".xlsx";
        return new FileDto(fileName, ExcelUtils.ToBytes(workbook), ExcelContentType.Xlsx);
    }

    /// <summary>支持的质保卡类型</summary>
    private static readonly string[] WarrantyCardTypes = ["AFC", "ASAHI", "VAT", "HKVAT", "SEA", "SMD", "KH"];
}
