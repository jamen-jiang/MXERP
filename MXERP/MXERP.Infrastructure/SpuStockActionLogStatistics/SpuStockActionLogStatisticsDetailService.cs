using Microsoft.EntityFrameworkCore;
using MXERP.Application.Common.Dtos;
using MXERP.Application.SpuStockActionLogStatistics.Queries;
using MXERP.Application.Views;
using MXERP.Domain.Common.ValueObjects;
using MXERP.Domain.Companies;
using MXERP.Domain.Dictionaries;
using MXERP.Domain.Skus;
using MXERP.Domain.Spus;
using MXERP.Domain.SpuStockActionLogs;
using MXERP.Domain.SpuStocks;
using MXERP.Domain.StockActionLogs;
using MXERP.Domain.Stocks;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Warehouses;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.Domain.Repositories;
using Snow.EntityFrameworkCore;

namespace MXERP.Infrastructure.SpuStockActionLogStatistics;

/// <summary>
/// 出入库统计的 SKU 明细查询。
/// </summary>
internal sealed class SpuStockActionLogStatisticsDetailService
{
    private const string EndProductType = "EndProduct";
    private const string TypeEnter = "EnterStockOrder";
    private const string TypeLeave = "LeaveStockOrder";
    private const string StatTypeOpening = "Opening";
    private const string StatTypeEnding = "Ending";
    private const string DictEndProductCustomer = "EndProductStatisticsReportCustomerConfig";
    private const string DictSemiProductCustomer = "SemiProductStatisticsReportCustomerConfig";

    private readonly MXERPReadOnlyDbContext _context;


    public SpuStockActionLogStatisticsDetailService(MXERPReadOnlyDbContext dbContext)
    {
        _context = dbContext;
    }

    /// <summary>
    /// 按统计类型查询 SKU 明细。
    /// </summary>
    public async Task<List<SkuInfoDto>> GetSkuInfosAsync(
        GetSpuStockActionLogStatisticsSkuInfosQuery query,
        CancellationToken cancellationToken = default
    )
    {
        bool isOpening = string.Equals(query.Type, StatTypeOpening, StringComparison.Ordinal);
        bool isEnding = string.Equals(query.Type, StatTypeEnding, StringComparison.Ordinal);

        // 期初/期末: 当前库存 + 时间点之后的净变化
        if (isOpening || isEnding)
        {
            DateTime? date = isOpening ? query.FinishedTimeStart : query.FinishedTimeEnd;
            return await GetStockDetailTempAsync(
                query.ProductType,
                date,
                query.SpuId,
                query.WarehouseId,
                cancellationToken
            );
        }

        // 其它: 业务类型或客户代码
        List<string> customerCodes =
        [
            .. (
                await LoadDictItemsAsync(GetCustomerCategory(query.ProductType), cancellationToken)
            ).Select(x => x.Value),
        ];
        bool isCustomerCode =
            query.Type is not null && customerCodes.Contains(query.Type, StringComparer.Ordinal);

        return await GetSkuInfosByTypeAsync(
            query.ProductType,
            query.Type,
            isCustomerCode,
            customerCodes,
            query.FinishedTimeStart,
            query.FinishedTimeEnd,
            query.SpuId,
            query.WarehouseId,
            cancellationToken
        );
    }

