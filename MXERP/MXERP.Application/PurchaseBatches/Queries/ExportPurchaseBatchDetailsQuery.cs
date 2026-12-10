using Snow.Excel;
using System.Globalization;
using MXERP.Application.Common.Contracts;
using MXERP.Application.Common.Excel;
using MXERP.Common.Compression;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using MXERP.Domain.Common.Enums;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.PurchaseBatches.Queries;

/// <summary>
/// 导出采购批次明细列表: 对应 Java 侧 ExportPurchaseBatchDetailsQuery
/// </summary>
/// <remarks>
/// 与 Java 一致: 逐采购批次生成成品度数矩阵(或半成品表), 一个批次一个 zip 条目;
/// 表头写关联客户订单号 / 关联订单参考号 / 销售产品代码 / 产品代码 / 产品名称,
/// 成品额外在第 19 列写本表用到的直径(尺寸)集合。
/// </remarks>
public sealed class ExportPurchaseBatchDetailsQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">采购批次Id列表</param>
    /// <param name="qtyType">数量口径(可空, 缺省取 Qty)</param>
    public ExportPurchaseBatchDetailsQuery(List<long> ids, string? qtyType)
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
/// 导出采购批次明细列表处理器
/// </summary>
public sealed class ExportPurchaseBatchDetailsQueryHandler : IQueryHandler<ExportPurchaseBatchDetailsQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private readonly IPurchaseBatchQueryService _queryService;
    private readonly ISkuInfoService _skuInfoService;
    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">采购批次查询服务</param>
    /// <param name="skuInfoService">Sku 明细 Excel 服务</param>
    /// <param name="excelWriter">Excel 写端口</param>
    public ExportPurchaseBatchDetailsQueryHandler(
        IPurchaseBatchQueryService queryService,
        ISkuInfoService skuInfoService,
        IExcelWriter excelWriter)
    {
        _queryService = queryService;
        _skuInfoService = skuInfoService;
        _excelWriter = excelWriter;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportPurchaseBatchDetailsQuery query, CancellationToken cancellationToken = default)
    {
        try
        {
            QtyTypeEnum qtyType = ResolveQtyType(query.QtyType);
            List<PurchaseBatchDto> batches = await _queryService.GetListByIdsAsync(query.Ids, cancellationToken);
            bool isEndProduct = batches.Count > 0
                && string.Equals(batches[0].ProductType, nameof(ProductTypeEnum.EndProduct), StringComparison.Ordinal);

            using ZipPackage zipPackage = new();

            foreach (PurchaseBatchDto batch in batches)
            {
                if (batch.SkuInfos.Count == 0)
                {
                    continue;
                }

                string? spuCode = batch.SkuInfos[0].SpuCode;
                string? spuName = batch.SkuInfos[0].SpuName;

                ExcelWorkbook workbook = new();
                List<ExcelSheet> sheets = await BuildSheetsAsync(
                    workbook, batch.SkuInfos, batch.SkuInfos[0].SpuId, isEndProduct, qtyType, cancellationToken);

                if (sheets.Count == 0)
                {
                    continue;
                }

                foreach (ExcelSheet sheet in sheets)
                {
                    WriteHeadRow(sheet, batch, spuCode, spuName, batch.SkuInfos, isEndProduct);
                    ExcelUtils.AutoSetBorder(sheet);
                }

                byte[] content = _excelWriter.Write(workbook);
                string entryName = batch.Number + "-" + (spuCode ?? string.Empty) + "-" + (spuName ?? string.Empty)
                    + "-(" + PickBatchQty(batch, qtyType).ToString(CultureInfo.InvariantCulture) + ").xlsx";

                await zipPackage.AddEntryAsync(entryName, content, cancellationToken);
            }

            string fileName = "采购批次明细列表" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".zip";

            return new FileDto(fileName, zipPackage.ToArray(), ExcelContentType.Zip);
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"导出采购批次明细失败: {exception.Message}");
        }
    }

    /// <summary>
    /// 按产品类型生成成品/半成品 sheet
    /// </summary>
    /// <param name="workbook">工作簿</param>
    /// <param name="skuInfos">明细行</param>
    /// <param name="spuId">产品Id</param>
    /// <param name="isEndProduct">是否成品</param>
    /// <param name="qtyType">数量口径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工作表列表</returns>
    private async Task<List<ExcelSheet>> BuildSheetsAsync(
        ExcelWorkbook workbook,
        List<PurchaseBatchItemDto> skuInfos,
        long? spuId,
        bool isEndProduct,
        QtyTypeEnum qtyType,
        CancellationToken cancellationToken)
    {
        if (isEndProduct)
        {
            List<SkuInfoDto> endProductSkuInfos = [.. skuInfos];

            if (spuId is not null)
            {
                if (endProductSkuInfos.Count == 0)
                {
                    endProductSkuInfos.Add(new SkuInfoDto { SpuId = spuId });
                }
                else
                {
                    endProductSkuInfos[0] = endProductSkuInfos[0].WithProduct(null, spuId);
                }
            }

            List<ExcelSheet> sheets = await _skuInfoService.WriteEndProductSheetsAsync(
                endProductSkuInfos, null, isZeroGenerate: false, qtyType, cancellationToken);
            ExcelUtils.AddSheets(workbook, sheets);
            return sheets;
        }

        ExcelSheet sheet = await _skuInfoService.GenerateSemiProductSheetAsync(
            workbook, skuInfos, null, spuId, null, qtyType, isShowEmpty: false, beginRow: 2, cancellationToken);

        return sheet is null ? [] : [sheet];
    }

    /// <summary>
    /// 写表头行: 关联客户订单号 / 关联订单参考号 / 销售产品代码 / 产品代码 / 产品名称, 成品再加直径集合
    /// </summary>
    /// <param name="sheet">工作表</param>
    /// <param name="batch">采购批次</param>
    /// <param name="spuCode">产品代码</param>
    /// <param name="spuName">产品名称</param>
    /// <param name="skuInfos">明细行</param>
    /// <param name="isEndProduct">是否成品</param>
    private static void WriteHeadRow(
        ExcelSheet sheet,
        PurchaseBatchDto batch,
        string? spuCode,
        string? spuName,
        List<PurchaseBatchItemDto> skuInfos,
        bool isEndProduct)
    {
        sheet.Cell(1, 4).Value = batch.RelationCustomerOrderNumber ?? string.Empty;
        sheet.Cell(1, 7).Value = batch.RelationOrderRef ?? string.Empty;
        sheet.Cell(1, 10).Value = batch.SalesSpuCode ?? string.Empty;
        sheet.Cell(1, 13).Value = spuCode ?? string.Empty;
        sheet.Cell(1, 16).Value = spuName ?? string.Empty;

        if (!isEndProduct)
        {
            return;
        }

        // Java: sheet 名含 "+" 即正散, 否则负散
        bool isZhengSan = sheet.Name.Contains('+', StringComparison.Ordinal);

        List<string> sizes = skuInfos
            .Where(x => IsZhengSan(x) == isZhengSan)
            .Select(GetSize)
            .Where(x => x is not null && x != 99)
            .Select(x => x!.Value.ToString(CultureInfo.InvariantCulture))
            .Distinct()
            .ToList();

        sheet.Cell(1, 19).Value = string.Join("/", sizes);
    }

    /// <summary>
    /// 判断明细行是否正散(SPH &gt; 0)
    /// </summary>
    /// <param name="skuInfo">明细行</param>
    /// <returns>正散返回 true</returns>
    private static bool IsZhengSan(PurchaseBatchItemDto skuInfo)
    {
        return (skuInfo.SkuAttributes?.Sph ?? 0) > 0;
    }

    /// <summary>
    /// 取明细行的直径(尺寸)
    /// </summary>
    /// <param name="skuInfo">明细行</param>
    /// <returns>直径, 无值返回 null</returns>
    private static int? GetSize(PurchaseBatchItemDto skuInfo)
    {
        return ToNullableInt(skuInfo.OtherAttributes, "Size");
    }

    /// <summary>
    /// 取整型属性值
    /// </summary>
    /// <param name="attributes">属性字典</param>
    /// <param name="key">键</param>
    /// <returns>属性值, 缺失返回 0</returns>
    private static int ToInt(SortedDictionary<string, object?>? attributes, string key)
    {
        return ToNullableInt(attributes, key) ?? 0;
    }

    /// <summary>
    /// 取可空整型属性值
    /// </summary>
    /// <param name="attributes">属性字典</param>
    /// <param name="key">键</param>
    /// <returns>属性值, 缺失返回 null</returns>
    private static int? ToNullableInt(SortedDictionary<string, object?>? attributes, string key)
    {
        if (attributes is null || !attributes.TryGetValue(key, out object? value) || value is null)
        {
            return null;
        }

        if (value is IConvertible convertible)
        {
            return convertible.ToInt32(CultureInfo.InvariantCulture);
        }

        return null;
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

        return Enum.TryParse(qtyType, ignoreCase: true, out QtyTypeEnum result) ? result : QtyTypeEnum.Qty;
    }

    /// <summary>
    /// 取批次上对应口径的数量(用于 zip 条目名)
    /// </summary>
    /// <param name="batch">采购批次</param>
    /// <param name="qtyType">数量口径</param>
    /// <returns>数量</returns>
    private static double PickBatchQty(PurchaseBatchDto batch, QtyTypeEnum qtyType)
    {
        return qtyType switch
        {
            QtyTypeEnum.LeaveStockQty => batch.LeaveStockQty,
            QtyTypeEnum.OweQty => batch.OweQty,
            QtyTypeEnum.PendingLeaveStockQty => batch.PendingLeaveStockQty,
            QtyTypeEnum.CanLeaveStockQty => batch.CanLeaveStockQty,
            _ => batch.Qty,
        };
    }
}

