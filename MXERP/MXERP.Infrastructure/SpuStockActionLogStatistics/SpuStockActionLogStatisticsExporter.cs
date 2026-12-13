using System.Data;
using MXERP.Application.Common.Dtos;
using MXERP.Application.SpuStockActionLogStatistics.Queries;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Dictionaries;
using Snow.Application.Dtos;

namespace MXERP.Infrastructure.SpuStockActionLogStatistics;

/// <summary>
/// 出入库统计明细导出。
/// </summary>
internal sealed class SpuStockActionLogStatisticsExporter
{
    private const string EndProductType = "EndProduct";
    private const string DictEnterBusinessType = "EnterStockBusinessType";
    private const string DictLeaveBusinessType = "LeaveStockBusinessType";

    private static readonly string[] EyeTypeCodes =
    [
        .. Enum.GetValues<EyeTypeEnum>().Select(x => x.ToString()),
    ];

    private static readonly string[] EndProductFixedHeaders =
    [
        "供应商代码",
        "供应商旧代码",
        "产品代码",
        "产品名称",
        "SPH",
        "CYL",
        "期初库存",
        "期末库存",
    ];

    private static readonly string[] SemiProductFixedHeaders =
    [
        "供应商代码",
        "供应商旧代码",
        "产品代码",
        "产品名称",
        "Diameter",
        "Base",
        "Add",
    ];

    private readonly SpuStockActionLogStatisticsDetailService _detailService;

    public SpuStockActionLogStatisticsExporter(SpuStockActionLogStatisticsDetailService detailService)
    {
        _detailService = detailService;
    }

