using DocumentFormat.OpenXml.Spreadsheet;
using MXERP.Application.Common.Dtos;
using MXERP.Application.Common.Excel;
using MXERP.Application.PurchaseBatches.Queries;
using MXERP.Common.Compression;
using MXERP.Common.Responses;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;
using Snow.Excel;
using Snow.Exceptions;
using Snow.Http;
using Snow.Messaging;

namespace MXERP.Application.PurchaseBatchItems.Queries;

/// <summary>
/// 导出采购批次项明细汇总列表
/// </summary>
/// <remarks>
/// 按产品(SpuId)去重合并多个采购批次项, 一个产品一个 xlsx 条目。
/// </remarks>
public sealed class ExportPurchaseBatchItemDetailSummarysQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="uniqueKeys">采购批次项唯一键列表</param>
    /// <param name="qtyType">数量口径(可空, 缺省取 Qty)</param>
    public ExportPurchaseBatchItemDetailSummarysQuery(List<string> uniqueKeys, string? qtyType)
    {
        UniqueKeys = uniqueKeys ?? [];
        QtyType = qtyType;
    }

    /// <summary>
    /// 采购批次项唯一键列表
    /// </summary>
    public List<string> UniqueKeys { get; private set; }

    /// <summary>
    /// 数量口径(可空)
    /// </summary>
    public string? QtyType { get; private set; }
}

