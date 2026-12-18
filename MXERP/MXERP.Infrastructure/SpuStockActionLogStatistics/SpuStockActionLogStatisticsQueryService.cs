using System.Data;
using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Common.Dtos;
using MXERP.Application.SpuStockActionLogStatistics.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Common.ValueObjects;
using MXERP.Domain.Dictionaries;
using MXERP.Domain.Skus;
using MXERP.Domain.Spus;
using MXERP.Domain.SpuStocks;
using MXERP.Domain.Stocks;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Warehouses;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Infrastructure.SpuStockActionLogStatistics;

/// <summary>
/// 出入库统计查询服务，包含汇总、SKU 明细和导出。
/// </summary>
[ScopedService]
public sealed class SpuStockActionLogStatisticsQueryService
    : ISpuStockActionLogStatisticsQueryService
{
    private const string StatTypeOpening = "Opening";
    private const string StatTypeEnding = "Ending";
    private const string DictEnterBusinessType = "EnterStockBusinessType";
    private const string DictLeaveBusinessType = "LeaveStockBusinessType";
    private const string DictEndProductCustomer = "EndProductStatisticsReportCustomerConfig";
    private const string DictSemiProductCustomer = "SemiProductStatisticsReportCustomerConfig";

    private static readonly string[] EyeTypeCodes = Enum.GetValues<EyeTypeEnum>()
        .Select(x => x.ToString())
        .ToArray();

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

    private readonly MXERPReadOnlyDbContext _context;

    public SpuStockActionLogStatisticsQueryService(MXERPReadOnlyDbContext dbContext)
    {
        _context = dbContext;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SpuStockActionLogStatisticsDto>> GetPageAsync(
        GetPageSpuStockActionLogStatisticsQuery query,
        CancellationToken cancellationToken = default
    )
    {
        if (query.FinishedTimeStart is null || query.FinishedTimeEnd is null)
        {
            throw new UserFriendlyException("开始时间和结束时间不能为空!");
        }

        var spuStockSummaryQuery = _context.SpuStockSummary.Where(x =>
            x.SpuStockView.ProductType == query.ProductType
        );
        // 1. 主数据: 对齐 Java 的 ORDER BY spu.Code, wh.Code
        var stocks = await spuStockSummaryQuery
            .OrderBy(x => x.SpuStockView.SpuId)
            .ThenBy(x => x.SpuStockView.WarehouseId)
            .Select(s => new
            {
                SpuId = s.SpuStockView.SpuId,
                SpuCode = s.SpuSummary.Spu.Code,
                SpuName = s.SpuSummary.Spu.Name,
                IsDisabled = s.SpuSummary.Spu.IsDisabled,
                SupplierCode = s.SpuSummary.Supplier.Code,
                SupplierOldCode = s.SpuSummary.Supplier.OldCode,
                WarehouseId = s.Warehouse.Id,
                WarehouseCode = s.Warehouse.Code,
                WarehouseName = s.Warehouse.Name,
                Qty = s.SpuStockView.Qty,
            })
            .PageBy(query.PageIndex, query.PageSize)
            .ToListAsync(cancellationToken);

        int totalCount = await spuStockSummaryQuery.CountAsync(cancellationToken);
        if (stocks.Count == 0)
        {
            return new PagedResultDto<SpuStockActionLogStatisticsDto>(totalCount, []);
        }

        var logs = await (
            from a in _context.SpuStockActionLogView
            from co in _context.CustomerGroup.Where(x => x.Id == a.CustomerGroupId).DefaultIfEmpty()
            where a.ProductType == query.ProductType
            where a.FinishedTime >= query.FinishedTimeStart
            where a.FinishedTime <= query.FinishedTimeEnd
            where query.SpuId == null || a.SpuId == query.SpuId.Value
            where query.WarehouseId == null || a.WarehouseId == query.WarehouseId.Value
            group a by new
            {
                a.StockActionOrderType,
                a.BusinessType,
                CompanyCode = co == null ? null : co.Code,
                a.SpuId,
                a.WarehouseId,
            } into g
            select new
            {
                g.Key.StockActionOrderType,
                g.Key.BusinessType,
                g.Key.CompanyCode,
                g.Key.SpuId,
                g.Key.WarehouseId,
                Qty = g.Sum(x => x.Qty ?? 0),
            }
        ).ToListAsync(cancellationToken);

        Dictionary<(long? SpuId, long? WarehouseId), double> openingMap =
            await GetOpeningEndingMapAsync(
                query.ProductType,
                query.FinishedTimeStart.Value,
                query.SpuId,
                query.WarehouseId,
                cancellationToken
            );
        Dictionary<(long? SpuId, long? WarehouseId), double> endingMap =
            await GetOpeningEndingMapAsync(
                query.ProductType,
                query.FinishedTimeEnd.Value,
                query.SpuId,
                query.WarehouseId,
                cancellationToken
            );

        List<DictionaryItem> enterItems = await LoadDictItemsAsync(
            DictEnterBusinessType,
            cancellationToken
        );
        List<DictionaryItem> leaveItems = await LoadDictItemsAsync(
            DictLeaveBusinessType,
            cancellationToken
        );
        List<DictionaryItem> customerItems = await LoadDictItemsAsync(
            GetCustomerCategory(query.ProductType),
            cancellationToken
        );
        List<string> customerValues = [.. customerItems.Select(x => x.Value)];

        var records = new List<SpuStockActionLogStatisticsDto>(stocks.Count);
        foreach (var stock in stocks)
        {
            var row = new SpuStockActionLogStatisticsDto()
            {
                SpuId = stock.SpuId,
                SpuCode = stock.SpuCode,
                SpuName = stock.SpuName,
                SupplierCode = stock.SupplierCode,
                SupplierOldCode =
                    stock.IsDisabled && !string.IsNullOrEmpty(stock.SupplierOldCode)
                        ? "停订-" + stock.SupplierOldCode
                        : stock.SupplierOldCode,
                WarehouseId = stock.WarehouseId,
                WarehouseCode = stock.WarehouseCode,
                WarehouseName = stock.WarehouseName,
            };

            int currentQty = (int)stock.Qty;
            row.Opening =
                currentQty + (int)openingMap.GetValueOrDefault((stock.SpuId, stock.WarehouseId), 0);
            row.Ending =
                currentQty + (int)endingMap.GetValueOrDefault((stock.SpuId, stock.WarehouseId), 0);

            var rowLogs = logs.Where(x =>
                x.SpuId == stock.SpuId && x.WarehouseId == stock.WarehouseId
            );

            foreach (DictionaryItem item in enterItems)
            {
                row.Dynamics[item.Value] = rowLogs
                    .Where(x =>
                        string.Equals(
                            x.StockActionOrderType,
                            nameof(BusinessOrderTypeEnum.EnterStockOrder),
                            StringComparison.Ordinal
                        ) && string.Equals(item.Value, x.BusinessType, StringComparison.Ordinal)
                    )
                    .Sum(x => (int)x.Qty);
            }

            foreach (DictionaryItem item in customerItems)
            {
                row.Dynamics[item.Value] = rowLogs
                    .Where(x =>
                        string.Equals(
                            x.StockActionOrderType,
                            nameof(BusinessOrderTypeEnum.LeaveStockOrder),
                            StringComparison.Ordinal
                        ) && string.Equals(item.Value, x.CompanyCode, StringComparison.Ordinal)
                    )
                    .Sum(x => (int)x.Qty);
            }

            foreach (DictionaryItem item in leaveItems)
            {
                row.Dynamics[item.Value] = rowLogs
                    .Where(x =>
                        string.Equals(
                            x.StockActionOrderType,
                            nameof(BusinessOrderTypeEnum.LeaveStockOrder),
                            StringComparison.Ordinal
                        )
                        && !customerValues.Contains(
                            x.CompanyCode ?? string.Empty,
                            StringComparer.Ordinal
                        )
                        && string.Equals(item.Value, x.BusinessType, StringComparison.Ordinal)
                    )
                    .Sum(x => (int)x.Qty);
            }

            records.Add(row);
        }

        return new PagedResultDto<SpuStockActionLogStatisticsDto>(totalCount, records);
    }

    /// <summary>
    /// 按统计类型查询 SKU 明细。
    /// </summary>
    public async Task<List<SkuInfoDto>> GetSkuInfosAsync(
        GetSpuStockActionLogStatisticsSkuInfosQuery query,
        CancellationToken cancellationToken = default
    )
    {
        if (query.FinishedTimeStart is null || query.FinishedTimeEnd is null)
        {
            throw new UserFriendlyException("开始时间和结束时间不能为空!");
        }

        bool isOpening = string.Equals(query.Type, StatTypeOpening, StringComparison.Ordinal);
        bool isEnding = string.Equals(query.Type, StatTypeEnding, StringComparison.Ordinal);

        // 期初/期末: 当前库存 + 时间点之后的净变化
        if (isOpening || isEnding)
        {
            DateTime date = isOpening ? query.FinishedTimeStart.Value : query.FinishedTimeEnd.Value;
            return await GetStockDetailTempAsync(
                query.ProductType,
                date,
                query.SpuId,
                query.WarehouseId,
                cancellationToken
            );
        }

        // 其它: 业务类型或客户代码
        List<string> customerCodes = (
            await LoadDictItemsAsync(GetCustomerCategory(query.ProductType), cancellationToken)
        )
            .Select(x => x.Value)
            .ToList();

        bool isCustomerCode =
            query.Type is not null && customerCodes.Contains(query.Type, StringComparer.Ordinal);

        IQueryable<StockActionLogSummary> baseQuery = _context
            .StockActionLogSummary.Where(x => x.StockActionLogView.ProductType == query.ProductType)
            .Where(x => x.StockActionLogView.FinishedTime >= query.FinishedTimeStart)
            .Where(x => x.StockActionLogView.FinishedTime <= query.FinishedTimeEnd)
            .Where(x => query.SpuId == null || x.StockActionLogView.SpuId == query.SpuId.Value)
            .Where(x =>
                query.WarehouseId == null
                || x.StockActionLogView.WarehouseId == query.WarehouseId.Value
            );

        if (isCustomerCode)
        {
            baseQuery = baseQuery.Where(x =>
                x.CustomerGroup != null
                && x.CustomerGroup.Code == query.Type
                && x.StockActionLogView.StockActionOrderType
                    == nameof(BusinessOrderTypeEnum.LeaveStockOrder)
            );
        }
        else
        {
            baseQuery = baseQuery.Where(x => x.StockActionLogView.BusinessType == query.Type);
            if (customerCodes.Count > 0)
            {
                // 对齐 Java: a.StockActionOrderType != 'LeaveStockOrder' OR co.Code NOT IN (客户代码)
                baseQuery = baseQuery.Where(x =>
                    x.StockActionLogView.StockActionOrderType
                        != nameof(BusinessOrderTypeEnum.LeaveStockOrder)
                    || (
                        x.CustomerGroup != null
                        && x.CustomerGroup.Code != null
                        && !customerCodes.Contains(x.CustomerGroup.Code)
                    )
                );
            }
        }

        var rows = await baseQuery
            .GroupBy(x => new
            {
                x.StockActionLogView.SpuId,
                x.StockActionLogView.SkuId,
                SpuCode = x.SkuSummary.Spu.Code,
                SpuName = x.SkuSummary.Spu.Name,
                x.StockActionLogView.WarehouseId,
                WarehouseCode = x.Warehouse.Code,
                WarehouseName = x.Warehouse.Name,
            })
            .Select(g => new SkuInfoDto
            {
                SpuId = g.Key.SpuId,
                SkuId = g.Key.SkuId,
                WarehouseId = g.Key.WarehouseId,
                SpuCode = g.Key.SpuCode,
                SpuName = g.Key.SpuName,
                WarehouseCode = g.Key.WarehouseCode,
                WarehouseName = g.Key.WarehouseName,
                SpecAttributes = SpecAttributesDto.From(
                    g.First().StockActionLogView.SpecAttributes
                ),
                Qty = g.Sum(x => x.StockActionLogView.Qty ?? 0),
            })
            .ToListAsync(cancellationToken);

        return rows;
    }

    /// <summary>
    /// 按仓库生成成品或半成品明细 Sheet。
    /// </summary>
    public async Task<List<SpuStockActionLogStatisticsExportSheet>> GetDetailSheetsAsync(
        ExportSpuStockActionLogStatisticsDetailQuery query,
        CancellationToken cancellationToken = default
    )
    {
        if (query.FinishedTimeStart is null || query.FinishedTimeEnd is null)
        {
            throw new UserFriendlyException("开始时间和结束时间不能为空!");
        }

        var stocks = await _context
            .StockSummary.Where(x => x.Stock.ProductType == query.ProductType)
            .WhereIf(query.SpuId.HasValue, x => x.Stock.SpuId == query.SpuId)
            .WhereIf(query.WarehouseId.HasValue, x => x.Stock.WarehouseId == query.WarehouseId)
            .ProjectToType<SkuInfoDto>()
            .ToListAsync(cancellationToken);

        if (stocks.Count == 0)
        {
            return [];
        }

        List<DictionaryItem> enterItems = await LoadDictItemsAsync(
            DictEnterBusinessType,
            cancellationToken
        );
        List<DictionaryItem> leaveItems = await LoadDictItemsAsync(
            DictLeaveBusinessType,
            cancellationToken
        );
        List<DictionaryItem> customerItems = await LoadDictItemsAsync(
            GetCustomerCategory(query.ProductType),
            cancellationToken
        );

        Dictionary<string, Dictionary<(long? SkuId, long? WarehouseId), double>> enterQtyMaps = [];
        foreach (DictionaryItem item in enterItems)
        {
            enterQtyMaps[item.Value] = await LoadQtyMapAsync(query, item.Value, cancellationToken);
        }

        Dictionary<string, Dictionary<(long? SkuId, long? WarehouseId), double>> customerQtyMaps =
        [];
        foreach (DictionaryItem item in customerItems)
        {
            customerQtyMaps[item.Value] = await LoadQtyMapAsync(
                query,
                item.Value,
                cancellationToken
            );
        }

        Dictionary<string, Dictionary<(long? SkuId, long? WarehouseId), double>> leaveQtyMaps = [];
        foreach (DictionaryItem item in leaveItems)
        {
            leaveQtyMaps[item.Value] = await LoadQtyMapAsync(query, item.Value, cancellationToken);
        }

        Dictionary<(long? SkuId, long? WarehouseId), double> openingMap =
            await BuildOpeningEndingMapAsync(
                stocks,
                query.ProductType,
                query.FinishedTimeStart.Value,
                query.SpuId,
                query.WarehouseId,
                cancellationToken
            );
        Dictionary<(long? SkuId, long? WarehouseId), double> endingMap =
            await BuildOpeningEndingMapAsync(
                stocks,
                query.ProductType,
                query.FinishedTimeEnd.Value,
                query.SpuId,
                query.WarehouseId,
                cancellationToken
            );

        bool isEndProduct = string.Equals(
            query.ProductType,
            nameof(ProductTypeEnum.EndProduct),
            StringComparison.Ordinal
        );
        List<string> headers = BuildHeaders(isEndProduct, enterItems, customerItems, leaveItems);
        List<SpuStockActionLogStatisticsExportSheet> sheets = [];

        foreach (
            IGrouping<long?, SkuInfoDto> group in stocks
                .GroupBy(x => x.WarehouseId)
                .OrderBy(x => x.Key ?? 0)
        )
        {
            long warehouseId = group.Key ?? 0;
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
                    row["期初库存"] = (int)openingMap.GetValueOrDefault(skuKey, 0);
                    row["期末库存"] = (int)endingMap.GetValueOrDefault(skuKey, 0);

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
                var semiKeys = warehouseStocks
                    .Select(x => new
                    {
                        SupplierCode = x.SupplierCode,
                        SupplierOldCode = x.SupplierOldCode,
                        x.SpuId,
                        SpuCode = x.SpuCode,
                        SpuName = x.SpuName,
                        Diameter = x.SpecAttributes?.Diameter ?? 0,
                        Base = x.SpecAttributes?.Base ?? 0,
                        Add = x.SpecAttributes?.Add ?? 0,
                    })
                    .Distinct()
                    .OrderBy(x => x.SpuCode, StringComparer.Ordinal)
                    .ThenBy(x => x.Base)
                    .ThenBy(x => x.Add)
                    .ThenBy(x => x.Diameter)
                    .ToList();

                foreach (var key in semiKeys)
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
                        row["期初库存" + eyeType] = (int)openingMap.GetValueOrDefault(skuKey, 0);
                        row["期末库存" + eyeType] = (int)endingMap.GetValueOrDefault(skuKey, 0);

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

            sheets.Add(
                new SpuStockActionLogStatisticsExportSheet { Name = sheetName, Table = table }
            );
        }

        return sheets;
    }

    /// <summary>
    /// 期初/期末(Spu + 仓库粒度): 某时间点之后的净变化
    /// </summary>
    private async Task<
        Dictionary<(long? SpuId, long? WarehouseId), double>
    > GetOpeningEndingMapAsync(
        string productType,
        DateTime date,
        long? spuId,
        long? warehouseId,
        CancellationToken cancellationToken
    )
    {
        var rows = await (
            from a in _context.SpuStockActionLogView
            where a.ProductType == productType
            where a.FinishedTime >= date
            where spuId == null || a.SpuId == spuId.Value
            where warehouseId == null || a.WarehouseId == warehouseId.Value
            group a by new { a.SpuId, a.WarehouseId } into g
            select new
            {
                g.Key.SpuId,
                g.Key.WarehouseId,
                Qty = g.Sum(x =>
                    x.StockActionOrderType == nameof(BusinessOrderTypeEnum.EnterStockOrder)
                        ? -(x.Qty ?? 0)
                    : x.StockActionOrderType == nameof(BusinessOrderTypeEnum.LeaveStockOrder)
                        ? (x.Qty ?? 0)
                    : 0
                ),
            }
        ).ToListAsync(cancellationToken);

        Dictionary<(long? SpuId, long? WarehouseId), double> result = [];
        foreach (var row in rows)
        {
            // Java 的 Collectors.toMap 遇到重复键取前者
            result.TryAdd((row.SpuId, row.WarehouseId), row.Qty);
        }

        return result;
    }

    /// <summary>
    /// 钻取: SKU 级期初/期末净变化
    /// </summary>
    private async Task<List<SkuChangeRow>> GetOpeningEndingSkuInfoListAsync(
        string productType,
        DateTime date,
        long? spuId,
        long? warehouseId,
        CancellationToken cancellationToken
    )
    {
        var rows = await (
            from a in _context.StockActionLogView
            where a.ProductType == productType
            where a.FinishedTime >= date
            where spuId == null || a.SpuId == spuId.Value
            where warehouseId == null || a.WarehouseId == warehouseId.Value
            group a by new
            {
                a.SpuId,
                a.SkuId,
                a.WarehouseId,
            } into g
            select new
            {
                g.Key.SpuId,
                g.Key.SkuId,
                g.Key.WarehouseId,
                Qty = g.Sum(x =>
                    x.StockActionOrderType == nameof(BusinessOrderTypeEnum.EnterStockOrder)
                        ? -(x.Qty ?? 0)
                    : x.StockActionOrderType == nameof(BusinessOrderTypeEnum.LeaveStockOrder)
                        ? (x.Qty ?? 0)
                    : 0
                ),
            }
        ).ToListAsync(cancellationToken);

        return [.. rows.Select(x => new SkuChangeRow(x.SpuId, x.SkuId, x.WarehouseId, x.Qty))];
    }

    /// <summary>
    /// 库存口径的 SKU 明细: 当前库存 + 某时间点之后的净变化
    /// </summary>
    private async Task<List<SkuInfoDto>> GetStockDetailTempAsync(
        string productType,
        DateTime date,
        long? spuId,
        long? warehouseId,
        CancellationToken cancellationToken
    )
    {
        List<SkuChangeRow> changes = await GetOpeningEndingSkuInfoListAsync(
            productType,
            date,
            spuId,
            warehouseId,
            cancellationToken
        );
        Dictionary<(long? SpuId, long? SkuId, long? WarehouseId), double> changeMap = [];
        foreach (SkuChangeRow change in changes)
        {
            // Java 的 Collectors.toMap 遇到重复键取前者
            changeMap.TryAdd((change.SpuId, change.SkuId, change.WarehouseId), change.Qty);
        }
        var stocks = await _context
            .StockSummary.Where(x => x.Stock.ProductType == productType)
            .WhereIf(spuId.HasValue, x => x.Stock.SpuId == spuId)
            .WhereIf(warehouseId.HasValue, x => x.Stock.WarehouseId == warehouseId)
            .ProjectToType<SkuInfoDto>()
            .ToListAsync(cancellationToken);
        foreach (SkuInfoDto stock in stocks)
        {
            stock.Qty += changeMap.GetValueOrDefault(
                (stock.SpuId, stock.SkuId, stock.WarehouseId),
                0
            );
        }

        return stocks;
    }

    /// <summary>
    /// 期初/期末映射: key=(skuId, warehouseId), value=当前库存 + 净变化
    /// </summary>
    private async Task<
        Dictionary<(long? SkuId, long? WarehouseId), double>
    > BuildOpeningEndingMapAsync(
        List<SkuInfoDto> stocks,
        string productType,
        DateTime date,
        long? spuId,
        long? warehouseId,
        CancellationToken cancellationToken
    )
    {
        List<SkuChangeRow> changes = await GetOpeningEndingSkuInfoListAsync(
            productType,
            date,
            spuId,
            warehouseId,
            cancellationToken
        );
        Dictionary<(long? SpuId, long? SkuId, long? WarehouseId), double> changeMap = [];
        foreach (SkuChangeRow change in changes)
        {
            changeMap.TryAdd((change.SpuId, change.SkuId, change.WarehouseId), change.Qty);
        }

        Dictionary<(long? SkuId, long? WarehouseId), double> result = [];
        foreach (SkuInfoDto stock in stocks)
        {
            result[(stock.SkuId, stock.WarehouseId)] =
                stock.Qty
                + changeMap.GetValueOrDefault((stock.SpuId, stock.SkuId, stock.WarehouseId), 0);
        }

        return result;
    }

    /// <summary>
    /// 加载字典项(按分类)
    /// </summary>
    private async Task<List<DictionaryItem>> LoadDictItemsAsync(
        string category,
        CancellationToken cancellationToken
    )
    {
        Dictionary? dictionary = await _context.Dictionary.FirstOrDefaultAsync(
            x => x.Category == category,
            cancellationToken
        );

        if (dictionary is null)
        {
            return [];
        }

        return dictionary.DictionaryItems.OrderBy(x => x.Sort).ThenBy(x => x.Id).ToList();
    }

    // ==================== 客户字典 ====================

    /// <summary>
    /// 客户代码字典分类: 成品/半成品各一套
    /// </summary>
    private static string GetCustomerCategory(string productType)
    {
        return string.Equals(
            productType,
            nameof(ProductTypeEnum.EndProduct),
            StringComparison.Ordinal
        )
            ? DictEndProductCustomer
            : DictSemiProductCustomer;
    }

    // ==================== 导出辅助 ====================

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
        List<SkuInfoDto> skuInfos = await GetSkuInfosAsync(skuQuery, cancellationToken);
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
        return qtyMaps.TryGetValue(
            value,
            out Dictionary<(long? SkuId, long? WarehouseId), double>? map
        )
            ? map.GetValueOrDefault(skuKey, 0)
            : 0;
    }

    // ==================== 内部类型 ====================

    /// <summary>
    /// SKU 净变化行
    /// </summary>
    private sealed record SkuChangeRow(long? SpuId, long? SkuId, long? WarehouseId, double Qty);
}