    /// <summary>
    /// 按仓库生成成品或半成品明细 Sheet。
    /// </summary>
    public async Task<List<SpuStockActionLogStatisticsExportSheet>> GetDetailSheetsAsync(
        ExportSpuStockActionLogStatisticsDetailQuery query,
        CancellationToken cancellationToken = default
    )
    {
        List<SkuInfoDto> stocks = await _detailService.GetSkuStockListAsync(
            query.ProductType,
            query.SpuId,
            query.WarehouseId,
            query.UniqueValues,
            cancellationToken
        );
        if (stocks.Count == 0)
        {
            return [];
        }

        List<DictionaryItem> enterItems = await _detailService.LoadDictItemsAsync(
            DictEnterBusinessType,
            cancellationToken
        );
        List<DictionaryItem> leaveItems = await _detailService.LoadDictItemsAsync(
            DictLeaveBusinessType,
            cancellationToken
        );
        List<DictionaryItem> customerItems = await _detailService.LoadDictItemsAsync(
            SpuStockActionLogStatisticsDetailService.GetCustomerCategory(query.ProductType),
            cancellationToken
        );

        Dictionary<string, Dictionary<(long? SkuId, long? WarehouseId), double>> enterQtyMaps = [];
        foreach (DictionaryItem item in enterItems)
        {
            enterQtyMaps[item.Value] = await LoadQtyMapAsync(query, item.Value, cancellationToken);
        }

        Dictionary<string, Dictionary<(long? SkuId, long? WarehouseId), double>> customerQtyMaps = [];
        foreach (DictionaryItem item in customerItems)
        {
            customerQtyMaps[item.Value] = await LoadQtyMapAsync(query, item.Value, cancellationToken);
        }

        Dictionary<string, Dictionary<(long? SkuId, long? WarehouseId), double>> leaveQtyMaps = [];
        foreach (DictionaryItem item in leaveItems)
        {
            leaveQtyMaps[item.Value] = await LoadQtyMapAsync(query, item.Value, cancellationToken);
        }

        Dictionary<(long? SkuId, long? WarehouseId), double> openingMap =
            await _detailService.BuildOpeningEndingMapAsync(
                stocks,
                query.ProductType,
                query.FinishedTimeStart,
                query.SpuId,
                query.WarehouseId,
                cancellationToken
            );
        Dictionary<(long? SkuId, long? WarehouseId), double> endingMap =
            await _detailService.BuildOpeningEndingMapAsync(
                stocks,
                query.ProductType,
                query.FinishedTimeEnd,
                query.SpuId,
                query.WarehouseId,
                cancellationToken
            );

        bool isEndProduct = string.Equals(query.ProductType, EndProductType, StringComparison.Ordinal);
        List<string> headers = BuildHeaders(isEndProduct, enterItems, customerItems, leaveItems);
        List<SpuStockActionLogStatisticsExportSheet> sheets = [];

        foreach (IGrouping<long?, SkuInfoDto> group in stocks.GroupBy(x => x.WarehouseId).OrderBy(x => x.Key ?? 0L))
        {
            long warehouseId = group.Key ?? 0L;
            List<SkuInfoDto> warehouseStocks = [.. group];
            string? warehouseName = warehouseStocks[0].WarehouseName;
            string sheetName = string.IsNullOrEmpty(warehouseName)
                ? "仓库" + warehouseId.ToString()
                : warehouseName;

            var table = new DataTable();
            foreach (string header in headers)
            {
                table.Columns.Add(header, typeof(object));
            }

            if (isEndProduct)
            {
                foreach (SkuInfoDto stock in warehouseStocks)
                {
                    DataRow row = table.NewRow();
                    (long? SkuId, long? WarehouseId) skuKey = (stock.SkuId, warehouseId);

                    row["供应商代码"] = stock.SupplierCode ?? string.Empty;
                    row["供应商旧代码"] = stock.SupplierOldCode ?? string.Empty;
                    row["产品代码"] = stock.SpuCode ?? string.Empty;
                    row["产品名称"] = stock.SpuName ?? string.Empty;
                    row["SPH"] = stock.SpecAttributes?.Sph?.ToString() ?? string.Empty;
                    row["CYL"] = stock.SpecAttributes?.Cyl?.ToString() ?? string.Empty;
                    row["期初库存"] = (int)openingMap.GetValueOrDefault(skuKey, 0d);
                    row["期末库存"] = (int)endingMap.GetValueOrDefault(skuKey, 0d);

                    foreach (DictionaryItem item in enterItems)
                    {
                        row[item.Label] = QtyOf(enterQtyMaps, item.Value, skuKey);
                    }

                    foreach (DictionaryItem item in customerItems)
                    {
                        row[item.Label] = QtyOf(customerQtyMaps, item.Value, skuKey);
                    }

                    foreach (DictionaryItem item in leaveItems)
                    {
                        row[item.Label] = QtyOf(leaveQtyMaps, item.Value, skuKey);
                    }

                    table.Rows.Add(row);
                }
            }
            else
            {
                List<SemiKey> semiKeys =
                [
                    .. warehouseStocks
                        .Select(x => new SemiKey(
                            x.SupplierCode ?? string.Empty,
                            x.SupplierOldCode ?? string.Empty,
                            x.SpuId,
                            x.SpuCode ?? string.Empty,
                            x.SpuName ?? string.Empty,
                            x.SpecAttributes?.Diameter ?? 0,
                            x.SpecAttributes?.Base ?? 0,
                            x.SpecAttributes?.Add ?? 0
                        ))
                        .Distinct()
                        .OrderBy(x => x.SpuCode, StringComparer.Ordinal)
                        .ThenBy(x => x.Base)
                        .ThenBy(x => x.Add)
                        .ThenBy(x => x.Diameter),
                ];

                foreach (SemiKey key in semiKeys)
                {
                    DataRow row = table.NewRow();
                    row["供应商代码"] = key.SupplierCode;
                    row["供应商旧代码"] = key.SupplierOldCode;
                    row["产品代码"] = key.SpuCode;
                    row["产品名称"] = key.SpuName;
                    row["Diameter"] = key.Diameter;
                    row["Base"] = key.Base;
                    row["Add"] = key.Add;

                    foreach (string eyeType in EyeTypeCodes)
                    {
                        long? skuId = warehouseStocks
                            .Where(x =>
                                Nullable.Equals(x.SpuId, key.SpuId)
                                && string.Equals(
                                    x.SpecAttributes?.EyeType,
                                    eyeType,
                                    StringComparison.Ordinal
                                )
                                && (x.SpecAttributes?.Diameter ?? 0) == key.Diameter
                                && (x.SpecAttributes?.Base ?? 0) == key.Base
                                && (x.SpecAttributes?.Add ?? 0) == key.Add
                            )
                            .Select(x => x.SkuId)
                            .FirstOrDefault();

                        (long? SkuId, long? WarehouseId) skuKey = (skuId, warehouseId);
                        row["期初库存" + eyeType] = (int)openingMap.GetValueOrDefault(skuKey, 0d);
                        row["期末库存" + eyeType] = (int)endingMap.GetValueOrDefault(skuKey, 0d);

                        foreach (DictionaryItem item in enterItems)
                        {
                            row[item.Label + eyeType] = QtyOf(enterQtyMaps, item.Value, skuKey);
                        }

                        foreach (DictionaryItem item in customerItems)
                        {
                            row[item.Label + eyeType] = QtyOf(customerQtyMaps, item.Value, skuKey);
                        }

                        foreach (DictionaryItem item in leaveItems)
                        {
                            row[item.Label + eyeType] = QtyOf(leaveQtyMaps, item.Value, skuKey);
                        }
                    }

                    table.Rows.Add(row);
                }
            }

            sheets.Add(new SpuStockActionLogStatisticsExportSheet { Name = sheetName, Table = table });
        }

        return sheets;
    }

