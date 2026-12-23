using MXERP.Application.Common.Dtos;
using MXERP.Application.Common.Excel;
using MXERP.Application.PurchaseBatches.Queries;
using MXERP.Common.Responses;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;
using Snow.Excel;
using Snow.Exceptions;
using Snow.Http;
using Snow.Messaging;

namespace MXERP.Application.PurchaseBatchItems.Queries;

/// <summary>
/// 导出采购批次项明细列表
/// </summary>
/// <remarks>
/// 单文件 xlsx: 总表 + 明细总数 + 逐 (采购批次项) 分 sheet。
/// </remarks>
public sealed class ExportPurchaseBatchItemDetailsQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="uniqueKeys">采购批次项唯一键列表</param>
    /// <param name="qtyType">数量类型(可空, 默认 Qty)</param>
    public ExportPurchaseBatchItemDetailsQuery(List<string> uniqueKeys, string? qtyType)
    {
        UniqueKeys = uniqueKeys ?? [];
        QtyType = qtyType;
    }

    /// <summary>
    /// 采购批次项唯一键列表
    /// </summary>
    public List<string> UniqueKeys { get; private set; }

    /// <summary>
    /// 数量类型(可空)
    /// </summary>
    public string? QtyType { get; private set; }
}

/// <summary>
/// 导出采购批次项明细列表处理器
/// </summary>
[TransientService]
public sealed class ExportPurchaseBatchItemDetailsQueryHandler
    : IQueryHandler<ExportPurchaseBatchItemDetailsQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private static readonly string[] SummaryHeaders =
    [
        "客人单号",
        "销售产品",
        "客人产品",
        "仓库产品",
        "完成时间",
        "近视",
        "老花",
        "总数",
    ];

    private readonly IPurchaseBatchItemQueryService _queryService;
    private readonly SkuInfoService _skuInfoService;
    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">采购批次项查询服务</param>
    /// <param name="skuInfoService">Sku信息服务</param>
    /// <param name="excelWriter">Excel 写端口</param>
    public ExportPurchaseBatchItemDetailsQueryHandler(
        IPurchaseBatchItemQueryService queryService,
        SkuInfoService skuInfoService,
        IExcelWriter excelWriter
    )
    {
        _queryService = queryService;
        _skuInfoService = skuInfoService;
        _excelWriter = excelWriter;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(
        ExportPurchaseBatchItemDetailsQuery query,
        CancellationToken cancellationToken
    )
    {
        QtyTypeEnum qtyType = ResolveQtyType(query.QtyType);
        try
        {
            List<PurchaseBatchItemExpandedDto> list = await _queryService.GetListByUniqueKeysAsync(
                query.UniqueKeys,
                cancellationToken
            );

            var workbook = new ExcelWorkbook();
            // 1. 总表
            WriteSummarySheet(workbook, list, qtyType);

            // 2. 明细总数
            var allSkuInfos = list
                .SelectMany(x => x.SkuInfos)
                .ToList();

            if (allSkuInfos.Count > 0)
            {
                List<ExcelSheet> totalSheets = await _skuInfoService.WriteSheetsAsync(
                    allSkuInfos,
                    "明细总数",
                    isShowEmpty: false,
                    qtyType,
                    cancellationToken
                );
                foreach (ExcelSheet sheet in totalSheets)
                {
                    workbook.AddSheet(sheet);
                }
            }

            // 3. 按 (产品, 仓库) 分 sheet
            foreach (PurchaseBatchItemExpandedDto item in list)
            {
                var items = item.SkuInfos.ToList();
                string sheetName =
                    $"{item.RelationCustomerOrderNumber}({item.SpuCode})({item.WarehouseCode})";
                List<ExcelSheet> sheets = await _skuInfoService.WriteSheetsAsync(
                    items,
                    sheetName,
                    isShowEmpty: false,
                    qtyType,
                    cancellationToken
                );
                foreach (ExcelSheet sheet in sheets)
                {
                    workbook.AddSheet(sheet);
                    sheet.Cell(1, 1).Value = "客人单号:";
                    sheet.Cell(1, 2).Value = item.RelationCustomerOrderNumber;
                    sheet.Cell(1, 4).Value = "销售产品:";
                    sheet.Cell(1, 5).Value = item.SalesSpuCode;
                    sheet.Cell(1, 7).Value = "仓库产品:";
                    sheet.Cell(1, 8).Value = item.SpuCode;
                    sheet.Cell(1, 10).Value = "客人产品:";
                    sheet.Cell(1, 11).Value = item.CustomerSpuCode;
                    sheet.Cell(1, 13).Value = "完成时间:";
                    sheet.Cell(1, 14).Value = item.FinishedTime?.ToString(
                        "yyyy-MM-dd HH:mm:ss"
                    ) ?? string.Empty;
                    sheet.AutoBorder = true;
                }
            }

            byte[] buffer = _excelWriter.Write(workbook);
            string fileName = "采购批次项明细列表" + DateTime.Now.ToString(FileTimeFormat) + ".xlsx";
            return new FileDto(fileName, buffer, MimeTypes.GetByFileName(fileName));
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"导出采购批次项明细失败: {exception.Message}");
        }
    }

    /// <summary>
    /// 写总表
    /// </summary>
    /// <param name="workbook">工作簿</param>
    /// <param name="list">采购批次项列表</param>
    /// <param name="qtyType">数量类型</param>
    private static void WriteSummarySheet(
        ExcelWorkbook workbook,
        List<PurchaseBatchItemExpandedDto> list,
        QtyTypeEnum qtyType
    )
    {
        ExcelSheet sheet = workbook.AddSheet("总表");
        for (int i = 0; i < SummaryHeaders.Length; i++)
        {
            ExcelCell cell = sheet.Cell(1, i + 1);
            cell.Value = SummaryHeaders[i];
            cell.Style.FontBold = true;
        }

        int rowIndex = 2;
        foreach (PurchaseBatchItemExpandedDto item in list)
        {
            List<PurchaseBatchItemDto> skuInfos = item.SkuInfos;
            bool isSemiProduct = string.Equals(
                item.ProductType,
                nameof(ProductTypeEnum.SemiProduct),
                StringComparison.Ordinal
            );
            sheet.Cell(rowIndex, 1).Value = item.RelationCustomerOrderNumber;
            sheet.Cell(rowIndex, 2).Value = item.SalesSpuCode;
            sheet.Cell(rowIndex, 3).Value = item.CustomerSpuCode;
            sheet.Cell(rowIndex, 4).Value = item.SpuCode;
            sheet.Cell(rowIndex, 5).Value = item.FinishedTime?.ToString("yyyy-MM-dd HH:mm:ss")
                ?? string.Empty;
            if (!isSemiProduct)
            {
                sheet.Cell(rowIndex, 6).Value = skuInfos
                    .Where(x => (x.SpecAttributes?.Sph ?? 0) <= 0)
                    .Sum(x => PickQty(x, qtyType));
                sheet.Cell(rowIndex, 7).Value = skuInfos
                    .Where(x => (x.SpecAttributes?.Sph ?? 0) > 0)
                    .Sum(x => PickQty(x, qtyType));
            }
            sheet.Cell(rowIndex, 8).Value = skuInfos.Sum(x => PickQty(x, qtyType));
            rowIndex++;
        }
    }

    /// <summary>
    /// 取数量类型
    /// </summary>
    /// <param name="qtyType">数量类型文本</param>
    /// <returns>数量类型</returns>
    private static QtyTypeEnum ResolveQtyType(string? qtyType)
    {
        if (
            !qtyType.IsNullOrWhiteSpace()
            && Enum.TryParse(qtyType, ignoreCase: true, out QtyTypeEnum parsed)
        )
        {
            return parsed;
        }

        return QtyTypeEnum.Qty;
    }

    /// <summary>
    /// 按数量类型取数量
    /// </summary>
    /// <param name="skuInfo">产品明细</param>
    /// <param name="qtyType">数量类型</param>
    /// <returns>数量</returns>
    private static double PickQty(SkuInfoDto skuInfo, QtyTypeEnum qtyType)
    {
        return qtyType switch
        {
            QtyTypeEnum.PurchaseQty => skuInfo.PurchaseQty ?? 0,
            QtyTypeEnum.LeaveStockQty => skuInfo.LeaveStockQty ?? 0,
            QtyTypeEnum.OweQty => skuInfo.OweQty ?? 0,
            QtyTypeEnum.PendingLeaveStockQty => skuInfo.PendingLeaveStockQty ?? 0,
            QtyTypeEnum.CanLeaveStockQty => skuInfo.CanLeaveStockQty ?? 0,
            _ => skuInfo.Qty,
        };
    }

}
