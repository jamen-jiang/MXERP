using System.Reflection.Emit;
using Elsa.Workflows.Activities;
using MXERP.Application.Common.Dtos;
using MXERP.Application.Common.Excel;
using MXERP.Common.Compression;
using MXERP.Common.Responses;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;
using Snow.Excel;
using Snow.Exceptions;
using Snow.Http;
using Snow.Messaging;

namespace MXERP.Application.PurchaseBatches.Queries;

/// <summary>
/// 导出采购批次明细汇总列表: 对应 Java 侧 ExportPurchaseBatchDetailSummarysQuery
/// </summary>
/// <remarks>
/// 与 Java 一致: 按产品(SpuId)去重合并多个采购批次, 一个产品一个 xlsx 条目,
/// 表头只写关联客户订单号(第 1 列)、关联订单参考号(第 7 列)、产品代码(第 13 列)、产品名称(第 16 列)。
/// </remarks>
public sealed class ExportPurchaseBatchDetailSummarysQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">采购批次Id列表</param>
    /// <param name="qtyType">数量口径(可空, 缺省取 Qty)</param>
    public ExportPurchaseBatchDetailSummarysQuery(List<long> ids, string? qtyType)
    {
        Ids = ids ?? [];
        QtyType = qtyType;
    }

    /// <summary>
    /// 采购批次Id列表
    /// </summary>
    public List<long> Ids { get; private set; }

    /// <summary>
    /// 数量口径(可空)
    /// </summary>
    public string? QtyType { get; private set; }
}

/// <summary>
/// 导出采购批次明细汇总列表处理器
/// </summary>
[TransientService]
public sealed class ExportPurchaseBatchDetailSummarysQueryHandler
    : IQueryHandler<ExportPurchaseBatchDetailSummarysQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private readonly IPurchaseBatchQueryService _queryService;
    private readonly SkuInfoService _skuInfoService;
    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">采购批次查询服务</param>
    /// <param name="skuInfoService">Sku 明细 Excel 服务</param>
    /// <param name="excelWriter">Excel 写端口</param>
    public ExportPurchaseBatchDetailSummarysQueryHandler(
        IPurchaseBatchQueryService queryService,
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
        ExportPurchaseBatchDetailSummarysQuery query,
        CancellationToken cancellationToken = default
    )
    {
        QtyTypeEnum qtyType = ResolveQtyType(query.QtyType);
        List<PurchaseBatchDto> batches = await _queryService.GetListByIdsAsync(
            query.Ids,
            cancellationToken
        );
        string fileName = "采购批次明细汇总列表" + DateTime.Now.ToString(FileTimeFormat) + ".zip";

        if (batches.Count == 0)
        {
            return new FileDto(fileName, [], MimeTypes.GetByFileName(fileName));
        }

        bool isEndProduct = string.Equals(
            batches[0].ProductType,
            nameof(ProductTypeEnum.EndProduct),
            StringComparison.Ordinal
        );

        try
        {
            // 按产品去重(SpuId + SpuCode + SpuName)
            var spus = batches
                .SelectMany(x => x.SkuInfos)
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
                List<PurchaseBatchDto> matchedBatches = batches
                    .Where(x => x.SkuInfos.Any(s => s.SpuId == spu.SpuId))
                    .ToList();

                if (matchedBatches.Count == 0)
                {
                    continue;
                }

                List<PurchaseBatchItemDto> skuInfos = matchedBatches
                    .SelectMany(x => x.SkuInfos)
                    .ToList();

                List<ExcelSheet> sheets = await _skuInfoService.WriteSheetsAsync(
                    skuInfos,
                    null,
                    isShowEmpty: false,
                    qtyType,
                    cancellationToken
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
                    IEnumerable<PurchaseBatchDto> source = batches;

                    if (isEndProduct)
                    {
                        // Java: 正散/负散各自只统计本表覆盖的批次
                        bool isZhengSan = sheet.Name.Contains('+', StringComparison.Ordinal);
                        source = batches.Where(x =>
                            x.SkuInfos.Any(s => IsZhengSan(s) == isZhengSan)
                        );
                    }

                    List<PurchaseBatchDto> list = source.ToList();

                    string number = string.Join(
                        ",",
                        list.Select(x => x.RelationCustomerOrderNumber)
                            .Where(x => x is not null)
                            .Distinct()
                    );

                    string businessOrderRef = string.Join(
                        ",",
                        list.Select(x => x.RelationOrderRef).Where(x => x is not null).Distinct()
                    );

                    sheet.Cell(1, 1).Value = number;
                    sheet.Cell(1, 7).Value = businessOrderRef;
                    sheet.Cell(1, 13).Value = spu.SpuCode;
                    sheet.Cell(1, 16).Value = spu.SpuName;
                    sheet.AutoBorder = true;
                }

                byte[] content = _excelWriter.Write(workbook);
                double qty = PickSummaryQty(skuInfos, qtyType);
                string entryName = spu.SpuCode + "-" + spu.SpuName + "-(" + qty + ").xlsx";

                await zipPackage.AddEntryAsync(entryName, content, cancellationToken);
            }

            return new FileDto(fileName, zipPackage.ToArray(), MimeTypes.GetByFileName(fileName));
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"导出采购批次明细汇总失败: {exception.Message}");
        }
    }

    /// <summary>
    /// 判断明细行是否正散(SPH &gt; 0)
    /// </summary>
    /// <param name="skuInfo">明细行</param>
    /// <returns>正散返回 true</returns>
    private static bool IsZhengSan(PurchaseBatchItemDto skuInfo)
    {
        return (skuInfo.SpecAttributes?.Sph ?? 0) > 0;
    }

    /// <summary>
    /// 解析数量口径(空/非法回 Qty)
    /// </summary>
    /// <param name="qtyType">数量口径文本</param>
    /// <returns>数量口径</returns>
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
    /// <param name="skuInfos">明细行</param>
    /// <param name="qtyType">数量口径</param>
    /// <returns>汇总数量</returns>
    private static double PickSummaryQty(List<PurchaseBatchItemDto> skuInfos, QtyTypeEnum qtyType)
    {
        return qtyType switch
        {
            QtyTypeEnum.LeaveStockQty => skuInfos.Sum(x => x.LeaveStockQty ?? 0),
            QtyTypeEnum.OweQty => skuInfos.Sum(x => x.OweQty ?? 0),
            QtyTypeEnum.PendingLeaveStockQty => skuInfos.Sum(x => x.PendingLeaveStockQty ?? 0),
            QtyTypeEnum.CanLeaveStockQty => skuInfos.Sum(x => x.CanLeaveStockQty ?? 0),
            _ => skuInfos.Sum(x => x.Qty),
        };
    }
}