    /// <summary>
    /// 查询一个字典值对应的 SKU 数量。
    /// </summary>
    private async Task<Dictionary<(long? SkuId, long? WarehouseId), double>> LoadQtyMapAsync(
        ExportSpuStockActionLogStatisticsDetailQuery query,
        string type,
        CancellationToken cancellationToken
    )
    {
        var skuQuery = new GetSpuStockActionLogStatisticsSkuInfosQuery(
            query.ProductType,
            type,
            query.SpuId,
            query.WarehouseId,
            query.FinishedTimeStart,
            query.FinishedTimeEnd
        );
        List<SkuInfoDto> skuInfos = await _detailService.GetSkuInfosAsync(skuQuery, cancellationToken);
        Dictionary<(long? SkuId, long? WarehouseId), double> result = [];
        foreach (SkuInfoDto sku in skuInfos)
        {
            result[(sku.SkuId, sku.WarehouseId)] = sku.Qty;
        }

        return result;
    }

    /// <summary>
    /// 构造导出列顺序。
    /// </summary>
    private static List<string> BuildHeaders(
        bool isEndProduct,
        List<DictionaryItem> enterItems,
        List<DictionaryItem> customerItems,
        List<DictionaryItem> leaveItems
    )
    {
        List<string> headers = [];
        foreach (string header in isEndProduct ? EndProductFixedHeaders : SemiProductFixedHeaders)
        {
            AddHeader(headers, header);
        }

        if (isEndProduct)
        {
            foreach (DictionaryItem item in enterItems)
            {
                AddHeader(headers, item.Label);
            }

            foreach (DictionaryItem item in customerItems)
            {
                AddHeader(headers, item.Label);
            }

            foreach (DictionaryItem item in leaveItems)
            {
                AddHeader(headers, item.Label);
            }

            return headers;
        }

        foreach (string eyeType in EyeTypeCodes)
        {
            AddHeader(headers, "期初库存" + eyeType);
            AddHeader(headers, "期末库存" + eyeType);

            foreach (DictionaryItem item in enterItems)
            {
                AddHeader(headers, item.Label + eyeType);
            }

            foreach (DictionaryItem item in customerItems)
            {
                AddHeader(headers, item.Label + eyeType);
            }

            foreach (DictionaryItem item in leaveItems)
            {
                AddHeader(headers, item.Label + eyeType);
            }
        }

        return headers;
    }

    private static void AddHeader(List<string> headers, string header)
    {
        if (!headers.Contains(header, StringComparer.Ordinal))
        {
            headers.Add(header);
        }
    }

    private static double QtyOf(
        Dictionary<string, Dictionary<(long? SkuId, long? WarehouseId), double>> qtyMaps,
        string value,
        (long? SkuId, long? WarehouseId) skuKey
    )
    {
        return qtyMaps.TryGetValue(value, out Dictionary<(long? SkuId, long? WarehouseId), double>? map)
            ? map.GetValueOrDefault(skuKey, 0d)
            : 0d;
    }

    /// <summary>
    /// 半成品导出分组。
    /// </summary>
    private sealed record SemiKey(
        string SupplierCode,
        string SupplierOldCode,
        long? SpuId,
        string SpuCode,
        string SpuName,
        int Diameter,
        int Base,
        int Add
    );
}
