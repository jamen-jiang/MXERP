using System.Globalization;
using System.Text.RegularExpressions;
using ClosedXML.Excel;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// 导出散镜订单 Yjjdk 格式: 对齐 Java 侧 ExportRetailOrderYjjdkQueryHandler
/// <para>Java 用 ReportGateway.exportMicrosoftExcel 输出 .xls, .NET 用 ClosedXML 输出 .xlsx。</para>
/// </summary>
public sealed partial class ExportRetailOrderYjjdkQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">散镜订单Id列表</param>
    public ExportRetailOrderYjjdkQuery(List<long>? ids)
    {
        Ids = ids ?? [];
    }

    /// <summary>散镜订单Id列表</summary>
    public List<long> Ids { get; private set; }
}

/// <summary>
/// 导出散镜订单 Yjjdk 格式处理器
/// </summary>
public sealed partial class ExportRetailOrderYjjdkQueryHandler : IQueryHandler<ExportRetailOrderYjjdkQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const string FontName = "Calibri";
    private const string As500CompanyCode = "AS500";

    private static readonly string[] Headers =
    [
        "流水號", "傳出區", "流水號HK", "擬出貨", "擬出時段", "客戶單號", "PD",
        "鏡種類R", "附加內容R", "SPHR", "CYLR", "AXISR", "ADDR", "片數R",
        "鏡種類L", "附加內容L", "SPHL", "CYLL", "AXISL", "ADDL", "片數L",
        "焗色", "茶色", "水銀", "染色代號", "染色名稱", "UV", "拋光", "彩邊", "加硬",
        "車邊代號", "開坑代號", "批花代號", "輸入日期", "收貨日期", "出貨日期",
        "已扣帳", "取消單", "中心R", "中心L", "刀邊R", "刀邊L", "面灣R", "面灣L",
        "鏡架模式", "移中心R", "移中心L", "稜鏡度R", "稜鏡度L", "車房",
        "客戶名稱", "客戶代號", "玻璃膠片", "跟單條碼", "特別注明", "已列印", "已處理",
        "FRAME_CODE", "FRAME_QTY", "LAST_UPDATE_DATE", "LAST_UPDATED_BY_NAME",
    ];

    private readonly IRetailOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">散镜订单查询服务</param>
    public ExportRetailOrderYjjdkQueryHandler(IRetailOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportRetailOrderYjjdkQuery query, CancellationToken cancellationToken)
    {
        try
        {
            List<RetailOrderDto> list = await _queryService.GetListByIdsAsync(query.Ids, cancellationToken);

            using XLWorkbook workbook = new();
            ExcelUtils.ApplyCalibriFont(workbook);
            IXLWorksheet sheet = workbook.Worksheets.Add("出貨明細");

            for (int i = 0; i < Headers.Length; i++)
            {
                IXLCell cell = sheet.Cell(1, i + 1);
                cell.Value = Headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontName = FontName;
            }

            int rowIndex = 2;
            foreach (RetailOrderDto model in list)
            {
                WriteRow(sheet, rowIndex, model);
                rowIndex++;
            }

            ExcelUtils.AutoSetBorder(sheet);
            ExcelUtils.AutoSetWidth(sheet);

            string fileName = "出貨明細" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".xlsx";
            return new FileDto(fileName, ExcelUtils.ToBytes(workbook), ExcelContentType.Xlsx);
        }
        catch (Exception exception) when (exception is not ApiException)
        {
            throw new ApiException($"出貨明細生成失败: {exception.Message}");
        }
    }

    /// <summary>
    /// 写一行出貨明細
    /// </summary>
    private static void WriteRow(IXLWorksheet sheet, int rowIndex, RetailOrderDto model)
    {
        bool isAs500 = string.Equals(model.CompanyCode, As500CompanyCode, StringComparison.OrdinalIgnoreCase);
        string customerCode = isAs500 ? model.CompanyCode : model.StoreCode;
        string customerName = isAs500 ? model.CompanyName : model.StoreName;
        string number = model.Number.Length > 12 ? model.Number[^12..] : model.Number;
        string barCode = ResolveDocumentaryBarCode(model.DocumentaryBarCode, number);

        sheet.Cell(rowIndex, 1).Value = number;
        sheet.Cell(rowIndex, 2).Value = string.IsNullOrWhiteSpace(model.OutArea) ? "AS" : model.OutArea;
        sheet.Cell(rowIndex, 3).Value = string.IsNullOrWhiteSpace(model.HkNumber) ? model.StoreCode : model.HkNumber;
        sheet.Cell(rowIndex, 4).Value = model.OutGood.ToString(CultureInfo.InvariantCulture);
        sheet.Cell(rowIndex, 5).Value = string.IsNullOrWhiteSpace(model.OutGoodTime) ? "AM" : model.OutGoodTime;
        sheet.Cell(rowIndex, 6).Value = model.CustomerOrderNumber;
        sheet.Cell(rowIndex, 7).Value = BuildPd(model.PdR, model.PdL);
        sheet.Cell(rowIndex, 8).Value = model.SalesSpuCodeR;
        sheet.Cell(rowIndex, 9).Value = string.Empty;
        sheet.Cell(rowIndex, 10).Value = model.SphR;
        sheet.Cell(rowIndex, 11).Value = model.CylR;
        sheet.Cell(rowIndex, 12).Value = model.AxisR?.ToString(CultureInfo.InvariantCulture) ?? "0";
        sheet.Cell(rowIndex, 13).Value = model.AddR?.ToString(CultureInfo.InvariantCulture) ?? "0";
        sheet.Cell(rowIndex, 14).Value = model.QtyR;
        sheet.Cell(rowIndex, 15).Value = model.SalesSpuCodeL;
        sheet.Cell(rowIndex, 16).Value = string.Empty;
        sheet.Cell(rowIndex, 17).Value = model.SphL;
        sheet.Cell(rowIndex, 18).Value = model.CylL;
        sheet.Cell(rowIndex, 19).Value = model.AxisL?.ToString(CultureInfo.InvariantCulture) ?? "0";
        sheet.Cell(rowIndex, 20).Value = model.AddL?.ToString(CultureInfo.InvariantCulture) ?? "0";
        sheet.Cell(rowIndex, 21).Value = model.QtyL;
        sheet.Cell(rowIndex, 22).Value = model.Coating ?? string.Empty;
        sheet.Cell(rowIndex, 23).Value = model.TintingColor ?? string.Empty;
        sheet.Cell(rowIndex, 24).Value = model.Mirror ?? string.Empty;
        sheet.Cell(rowIndex, 25).Value = model.TintingCode ?? string.Empty;
        sheet.Cell(rowIndex, 26).Value = model.TintingName ?? string.Empty;
        sheet.Cell(rowIndex, 27).Value = model.Uv?.ToString() ?? string.Empty;
        sheet.Cell(rowIndex, 28).Value = model.Polish?.ToString() ?? string.Empty;
        sheet.Cell(rowIndex, 29).Value = model.Auro ?? string.Empty;
        sheet.Cell(rowIndex, 30).Value = model.Hard?.ToString() ?? string.Empty;
        sheet.Cell(rowIndex, 31).Value = model.Edge ?? string.Empty;
        sheet.Cell(rowIndex, 32).Value = model.SuperHole ?? string.Empty;
        sheet.Cell(rowIndex, 33).Value = model.SpecialCode ?? model.Special ?? string.Empty;
        sheet.Cell(rowIndex, 34).Value = model.CreationTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        sheet.Cell(rowIndex, 35).Value = model.CreationTime.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        sheet.Cell(rowIndex, 36).Value = model.FinishedOn?.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) ?? string.Empty;
        sheet.Cell(rowIndex, 37).Value = "true";
        sheet.Cell(rowIndex, 38).Value = "false";
        sheet.Cell(rowIndex, 39).Value = model.CenterThicknessR?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        sheet.Cell(rowIndex, 40).Value = model.CenterThicknessL?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        sheet.Cell(rowIndex, 41).Value = model.KnifeSideR?.ToString() ?? string.Empty;
        sheet.Cell(rowIndex, 42).Value = model.KnifeSideL?.ToString() ?? string.Empty;
        sheet.Cell(rowIndex, 43).Value = model.BaseR ?? string.Empty;
        sheet.Cell(rowIndex, 44).Value = model.BaseL ?? string.Empty;
        sheet.Cell(rowIndex, 45).Value = string.Empty;
        sheet.Cell(rowIndex, 46).Value = model.DecenterR ?? string.Empty;
        sheet.Cell(rowIndex, 47).Value = model.DecenterL ?? string.Empty;
        sheet.Cell(rowIndex, 48).Value = model.PrismR ?? string.Empty;
        sheet.Cell(rowIndex, 49).Value = model.PrismL ?? string.Empty;
        sheet.Cell(rowIndex, 50).Value = "false";
        sheet.Cell(rowIndex, 51).Value = customerName;
        sheet.Cell(rowIndex, 52).Value = customerCode;
        sheet.Cell(rowIndex, 53).Value = string.IsNullOrWhiteSpace(model.Material) ? "P" : model.Material;
        sheet.Cell(rowIndex, 54).Value = barCode;
        sheet.Cell(rowIndex, 55).Value = model.Remark ?? string.Empty;
        sheet.Cell(rowIndex, 56).Value = "true";
        sheet.Cell(rowIndex, 57).Value = "true";
        sheet.Cell(rowIndex, 58).Value = string.Empty;
        sheet.Cell(rowIndex, 59).Value = 0;
        sheet.Cell(rowIndex, 60).Value = model.LastModificationTime?.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) ?? string.Empty;
        sheet.Cell(rowIndex, 61).Value = model.LastModifier ?? string.Empty;
    }

    /// <summary>
    /// PD 列: 左右相同时只写一个, 否则用 / 连接
    /// </summary>
    private static string BuildPd(double? pdR, double? pdL)
    {
        string left = pdR?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        string right = pdL?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        string value = left + "/" + right;
        string[] parts = value.Split('/');
        if (parts.Length == 2 && parts[0] == parts[1])
        {
            return parts[0];
        }

        return value.Trim('/');
    }

    /// <summary>
    /// 跟单条码: 空/长度不足 12/含中文时退回单号
    /// </summary>
    private static string ResolveDocumentaryBarCode(string? documentaryBarCode, string number)
    {
        if (string.IsNullOrWhiteSpace(documentaryBarCode))
        {
            return number;
        }

        if (documentaryBarCode.Length < 12 || ChinesePattern().IsMatch(documentaryBarCode))
        {
            return number;
        }

        return documentaryBarCode;
    }

    /// <summary>
    /// 中文字符正则
    /// </summary>
    [GeneratedRegex("[\u4e00-\u9fa5]")]
    private static partial Regex ChinesePattern();
}