    /// <summary>
    /// 钻取: 按业务类型 / 客户代码查询 SKU 明细
    /// </summary>
    private async Task<List<SkuInfoDto>> GetSkuInfosByTypeAsync(
        string productType,
        string? type,
        bool isCustomerCode,
        List<string> customerCodes,
        DateTime? finishedTimeStart,
        DateTime? finishedTimeEnd,
        long? spuId,
        long? warehouseId,
        CancellationToken cancellationToken
    )
    {
        // 与 Java 一致: 时间区间任一为空, 结果集为空
        if (finishedTimeStart is null || finishedTimeEnd is null)
        {
            return [];
        }

        DateTime start = finishedTimeStart.Value;
        DateTime end = finishedTimeEnd.Value;
        MXERPReadOnlyDbContext dbContext = _context;
        IQueryable<StockActionLogSummary> baseQuery = dbContext
            .StockActionLogSummary.AsNoTracking()
            .Where(x => x.StockActionLogView.ProductType == productType)
            .Where(x => x.StockActionLogView.FinishedTime >= start)
            .Where(x => x.StockActionLogView.FinishedTime <= end)
            .Where(x => spuId == null || x.StockActionLogView.SpuId == spuId.Value)
            .Where(x =>
                warehouseId == null || x.StockActionLogView.WarehouseId == warehouseId.Value
            );

        if (isCustomerCode)
        {
            baseQuery = baseQuery.Where(x =>
                x.Company != null
                && x.Company.Code == type
                && x.StockActionLogView.StockActionOrderType == TypeLeave
            );
        }
        else
        {
            baseQuery = baseQuery.Where(x => x.StockActionLogView.BusinessType == type);
            if (customerCodes.Count > 0)
            {
                // 对齐 Java: a.StockActionOrderType != 'LeaveStockOrder' OR co.Code NOT IN (客户代码)
                baseQuery = baseQuery.Where(x =>
                    x.StockActionLogView.StockActionOrderType != TypeLeave
                    || (
                        x.Company != null
                        && x.Company.Code != null
                        && !customerCodes.Contains(x.Company.Code)
                    )
                );
            }
        }

        var rows = await baseQuery
            .Select(x => new
            {
                SpuId = x.StockActionLogView.SpuId,
                SkuId = x.StockActionLogView.SkuId,
                WarehouseId = x.StockActionLogView.WarehouseId,
                SpuCode = x.SkuSummary == null || x.SkuSummary.Spu == null
                    ? null
                    : x.SkuSummary.Spu.Code,
                SpuName = x.SkuSummary == null || x.SkuSummary.Spu == null
                    ? null
                    : x.SkuSummary.Spu.Name,
                WarehouseCode = x.Warehouse == null ? null : x.Warehouse.Code,
                WarehouseName = x.Warehouse == null ? null : x.Warehouse.Name,
                Qty = x.StockActionLogView.Qty,
                SpecAttributes = x.StockActionLogView.SpecAttributes,
            })
            .ToListAsync(cancellationToken);

        return
        [
            .. rows.GroupBy(x => new
                {
                    x.SpuId,
                    x.SkuId,
                    x.WarehouseId,
                    x.SpuCode,
                    x.SpuName,
                    x.WarehouseCode,
                    x.WarehouseName,
                    x.SpecAttributes,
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
                    SpecAttributes = SpecAttributesDto.From(g.First().SpecAttributes),
                    Qty = g.Sum(x => x.Qty ?? 0d),
                }),
        ];
    }

