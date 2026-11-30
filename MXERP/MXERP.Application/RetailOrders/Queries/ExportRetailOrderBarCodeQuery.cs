using System.Globalization;
using ClosedXML.Excel;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// 导出散镜订单条码贴纸: 对齐 Java 侧 ExportRetailOrderBarCodeQueryHandler
/// <para>Java 走 FastReport(.fpx) 模板 + Mddb65127Gateway 取镜种基础资料, .NET 无报表网关, 降级为 xlsx。</para>
/// </summary>
public sealed class ExportRetailOrderBarCodeQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="type">条码贴纸类型</param>
    /// <param name="number">散镜订单号</param>
    public ExportRetailOrderBarCodeQuery(string? type, string? number)
    {
        Type = type ?? string.Empty;
        Number = number ?? string.Empty;
    }

    /// <summary>条码贴纸类型</summary>
    public string Type { get; private set; }

    /// <summary>散镜订单号</summary>
    public string Number { get; private set; }
}

/// <summary>
/// 导出散镜订单条码贴纸处理器
/// </summary>
public sealed class ExportRetailOrderBarCodeQueryHandler : IQueryHandler<ExportRetailOrderBarCodeQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const string FontName = "Calibri";

    /// <summary>支持的类型(对齐 Java 分支)</summary>
    private static readonly string[] SupportedTypes =
    [
        "JINS", "JINS_174", "TW_JINS", "KTASAHIS", "OD", "TWOD", "RODEN_STOCK",
        "SMD", "SEA", "KT", "AS704", "AS214", "KH",
    ];

    private static readonly string[] Headers =
    [
        "日期码", "条码", "客户单号", "镜种类", "眼别", "SPH", "CYL", "AXIS", "数量", "度数文本", "附加内容",
    ];

    private readonly IRetailOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">散镜订单查询服务</param>
    public ExportRetailOrderBarCodeQueryHandler(IRetailOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportRetailOrderBarCodeQuery query, CancellationToken cancellationToken)
    {
        RetailOrderDto? model = await _queryService.GetByNumberAsync(query.Number, cancellationToken);
        if (model is null)
        {
            throw new ApiException($"散镜订单{query.Number}不存在!");
        }

        if (!SupportedTypes.Contains(query.Type, StringComparer.OrdinalIgnoreCase))
        {
            throw new ApiException($"不支持的条码贴纸类型: {query.Type}");
        }

        if (string.Equals(query.Type, "KTASAHIS", StringComparison.OrdinalIgnoreCase) && model.QtyR + model.QtyL > 2)
        {
            throw new ApiException("R数量+L数量>2，無法進行打印操作!");
        }

        string dateCode = BuildDateCode(model.CreationTime);
        string barCode = string.IsNullOrWhiteSpace(model.DocumentaryBarCode) ? model.Number : model.DocumentaryBarCode;

        using XLWorkbook workbook = new();
        ExcelUtils.ApplyCalibriFont(workbook);
        IXLWorksheet sheet = workbook.Worksheets.Add("条码贴纸");

        for (int i = 0; i < Headers.Length; i++)
        {
            IXLCell cell = sheet.Cell(1, i + 1);
            cell.Value = Headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontFamilyNumbering = XLFontFamilyNumberingValues.NotApplicable;
            cell.Style.Font.FontName = FontName;
        }

        int rowIndex = 2;
        rowIndex = WriteEye(sheet, rowIndex, model, "R", dateCode, barCode, model.SphR, model.CylR, model.AxisR, model.QtyR, model.SalesSpuCodeR);
        rowIndex = WriteEye(sheet, rowIndex, model, "L", dateCode, barCode, model.SphL, model.CylL, model.AxisL, model.QtyL, model.SalesSpuCodeL);

        ExcelUtils.AutoSetBorder(sheet);
        ExcelUtils.AutoSetWidth(sheet);

        string fileName = "条码贴纸" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".xlsx";
        return new FileDto(fileName, ExcelUtils.ToBytes(workbook), ExcelContentType.Xlsx);
    }

    /// <summary>
    /// 写一行眼别明细
    /// </summary>
    private static int WriteEye(IXLWorksheet sheet, int rowIndex, RetailOrderDto model, string eyeType, string dateCode, string barCode, int sph, int cyl, int? axis, double qty, string salesSpuCode)
    {
        sheet.Cell(rowIndex, 1).Value = dateCode;
        sheet.Cell(rowIndex, 2).Value = barCode;
        sheet.Cell(rowIndex, 3).Value = model.CustomerOrderNumber;
        sheet.Cell(rowIndex, 4).Value = salesSpuCode;
        sheet.Cell(rowIndex, 5).Value = eyeType;
        sheet.Cell(rowIndex, 6).Value = sph;
        sheet.Cell(rowIndex, 7).Value = cyl;
        sheet.Cell(rowIndex, 8).Value = axis?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        sheet.Cell(rowIndex, 9).Value = qty;
        sheet.Cell(rowIndex, 10).Value = FormatDegrees(sph, cyl);
        sheet.Cell(rowIndex, 11).Value = FormatSphText(sph) + "/" + FormatCylText(cyl);
        return rowIndex + 1;
    }

    /// <summary>
    /// 生成日期码: 年份码 + 月份码
    /// </summary>
    private static string BuildDateCode(DateTime createdOn)
    {
        return YearCodeFromYear(createdOn.Year) + MonthCodeFromMonth(createdOn.Month);
    }

    /// <summary>
    /// 年份码(按 year % 10 映射)
    /// </summary>
    private static string YearCodeFromYear(int year)
    {
        return (year % 10) switch
        {
            0 => "C",
            1 => "H",
            2 => "I",
            3 => "K",
            4 => "L",
            5 => "P",
            6 => "Q",
            7 => "R",
            8 => "T",
            9 => "U",
            _ => "C",
        };
    }

    /// <summary>
    /// 月份码(非法月份抛 ApiException)
    /// </summary>
    private static string MonthCodeFromMonth(int month)
    {
        return month switch
        {
            1 => "A",
            2 => "B",
            3 => "D",
            4 => "E",
            5 => "F",
            6 => "G",
            7 => "J",
            8 => "M",
            9 => "N",
            10 => "O",
            11 => "S",
            12 => "W",
            _ => throw new ApiException($"非法月份: {month}"),
        };
    }

    /// <summary>
    /// 度数文本: +/-NNN-CNNN
    /// </summary>
    private static string FormatDegrees(int sph, int cyl)
    {
        string sphSign = sph > 0 ? "+" : "-";
        return sphSign + Math.Abs(sph).ToString("000", CultureInfo.InvariantCulture) + "-" + Math.Abs(cyl).ToString("000", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// SPH 文本(补零三位, 带正负号)
    /// </summary>
    private static string FormatSphText(int sph)
    {
        string sign = sph > 0 ? "+" : "-";
        return sign + Math.Abs(sph).ToString("000", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// CYL 文本(补零三位, 带正负号)
    /// </summary>
    private static string FormatCylText(int cyl)
    {
        string sign = cyl > 0 ? "+" : "-";
        return sign + Math.Abs(cyl).ToString("000", CultureInfo.InvariantCulture);
    }
}
