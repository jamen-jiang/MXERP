using Snow.Excel;
using MXERP.Application.Common.Contracts;
using MXERP.Application.Common.Excel;
using MXERP.Application.Stocks.Queries;
using MXERP.Common.Compression;
using Snow.Http;
using MXERP.Common.Responses;
using MXERP.Domain.Common.Enums;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SpuStocks.Queries;

/// <summary>
/// 导出产品库存明细列表: 对应 Java 侧 ExportSpuStockDetailsQuery
/// </summary>
public sealed class ExportSpuStockDetailsQuery : IQuery<FileDto>
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string? ProductType { get; set; }

    /// <summary>
    /// 数量类型
    /// </summary>
    public string? QtyType { get; set; }

    /// <summary>
    /// Keys(形如 "SpuId|WarehouseId")
    /// </summary>
    public List<string> Keys { get; set; } = [];

    /// <summary>
    /// 构造器
    /// </summary>
    public ExportSpuStockDetailsQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="qtyType">数量类型</param>
    /// <param name="keys">Keys(形如 "SpuId|WarehouseId")</param>
    public ExportSpuStockDetailsQuery(string? productType, string? qtyType, List<string> keys)
    {
        ProductType = productType;
        QtyType = qtyType;
        Keys = keys;
    }
}

/// <summary>
/// 导出产品库存明细列表处理器
/// </summary>
/// <remarks>
/// <para>成品: 每个 产品+仓库 出一份成品矩阵 xlsx(负散 + 正散两张 sheet), 整体打成 zip, 条目名为 仓库代码/产品代码.xlsx。</para>
/// <para>半成品: 按仓库分 sheet 出单个 xlsx, sheet 名取仓库代码。</para>
/// </remarks>
public sealed class ExportSpuStockDetailsQueryHandler : IQueryHandler<ExportSpuStockDetailsQuery, FileDto>
{
    /// <summary>
    /// 文件名时间格式
    /// </summary>
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private readonly ISpuStockQueryService _spuStockQueryService;
    private readonly IStockQueryService _stockQueryService;
    private readonly ISkuInfoService _skuInfoService;
    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="spuStockQueryService">产品库存查询服务</param>
    /// <param name="stockQueryService">库存查询服务</param>
    /// <param name="skuInfoService">Sku 明细 Excel 服务</param>
    /// <param name="excelWriter">Excel 写端口</param>
    public ExportSpuStockDetailsQueryHandler(
        ISpuStockQueryService spuStockQueryService,
        IStockQueryService stockQueryService,
        ISkuInfoService skuInfoService,
        IExcelWriter excelWriter)
    {
        _spuStockQueryService = spuStockQueryService;
        _stockQueryService = stockQueryService;
        _skuInfoService = skuInfoService;
        _excelWriter = excelWriter;
    }

    /// <summary>
    /// 处理导出产品库存明细列表
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件响应</returns>
    public async Task<FileDto> HandleAsync(ExportSpuStockDetailsQuery query, CancellationToken cancellationToken = default)
    {
        QtyTypeEnum qtyType = ResolveQtyType(query.QtyType);
        string productType = query.ProductType ?? string.Empty;
        string stamp = DateTime.Now.ToString(FileTimeFormat);

        try
        {
            // 1. 按 产品 + 仓库 汇总
            List<SpuStockDto> list = await _spuStockQueryService.GetListByProductTypeAndKeysAsync(productType, query.Keys, cancellationToken);

                List<string> uniqueValues = [.. list.Select(x => x.SpuId + "|" + x.WarehouseId).Distinct()];

            // 2. 取 SKU 库存明细
            List<StockDto> skuInfos = await _stockQueryService.GetListByProductTypeAndKeysAsync(productType, uniqueValues, cancellationToken);

            if (productType == nameof(ProductTypeEnum.EndProduct))
            {
                using var package = new ZipPackage();
                foreach (SpuStockDto item in list)
                {
                    List<StockDto> items = [.. skuInfos.Where(x => x.SpuId == item.SpuId && x.WarehouseId == item.WarehouseId)];

                    List<SkuInfoDto> endProductItems = [.. items];

                    if (endProductItems.Count == 0)
                    {
                        endProductItems.Add(new SkuInfoDto { SpuId = item.SpuId });
                    }
                    else
                    {
                        endProductItems[0] = endProductItems[0].WithProduct(null, item.SpuId);
                    }

                    var itemWorkbook = new ExcelWorkbook();
                    List<ExcelSheet> sheets = await _skuInfoService.WriteEndProductSheetsAsync(endProductItems, null, false, qtyType, cancellationToken);
                    foreach (ExcelSheet sheet in sheets)
                    {
                        itemWorkbook.AddSheet(sheet);
                    }
                    await package.AddEntryAsync(item.WarehouseCode + "/" + item.SpuCode + ".xlsx", _excelWriter.Write(itemWorkbook), cancellationToken);
                }

                return new FileDto("库存明细列表" + stamp + ".zip", package.ToArray(), MimeTypes.GetByExtension("zip"));
            }

            var workbook = new ExcelWorkbook();
            List<WarehouseKey> warehouses = [.. skuInfos
                .Select(x => new WarehouseKey(x.WarehouseId ?? 0L, x.WarehouseCode))
                .Distinct()
                .OrderBy(x => x.WarehouseCode, StringComparer.Ordinal)];

            foreach (WarehouseKey warehouse in warehouses)
            {
                List<SkuInfoDto> items = [.. skuInfos.Where(x => x.WarehouseId == warehouse.WarehouseId)];

                // 占位: 有汇总行但无明细的产品也出全 0 行(与成品分支一致)
                foreach (SpuStockDto spuStock in list.Where(x => x.WarehouseId == warehouse.WarehouseId))
                {
                    if (items.All(x => x.SpuId != spuStock.SpuId))
                    {
                        items.Add(new SkuInfoDto { SpuId = spuStock.SpuId });
                    }
                }

                ExcelSheet? sheet = await _skuInfoService.WriteSemiProductSheetAsync(
                    items,
                    warehouse.WarehouseCode ?? string.Empty,
                    isShowEmpty: true,
                    qtyType,
                    cancellationToken);
                if (sheet is not null)
                {
                    workbook.AddSheet(sheet);
                }
            }

            return new FileDto("库存明细列表" + stamp + ".xlsx", _excelWriter.Write(workbook), MimeTypes.GetByExtension("xlsx"));
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException("导出产品库存明细失败: " + exception.Message);
        }
    }

    /// <summary>
    /// 解析数量类型, 空或非法则默认 QTY
    /// </summary>
    /// <param name="qtyType">数量类型字符串(可空)</param>
    /// <returns>数量类型枚举</returns>
    private static QtyTypeEnum ResolveQtyType(string? qtyType)
    {
        if (qtyType.IsNullOrWhiteSpace())
        {
            return QtyTypeEnum.Qty;
        }

        return Enum.TryParse(qtyType, ignoreCase: true, out QtyTypeEnum resolved) && Enum.IsDefined(resolved) ? resolved : QtyTypeEnum.Qty;
    }

    /// <summary>
    /// 仓库去重键
    /// </summary>
    /// <param name="WarehouseId">仓库Id</param>
    /// <param name="WarehouseCode">仓库代码</param>
    private sealed record WarehouseKey(long WarehouseId, string? WarehouseCode);
}