    /// <summary>
    /// 钻取: SKU 级期初/期末净变化
    /// </summary>
    private async Task<List<SkuChangeRow>> GetOpeningEndingSkuInfoListAsync(
        string productType,
        DateTime? date,
        long? spuId,
        long? warehouseId,
        CancellationToken cancellationToken
    )
    {
        // 与 Java 一致: FinishedTime >= NULL 结果集为空
        if (date is null)
        {
            return [];
        }

        DateTime target = date.Value;
        MXERPReadOnlyDbContext dbContext = _context;
        IQueryable<StockActionLogView> logs = dbContext.Set<StockActionLogView>();

        var rows = await (
            from a in logs
            where a.ProductType == productType
            where a.FinishedTime >= target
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
                    x.StockActionOrderType == TypeEnter ? -(x.Qty ?? 0d)
                    : x.StockActionOrderType == TypeLeave ? (x.Qty ?? 0d)
                    : 0d
                ),
            }
        ).ToListAsync(cancellationToken);

        return [.. rows.Select(x => new SkuChangeRow(x.SpuId, x.SkuId, x.WarehouseId, x.Qty))];
    }

    /// <summary>
    /// SKU 当前库存列表(Sku INNER JOIN SpuStockView, LEFT JOIN Stock/Supplier/Warehouse)
    /// </summary>
    public async Task<List<SkuInfoDto>> GetSkuStockListAsync(
        string productType,
        long? spuId,
        long? warehouseId,
        List<string>? uniqueValues,
        CancellationToken cancellationToken
    )
    {
        MXERPReadOnlyDbContext dbContext = _context;
        IQueryable<Sku> skus = _context.Set<Sku>();
        IQueryable<Spu> spus = _context.Set<Spu>();
        IQueryable<Supplier> suppliers = _context.Set<Supplier>();
        IQueryable<Warehouse> warehouses = _context.Set<Warehouse>();
        IQueryable<SpuStockView> spuStocks = dbContext.Set<SpuStockView>();
        IQueryable<Stock> stocks = _context.Set<Stock>();

        var rows = await (
            from sku in skus
            join ssv in spuStocks on sku.SpuId equals ssv.SpuId
            join spu in spus on sku.SpuId equals spu.Id
            join sup in suppliers on spu.SupplierId equals sup.Id into supplierJoin
            from sup in supplierJoin.DefaultIfEmpty()
            join wh in warehouses on ssv.WarehouseId equals wh.Id into warehouseJoin
            from wh in warehouseJoin.DefaultIfEmpty()
            join sk in stocks
                on new { SkuId = sku.Id, ssv.WarehouseId } equals new { sk.SkuId, sk.WarehouseId }
                into stockJoin
            from sk in stockJoin.DefaultIfEmpty()
            where sku.ProductType == productType
            where spuId == null || sku.SpuId == spuId.Value
            where warehouseId == null || ssv.WarehouseId == warehouseId.Value
            group new { sk } by new
            {
                sku.SpuId,
                SkuId = sku.Id,
                SupplierId = spu.SupplierId,
                ssv.WarehouseId,
                SpuCode = spu.Code,
                SpuName = spu.Name,
                SpuIsDisabled = spu.IsDisabled,
                SupplierCode = sup == null ? null : sup.Code,
                SupplierOldCode = sup == null ? null : sup.OldCode,
                SupplierName = sup == null ? null : sup.Name,
                WarehouseCode = wh == null ? null : wh.Code,
                WarehouseName = wh == null ? null : wh.Name,
            } into g
            select new
            {
                g.Key.SpuId,
                g.Key.SkuId,
                g.Key.SupplierId,
                g.Key.WarehouseId,
                g.Key.SpuCode,
                g.Key.SpuName,
                g.Key.SpuIsDisabled,
                g.Key.SupplierCode,
                g.Key.SupplierOldCode,
                g.Key.SupplierName,
                g.Key.WarehouseCode,
                g.Key.WarehouseName,
                Qty = g.Sum(x => x.sk == null ? 0d : (x.sk.Qty)),
            }
        ).ToListAsync(cancellationToken);

        // SpecAttributes 是 JSON 列, 不能进 GROUP BY, 单独按 SkuId 回填
        List<long> skuIds = [.. rows.Select(x => x.SkuId).Distinct()];
        Dictionary<long, SpecAttributeVO?> attributes =
            skuIds.Count == 0
                ? []
                : await _context
                    .Set<Sku>()
                    .Where(x => skuIds.Contains(x.Id))
                    .Select(x => new { x.Id, x.SpecAttributes })
                    .ToDictionaryAsync(x => x.Id, x => x.SpecAttributes, cancellationToken);

        HashSet<string>? uniqueSet = uniqueValues is { Count: > 0 } ? [.. uniqueValues] : null;

        List<SkuInfoDto> result = [];
        foreach (var row in rows)
        {
            string uniqueKey = row.SpuId.ToString() + "|" + row.WarehouseId.ToString();
            if (uniqueSet is not null && !uniqueSet.Contains(uniqueKey))
            {
                continue;
            }

            result.Add(
                new SkuInfoDto
                {
                    Id = row.SkuId,
                    SkuId = row.SkuId,
                    SpuId = row.SpuId,
                    SpuCode = row.SpuCode,
                    SpuName = row.SpuName,
                    SupplierId = row.SupplierId,
                    SupplierCode = row.SupplierCode,
                    SupplierOldCode =
                        row.SpuIsDisabled && !string.IsNullOrEmpty(row.SupplierOldCode)
                            ? "停订-" + row.SupplierOldCode
                            : row.SupplierOldCode,
                    SupplierName = row.SupplierName,
                    WarehouseId = row.WarehouseId,
                    WarehouseCode = row.WarehouseCode,
                    WarehouseName = row.WarehouseName,
                    SpecAttributes = SpecAttributesDto.From(
                        attributes.GetValueOrDefault(row.SkuId)
                    ),
                    Qty = row.Qty,
                }
            );
        }

        return result;
    }

    /// <summary>
    /// 库存口径的 SKU 明细: 当前库存 + 某时间点之后的净变化
    /// </summary>
    private async Task<List<SkuInfoDto>> GetStockDetailTempAsync(
        string productType,
        DateTime? date,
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

        List<SkuInfoDto> stocks = await GetSkuStockListAsync(
            productType,
            spuId,
            warehouseId,
            null,
            cancellationToken
        );
        foreach (SkuInfoDto stock in stocks)
        {
            stock.Qty += changeMap.GetValueOrDefault(
                (stock.SpuId, stock.SkuId, stock.WarehouseId),
                0d
            );
        }

        return stocks;
    }

    /// <summary>
    /// 期初/期末映射: key=(skuId, warehouseId), value=当前库存 + 净变化
    /// </summary>
    public async Task<
        Dictionary<(long? SkuId, long? WarehouseId), double>
    > BuildOpeningEndingMapAsync(
        List<SkuInfoDto> stocks,
        string productType,
        DateTime? date,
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
                + changeMap.GetValueOrDefault((stock.SpuId, stock.SkuId, stock.WarehouseId), 0d);
        }

        return result;
    }

    /// <summary>
    /// 加载字典项(按分类)
    /// </summary>
    public async Task<List<DictionaryItem>> LoadDictItemsAsync(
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

        return [.. dictionary.DictionaryItems.OrderBy(x => x.Sort).ThenBy(x => x.Id)];
    }

    // ==================== 导出行组装 ====================

    /// <summary>
    /// 客户代码字典分类: 成品/半成品各一套
    /// </summary>
    public static string GetCustomerCategory(string productType)
    {
        return string.Equals(productType, EndProductType, StringComparison.Ordinal)
            ? DictEndProductCustomer
            : DictSemiProductCustomer;
    }

    // ==================== 内部类型 ====================

    /// <summary>
    /// SKU 净变化行
    /// </summary>
    private sealed record SkuChangeRow(long? SpuId, long? SkuId, long? WarehouseId, double Qty);
}
