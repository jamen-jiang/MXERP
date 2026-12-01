using System.Globalization;
using ClosedXML.Excel;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.PackingSlips.Queries;

/// <summary>
/// 导出 AS501 盒子贴纸(对应 Java ExportPackingSlipBoxBillQuery)
/// </summary>
/// <remarks>
/// Java 侧用 FastReport("As501BoxBill" .fpx) 输出; .NET 侧没有报表网关, 按同一份数据直接生成 xlsx。
/// 分组键与日期码规则与 Java 完全一致。
/// </remarks>
public sealed class ExportPackingSlipBoxBillQuery : PackingSlipQueryRequest, IQuery<FileDto>
{
}

/// <summary>
/// 导出 AS501 盒子贴纸处理器
/// </summary>
public sealed class ExportPackingSlipBoxBillQueryHandler : IQueryHandler<ExportPackingSlipBoxBillQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const string FontName = "Calibri";

    private static readonly string[] Headers =
    [
        "二维码", "门店Id", "门店代码", "门店名称", "门店地区", "创建时间", "更新时间",
    ];

    private readonly IPackingSlipQueryService _packingSlipQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="packingSlipQueryService">装箱单查询服务</param>
    public ExportPackingSlipBoxBillQueryHandler(IPackingSlipQueryService packingSlipQueryService)
    {
        _packingSlipQueryService = packingSlipQueryService;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportPackingSlipBoxBillQuery query, CancellationToken cancellationToken = default)
    {
        List<PackingSlipDto> list = await _packingSlipQueryService.GetListAsync(query, cancellationToken);

        List<As501BoxBill> bills = [.. list
            .GroupBy(x =>
            {
                int dateCode = BuildDateCode(x.DeliveredOn);
                return x.QrCode + "|" + dateCode.ToString(CultureInfo.InvariantCulture) + "|"
                    + x.StoreId.ToString(CultureInfo.InvariantCulture) + "|" + x.StoreCode + "|" + x.StoreName + "|" + (x.StoreAreaCode ?? string.Empty);
            })
            .Select(group =>
            {
                PackingSlipDto first = group.First();
                int dateCode = BuildDateCode(first.DeliveredOn);

                return new As501BoxBill
                {
                    QrCode = dateCode.ToString(CultureInfo.InvariantCulture) + first.QrCode,
                    StoreId = first.StoreId,
                    StoreCode = first.StoreCode,
                    StoreName = first.StoreName,
                    StoreAreaCode = first.StoreAreaCode,
                    CreatedOn = group.Max(x => x.CreationTime),
                    UpdatedOn = group.Max(x => x.LastModificationTime),
                };
            })
            .OrderByDescending(x => x.UpdatedOn.HasValue)
            .ThenByDescending(x => x.UpdatedOn)
            .ThenByDescending(x => x.CreatedOn.HasValue)
            .ThenByDescending(x => x.CreatedOn)];

        using XLWorkbook workbook = new();
        ExcelUtils.ApplyCalibriFont(workbook);
        IXLWorksheet sheet = workbook.Worksheets.Add("盒子贴纸");

        for (int index = 0; index < Headers.Length; index++)
        {
            IXLCell cell = sheet.Cell(1, index + 1);
            cell.Value = Headers[index];
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontFamilyNumbering = XLFontFamilyNumberingValues.NotApplicable;
            cell.Style.Font.FontName = FontName;
        }

        int rowIndex = 2;

        foreach (As501BoxBill bill in bills)
        {
            sheet.Cell(rowIndex, 1).Value = bill.QrCode;
            sheet.Cell(rowIndex, 2).Value = bill.StoreId ?? 0;
            sheet.Cell(rowIndex, 3).Value = bill.StoreCode;
            sheet.Cell(rowIndex, 4).Value = bill.StoreName;
            sheet.Cell(rowIndex, 5).Value = bill.StoreAreaCode ?? string.Empty;
            sheet.Cell(rowIndex, 6).Value = bill.CreatedOn?.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) ?? string.Empty;
            sheet.Cell(rowIndex, 7).Value = bill.UpdatedOn?.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) ?? string.Empty;
            rowIndex++;
        }

        ExcelUtils.AutoSetBorder(sheet);
        ExcelUtils.AutoSetWidth(sheet);

        string fileName = "盒子贴纸" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".xlsx";

        return new FileDto(fileName, ExcelUtils.ToBytes(workbook), ExcelContentType.Xlsx);
    }

    /// <summary>
    /// 日期码: 年份后两位 * 10000 + 月份 * 100 + 日
    /// </summary>
    private static int BuildDateCode(DateTime value)
    {
        return (value.Year % 100) * 10000 + value.Month * 100 + value.Day;
    }
}
