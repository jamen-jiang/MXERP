using System.Globalization;
using ClosedXML.Excel;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;

namespace MXERP.Application.PackingSlips.Queries;

/// <summary>
/// AS501 镜袋贴纸 xlsx 生成器
/// </summary>
/// <remarks>
/// Java 侧 ExportPackingSlipBillQueryHandler 与 PackingSlipService.add 都走
/// FastReport(ReportGateway.exportFastReport + "As501Bill" .fpx 模板);
/// .NET 侧没有报表网关, 两处共用本类按同一份数据生成 xlsx, 文件名前缀与 Java 保持一致。
/// </remarks>
internal static class As501BillExcelWriter
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const string FontName = "Calibri";

    private static readonly string[] Headers =
    [
        "订单号", "客户单号", "门店Id", "门店代码", "门店名称", "下单人", "眼别", "销售镜种代码", "销售镜种名称", "SPH", "CYL",
    ];

    /// <summary>
    /// 生成镜袋贴纸文件
    /// </summary>
    /// <param name="list">装箱单列表</param>
    /// <param name="fileNamePrefix">文件名前缀(不含扩展名)</param>
    /// <returns>文件</returns>
    public static FileDto Write(IReadOnlyList<PackingSlipDto> list, string fileNamePrefix)
    {
        using XLWorkbook workbook = new();
        ExcelUtils.ApplyCalibriFont(workbook);
        IXLWorksheet sheet = workbook.Worksheets.Add("镜袋贴纸");

        for (int index = 0; index < Headers.Length; index++)
        {
            IXLCell cell = sheet.Cell(1, index + 1);
            cell.Value = Headers[index];
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontFamilyNumbering = XLFontFamilyNumberingValues.NotApplicable;
            cell.Style.Font.FontName = FontName;
        }

        int rowIndex = 2;

        foreach (PackingSlipDto model in list)
        {
            // 与 Java 一致: 数量大于 0 且不是 RX 才出贴纸行
            if (model.QtyR > 0 && !model.IsRxR)
            {
                rowIndex = WriteRow(sheet, rowIndex, model, "R", model.SphR, model.CylR, model.SalesLensCodeR, model.SalesLensNameR);
            }

            if (model.QtyL > 0 && !model.IsRxL)
            {
                rowIndex = WriteRow(sheet, rowIndex, model, "L", model.SphL, model.CylL, model.SalesLensCodeL, model.SalesLensNameL);
            }
        }

        ExcelUtils.AutoSetBorder(sheet);
        ExcelUtils.AutoSetWidth(sheet);

        string fileName = fileNamePrefix + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".xlsx";

        return new FileDto(fileName, ExcelUtils.ToBytes(workbook), ExcelContentType.Xlsx);
    }

    /// <summary>
    /// 写一行贴纸数据
    /// </summary>
    private static int WriteRow(IXLWorksheet sheet, int rowIndex, PackingSlipDto model, string eyeType, decimal? sph, decimal? cyl, string salesLensCode, string salesLensName)
    {
        sheet.Cell(rowIndex, 1).Value = model.OrderNumber;
        sheet.Cell(rowIndex, 2).Value = model.CustomerOrderNumber;
        sheet.Cell(rowIndex, 3).Value = model.StoreId;
        sheet.Cell(rowIndex, 4).Value = model.StoreCode;
        sheet.Cell(rowIndex, 5).Value = model.StoreName;
        sheet.Cell(rowIndex, 6).Value = model.Orderer ?? string.Empty;
        sheet.Cell(rowIndex, 7).Value = eyeType;
        sheet.Cell(rowIndex, 8).Value = salesLensCode;
        sheet.Cell(rowIndex, 9).Value = salesLensName;
        sheet.Cell(rowIndex, 10).Value = sph.HasValue ? sph.Value : string.Empty;
        sheet.Cell(rowIndex, 11).Value = cyl.HasValue ? cyl.Value : string.Empty;

        return rowIndex + 1;
    }
}