/// <summary>
/// 导出采购批次项明细汇总列表处理器
/// </summary>
[TransientService]
public sealed class ExportPurchaseBatchItemDetailSummarysQueryHandler
    : IQueryHandler<ExportPurchaseBatchItemDetailSummarysQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private readonly IPurchaseBatchItemQueryService _queryService;
    private readonly SkuInfoService _skuInfoService;
    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">采购批次项查询服务</param>
    /// <param name="skuInfoService">Sku 明细 Excel 服务</param>
    /// <param name="excelWriter">Excel 写端口</param>
    public ExportPurchaseBatchItemDetailSummarysQueryHandler(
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
        ExportPurchaseBatchItemDetailSummarysQuery query,
        CancellationToken cancellationToken = default
    )
    {
        QtyTypeEnum qtyType = ResolveQtyType(query.QtyType);
        List<PurchaseBatchItemExpandedDto> list = await _queryService.GetListByUniqueKeysAsync(
            query.UniqueKeys,
            cancellationToken
        );
        string fileName = "采购批次项明细汇总列表" + DateTime.Now.ToString(FileTimeFormat) + ".zip";

        if (list.Count == 0)
        {
            return new FileDto(fileName, [], MimeTypes.GetByFileName(fileName));
        }

        bool isEndProduct = string.Equals(
            list[0].ProductType,
            nameof(ProductTypeEnum.EndProduct),
            StringComparison.Ordinal
        );

        try
        {
            // 按产品去重(SpuId + SpuCode + SpuName)
            var spus = list.SelectMany(x => x.SkuInfos)
                .Select(x => new
                {
                    x.SpuId,
                    x.SpuCode,
                    x.SpuName,
                })
                .Distinct()
                .ToList();

            using var zipPackage = new ZipPackage();

            foreach (var spu in spus)
            {
                List<PurchaseBatchItemExpandedDto> matchedItems = list.Where(x =>
                        x.SkuInfos.Any(s => s.SpuId == spu.SpuId)
                    )
                    .ToList();

                if (matchedItems.Count == 0)
                {
                    continue;
                }

                List<PurchaseBatchItemDto> skuInfos = matchedItems
                    .SelectMany(x => x.SkuInfos)
                    .ToList();
                List<SkuInfoDto> sheetItems = [.. skuInfos];

                // 占位: 无明细行时也要按产品出表
                if (isEndProduct && spu.SpuId is not null)
                {
                    if (sheetItems.Count == 0)
                    {
                        sheetItems.Add(new SkuInfoDto { SpuId = spu.SpuId });
                    }
                    else
                    {
                        sheetItems[0].SalesSpuId = null;
                        sheetItems[0].SpuId = spu.SpuId;
                    }
                }

                List<ExcelSheet> sheets = await _skuInfoService.WriteSheetsAsync(
                    sheetItems,
                    isShowEmpty: false,
                    qtyType: qtyType,
                    cancellationToken: cancellationToken
                );

                if (sheets.Count == 0)
                {
                    continue;
                }

                var workbook = new ExcelWorkbook();
                foreach (ExcelSheet sheet in sheets)
                {
                    workbook.AddSheet(sheet);
                    sheet.InsertRow(1);
                    IEnumerable<PurchaseBatchItemExpandedDto> source = matchedItems;

                    if (isEndProduct)
                    {
                        // Java: 正散/负散各自只统计本表覆盖的批次
                        bool isZhengSan = sheet.Name.Contains('+', StringComparison.Ordinal);
                        source = matchedItems.Where(x =>
                            x.SkuInfos.Any(s => IsZhengSan(s) == isZhengSan)
                        );
                    }

                    List<PurchaseBatchItemExpandedDto> listTemp = source.ToList();

                    string number = string.Join(
                        ",",
                        listTemp
                            .Select(x => x.RelationCustomerOrderNumber)
                            .Where(x => x is not null)
                            .Distinct()
                    );

                    string businessOrderRef = string.Join(
                        ",",
                        listTemp
                            .Select(x => x.RelationOrderRef)
                            .Where(x => x is not null)
                            .Distinct()
                    );

                    sheet.Cell(1, 1).Value = number;
                    sheet.Cell(1, 7).Value = businessOrderRef;
                    sheet.Cell(1, 13).Value = spu.SpuCode;
                    sheet.Cell(1, 16).Value = spu.SpuName;
                    sheet.AutoBorder = true;
                }

                byte[] content = _excelWriter.Write(workbook);
                double qty = PickSummaryQty(skuInfos, qtyType);
                string entryName =
                    (spu.SpuCode ?? string.Empty)
                    + "-"
                    + (spu.SpuName ?? string.Empty)
                    + "-("
                    + qty.ToString()
                    + ").xlsx";

                await zipPackage.AddEntryAsync(entryName, content, cancellationToken);
            }

            return new FileDto(fileName, zipPackage.ToArray(), MimeTypes.GetByFileName(fileName));
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"导出采购批次项明细汇总失败: {exception.Message}");
        }
    }

    /// <summary>
    /// 判断明细行是否正散(SPH &gt; 0)
    /// </summary>
    private static bool IsZhengSan(PurchaseBatchItemDto skuInfo)
    {
        return (skuInfo.SpecAttributes?.Sph ?? 0) > 0;
    }

    /// <summary>
    /// 解析数量口径(空/非法回 Qty)
    /// </summary>
    private static QtyTypeEnum ResolveQtyType(string? qtyType)
    {
        if (qtyType.IsNullOrWhiteSpace())
        {
            return QtyTypeEnum.Qty;
        }

        return Enum.TryParse(qtyType, ignoreCase: true, out QtyTypeEnum result)
            ? result
            : QtyTypeEnum.Qty;
    }

    /// <summary>
    /// 按口径汇总明细数量(用于 zip 条目名)
    /// </summary>
    private static double PickSummaryQty(List<PurchaseBatchItemDto> skuInfos, QtyTypeEnum qtyType)
    {
        return qtyType switch
        {
            QtyTypeEnum.PurchaseQty => skuInfos.Sum(x => x.PurchaseQty ?? 0),
            QtyTypeEnum.LeaveStockQty => skuInfos.Sum(x => x.LeaveStockQty ?? 0),
            QtyTypeEnum.OweQty => skuInfos.Sum(x => x.OweQty ?? 0),
            QtyTypeEnum.PendingLeaveStockQty => skuInfos.Sum(x => x.PendingLeaveStockQty ?? 0),
            QtyTypeEnum.CanLeaveStockQty => skuInfos.Sum(x => x.CanLeaveStockQty ?? 0),
            _ => skuInfos.Sum(x => x.Qty),
        };
    }
}
