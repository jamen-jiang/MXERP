using Microsoft.EntityFrameworkCore;
using MXERP.Application.Common.Dtos;
using MXERP.Application.EndProductStockActionLogStatistics.Queries;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Common.ValueObjects;
using MXERP.Domain.Dictionaries;
using MXERP.Domain.Spus;
using MXERP.Domain.StockActionLogs;
using MXERP.Domain.Stocks;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Warehouses;
using MXERP.Infrastructure.EFCore;

using Snow.EntityFrameworkCore;

namespace MXERP.Infrastructure.EndProductStockActionLogStatistics;

/// <summary>
/// 成品统计主数据、库存变化及 SKU 明细查询。
/// </summary>
internal sealed class EndProductStockActionLogStatisticsDetailService
{
    private const string EndProductType = "EndProduct";
    private const string TypeEnter = "EnterStockOrder";
    private const string TypeLeave = "LeaveStockOrder";
    private const string StatTypeStock = "Stock";

    private readonly MXERPReadOnlyDbContext _context;


    public EndProductStockActionLogStatisticsDetailService(MXERPReadOnlyDbContext dbContext)
    {
        _context = dbContext;
    }

    /// <summary>
    /// 获取成品出入库统计的 SKU 明细
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>SKU 明细列表</returns>
    public async Task<List<SkuInfoDto>> GetSkuInfosAsync(
        GetEndProductStockActionLogStatisticsSkuInfosQuery query,
        CancellationToken cancellationToken = default)
    {
        // 分支: 库存 = 当前库存 + 某时间点之后的净变化
        if (string.Equals(query.Type, StatTypeStock, StringComparison.Ordinal))
        {
            return await GetStockSkuInfosAsync(query.SpuId, query.DegreesType, query.FinishedTimeEnd, cancellationToken);
        }

        // 分支: 按业务类型查明细
        return await GetSkuInfosByBusinessTypeAsync(query, cancellationToken);
    }

    /// <summary>
    /// 加载成品主数据(按 (SpuId, 度数类型) 去重), 对应 Java 的 EndProductUnion 片段
    /// </summary>
    public async Task<List<EndProductRow>> LoadEndProductRowsAsync(long? spuId, CancellationToken cancellationToken)
    {
        IQueryable<Stock> stockQueryable = _context.Set<Stock>();
        IQueryable<Stock> filtered = stockQueryable.Where(x => x.ProductType == EndProductType);
        filtered = filtered.WhereIf(spuId is not null, x => x.SpuId == spuId.GetValueOrDefault());

        List<StockKey> stockKeys = await filtered
            .Select(x => new StockKey(x.SpuId, x.SpecAttributes, x.Qty))
            .ToListAsync(cancellationToken);

        if (stockKeys.Count == 0)
        {
            return [];
        }

        List<long> spuIds = [.. stockKeys.Select(x => x.SpuId).Distinct()];
        IQueryable<Spu> spuQueryable = _context.Set<Spu>();
        List<Spu> spus = await spuQueryable.Where(x => spuIds.Contains(x.Id)).ToListAsync(cancellationToken);
        Dictionary<long, Spu> spuById = spus.ToDictionary(x => x.Id);

        List<long> supplierIds = [.. spus.Select(x => x.SupplierId).Distinct()];
        Dictionary<long, Supplier> supplierById = [];
        if (supplierIds.Count > 0)
        {
            IQueryable<Supplier> supplierQueryable = _context.Set<Supplier>();
            List<Supplier> suppliers = await supplierQueryable.Where(x => supplierIds.Contains(x.Id)).ToListAsync(cancellationToken);
            supplierById = suppliers.ToDictionary(x => x.Id);
        }

        HashSet<string> seen = [];
        List<EndProductRow> rows = [];
        foreach (StockKey stockKey in stockKeys)
        {
            string degreesType = ResolveDegreesType(stockKey.SpecAttributes);
            if (!seen.Add(stockKey.SpuId + "_" + degreesType))
            {
                continue;
            }

            // Java 是 INNER JOIN Spu, 找不到产品直接丢弃
            if (!spuById.TryGetValue(stockKey.SpuId, out Spu? spu))
            {
                continue;
            }

            supplierById.TryGetValue(spu.SupplierId, out Supplier? supplier);
            rows.Add(new EndProductRow(
                stockKey.SpuId,
                spu.SupplierId,
                supplier?.Code,
                spu.Code,
                spu.Name,
                spu.Description,
                degreesType,
                null));
        }

        return rows;
    }

    /// <summary>
    /// 当前库存(按 成品Id + 度数类型 聚合), 对应 getCurrentStockList
    /// </summary>
    public async Task<Dictionary<string, double>> GetCurrentStockMapAsync(long? spuId, CancellationToken cancellationToken)
    {
        IQueryable<Stock> queryable = _context.Set<Stock>();
        queryable = queryable.Where(x => x.ProductType == EndProductType);
        queryable = queryable.WhereIf(spuId is not null, x => x.SpuId == spuId.GetValueOrDefault());

        List<StockKey> stockRows = await queryable
            .Select(x => new StockKey(x.SpuId, x.SpecAttributes, x.Qty))
            .ToListAsync(cancellationToken);

        Dictionary<string, double> result = [];
        foreach (StockKey row in stockRows)
        {
            string key = SpuKey(row.SpuId, ResolveDegreesType(row.SpecAttributes));
            result[key] = result.TryGetValue(key, out double sum) ? sum + row.Qty : row.Qty;
        }

        return result;
    }

    /// <summary>
    /// 某时间点之后的净变化(按 成品Id + 度数类型 聚合), 对应 getOpeningEndingList
    /// </summary>
    public async Task<Dictionary<string, double>> GetChangeMapAsync(long? spuId, DateTime? date, CancellationToken cancellationToken)
    {
        // 与 Java 保持一致: date 为空时 MyBatis 生成 "FinishedTime >= NULL", 结果集为空
        if (date is null)
        {
            return [];
        }

        MXERPReadOnlyDbContext dbContext = _context;
        IQueryable<StockActionLogView> logQueryable = dbContext.Set<StockActionLogView>()

            .Where(x => x.ProductType == EndProductType && x.FinishedTime >= date.Value);

        if (spuId is not null)
        {
            logQueryable = logQueryable.Where(x => x.SpuId == spuId.GetValueOrDefault());
        }

        List<LogRow> logs = await logQueryable
            .Select(x => new LogRow(x.SpuId, x.SkuId, x.WarehouseId, x.StockActionOrderType, x.BusinessType, x.DegreesType, x.SpecAttributes, x.Qty))
            .ToListAsync(cancellationToken);

        Dictionary<string, double> result = [];
        foreach (LogRow log in logs)
        {
            if (log.SpuId is null)
            {
                continue;
            }

            string key = SpuKey(log.SpuId.Value, log.DegreesType);
            double change = NetChange(log.StockActionOrderType, log.Qty);
            result[key] = result.TryGetValue(key, out double sum) ? sum + change : change;
        }

        return result;
    }

    /// <summary>
    /// 按 (成品代码, 类型, 业务类型, 度数类型) 分组汇总, 对应 getGroupList
    /// </summary>
    public async Task<List<GroupRow>> GetGroupListAsync(
        EndProductStockActionLogStatisticsRequest query,
        CancellationToken cancellationToken)
    {
        // 与 Java 保持一致: 时间区间任一为空时 SQL 比较恒为假, 结果集为空
        if (query.FinishedTimeStart is null || query.FinishedTimeEnd is null)
        {
            return [];
        }

        MXERPReadOnlyDbContext dbContext = _context;
        IQueryable<StockActionLogView> logQueryable = dbContext.Set<StockActionLogView>()

            .Where(x => x.ProductType == EndProductType
                && x.FinishedTime >= query.FinishedTimeStart.Value
                && x.FinishedTime <= query.FinishedTimeEnd.Value);

        logQueryable = logQueryable.WhereIf(query.SpuId is not null, x => x.SpuId == query.SpuId.GetValueOrDefault());
        logQueryable = logQueryable.WhereIf(!string.IsNullOrEmpty(query.DegreesType), x => x.DegreesType == query.DegreesType!);

        List<LogRow> logs = await logQueryable
            .Select(x => new LogRow(x.SpuId, x.SkuId, x.WarehouseId, x.StockActionOrderType, x.BusinessType, x.DegreesType, x.SpecAttributes, x.Qty))
            .ToListAsync(cancellationToken);

        if (logs.Count == 0)
        {
            return [];
        }

        // INNER JOIN Spu: 取产品代码, 产品已删除或不存在则整行丢弃
        List<long> spuIds = [.. logs.Where(x => x.SpuId is not null).Select(x => x.SpuId!.Value).Distinct()];
        IQueryable<Spu> spuQueryable = _context.Set<Spu>();
        List<Spu> spus = await spuQueryable.Where(x => spuIds.Contains(x.Id)).ToListAsync(cancellationToken);
        Dictionary<long, string> codeBySpuId = spus.ToDictionary(x => x.Id, x => x.Code);

        Dictionary<string, double> sumByKey = [];
        Dictionary<string, GroupRow> rowByKey = [];
        foreach (LogRow log in logs)
        {
            if (log.SpuId is null || !codeBySpuId.TryGetValue(log.SpuId.Value, out string? spuCode))
            {
                continue;
            }

            string key = spuCode + "|" + log.StockActionOrderType + "|" + log.BusinessType + "|" + log.DegreesType;
            double qty = log.Qty ?? 0;
            sumByKey[key] = sumByKey.TryGetValue(key, out double sum) ? sum + qty : qty;
            rowByKey[key] = new GroupRow(spuCode, log.StockActionOrderType, log.BusinessType, log.DegreesType, 0);
        }

        var result = new List<GroupRow>(sumByKey.Count);
        foreach (KeyValuePair<string, double> pair in sumByKey)
        {
            result.Add(rowByKey[pair.Key] with { Qty = pair.Value });
        }

        return result;
    }

    /// <summary>
    /// 加载字典项(按分类), 对应 dictionaryQueryMapper.getByCategory
    /// </summary>
    public async Task<List<DictItem>> LoadDictItemsAsync(string category, CancellationToken cancellationToken)
    {
        MXERPReadOnlyDbContext dbContext = _context;
        Dictionary? dictionary = await dbContext.Dictionary

            .FirstOrDefaultAsync(x => x.Category == category, cancellationToken);

        if (dictionary is null)
        {
            return [];
        }

        List<DictionaryItem> items = await dbContext.DictionaryItem

            .Where(x => x.DictionaryId == dictionary.Id)
            .OrderBy(x => x.Sort)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);

        return [.. items.Select(x => new DictItem(x.Value, x.Label))];
    }

    /// <summary>
    /// 库存口径的 SKU 明细: 当前库存 + 某时间点之后的净变化
    /// </summary>
    private async Task<List<SkuInfoDto>> GetStockSkuInfosAsync(
        long? spuId,
        string? degreesType,
        DateTime? date,
        CancellationToken cancellationToken)
    {
        if (spuId is null)
        {
            return [];
        }

        long targetSpuId = spuId.GetValueOrDefault();
        MXERPReadOnlyDbContext dbContext = _context;

        // 1. SKU 级净变化
        Dictionary<string, double> changeMap = [];
        if (date is not null)
        {
            IQueryable<StockActionLogView> changeQueryable = dbContext.Set<StockActionLogView>()

                .Where(x => x.ProductType == EndProductType
                    && x.SpuId == targetSpuId
                    && x.FinishedTime >= date.Value);

            if (!string.IsNullOrEmpty(degreesType))
            {
                changeQueryable = changeQueryable.Where(x => x.DegreesType == degreesType);
            }

            List<LogRow> changeRows = await changeQueryable
                .Select(x => new LogRow(x.SpuId, x.SkuId, x.WarehouseId, x.StockActionOrderType, x.BusinessType, x.DegreesType, x.SpecAttributes, x.Qty))
                .ToListAsync(cancellationToken);

            foreach (LogRow row in changeRows)
            {
                if (row.SkuId is null || row.WarehouseId is null)
                {
                    continue;
                }

                string key = SkuKey(targetSpuId, row.SkuId.Value, row.WarehouseId.Value);
                double change = NetChange(row.StockActionOrderType, row.Qty);
                // 与 Java 的 (a, b) -> a 一致: 重复键保留第一个
                if (!changeMap.ContainsKey(key))
                {
                    changeMap[key] = change;
                }
            }
        }

        // 2. SKU 当前库存
        IQueryable<Stock> stockQueryable = _context.Set<Stock>();
        List<StockKey> stockRows = await stockQueryable
            .Where(x => x.ProductType == EndProductType && x.SpuId == targetSpuId)
            .Select(x => new StockKey(x.SpuId, x.SpecAttributes, x.Qty, x.SkuId, x.WarehouseId))
            .ToListAsync(cancellationToken);

        // 3. 按 (SpuId, SkuId, WarehouseId, SpecAttributes) 聚合后叠加净变化
        Dictionary<string, SkuAggregateRow> aggregateByKey = [];
        foreach (StockKey row in stockRows)
        {
            if (!string.IsNullOrEmpty(degreesType) && !string.Equals(ResolveDegreesType(row.SpecAttributes), degreesType, StringComparison.Ordinal))
            {
                continue;
            }

            SkuAggregateRow? aggregate = FindStockAggregate(row);
            if (aggregate is null)
            {
                continue;
            }

            string key = SkuKey(aggregate.SpuId, aggregate.SkuId, aggregate.WarehouseId) + "|" + AttributesKey(aggregate.SpecAttributes);
            aggregateByKey[key] = aggregateByKey.TryGetValue(key, out SkuAggregateRow? exists)
                ? exists with { Qty = exists.Qty + aggregate.Qty }
                : aggregate;
        }

        List<SkuAggregateRow> aggregates = [];
        foreach (SkuAggregateRow aggregate in aggregateByKey.Values)
        {
            double change = changeMap.TryGetValue(SkuKey(aggregate.SpuId, aggregate.SkuId, aggregate.WarehouseId), out double delta) ? delta : 0;
            aggregates.Add(aggregate with { Qty = aggregate.Qty + change });
        }

        return await BuildSkuInfosAsync(aggregates, cancellationToken);
    }

    /// <summary>
    /// 按业务类型钻取 SKU 明细, 对应 getSkuInfos
    /// </summary>
    private async Task<List<SkuInfoDto>> GetSkuInfosByBusinessTypeAsync(
        GetEndProductStockActionLogStatisticsSkuInfosQuery query,
        CancellationToken cancellationToken)
    {
        // 与 Java 保持一致: 时间区间任一为空时 SQL 比较恒为假, 结果集为空
        if (query.FinishedTimeStart is null || query.FinishedTimeEnd is null)
        {
            return [];
        }

        MXERPReadOnlyDbContext dbContext = _context;
        IQueryable<StockActionLogView> logQueryable = dbContext.Set<StockActionLogView>()

            .Where(x => x.ProductType == EndProductType
                && x.FinishedTime >= query.FinishedTimeStart.Value
                && x.FinishedTime <= query.FinishedTimeEnd.Value);

        logQueryable = logQueryable.WhereIf(query.SpuId is not null, x => x.SpuId == query.SpuId.GetValueOrDefault());
        logQueryable = logQueryable.WhereIf(!string.IsNullOrEmpty(query.Type), x => x.BusinessType == query.Type!);
        logQueryable = logQueryable.WhereIf(!string.IsNullOrEmpty(query.DegreesType), x => x.DegreesType == query.DegreesType!);

        List<LogRow> logs = await logQueryable
            .Select(x => new LogRow(x.SpuId, x.SkuId, x.WarehouseId, x.StockActionOrderType, x.BusinessType, x.DegreesType, x.SpecAttributes, x.Qty))
            .ToListAsync(cancellationToken);

        Dictionary<string, SkuAggregateRow> aggregateByKey = [];
        foreach (LogRow log in logs)
        {
            if (log.SpuId is null || log.SkuId is null || log.WarehouseId is null)
            {
                continue;
            }

            string key = SkuKey(log.SpuId.Value, log.SkuId.Value, log.WarehouseId.Value) + "|" + AttributesKey(log.SpecAttributes);
            double qty = log.Qty ?? 0;
            aggregateByKey[key] = aggregateByKey.TryGetValue(key, out SkuAggregateRow? exists)
                ? exists with { Qty = exists.Qty + qty }
                : new SkuAggregateRow(log.SpuId.Value, log.SkuId.Value, log.WarehouseId.Value, log.SpecAttributes, qty);
        }

        return await BuildSkuInfosAsync([.. aggregateByKey.Values], cancellationToken);
    }

    /// <summary>
    /// 库存行转 SKU 聚合行
    /// </summary>
    private static SkuAggregateRow? FindStockAggregate(StockKey row)
    {
        // 库存行里没有 SkuId / WarehouseId 以外的键, 这里只做形状转换
        return row.SkuId is null || row.WarehouseId is null
            ? null
            : new SkuAggregateRow(row.SpuId, row.SkuId.Value, row.WarehouseId.Value, row.SpecAttributes, row.Qty);
    }

    /// <summary>
    /// SKU 聚合行补齐产品/仓库信息(INNER JOIN Spu, LEFT JOIN Warehouse)
    /// </summary>
    private async Task<List<SkuInfoDto>> BuildSkuInfosAsync(List<SkuAggregateRow> aggregates, CancellationToken cancellationToken)
    {
        if (aggregates.Count == 0)
        {
            return [];
        }

        List<long> spuIds = [.. aggregates.Select(x => x.SpuId).Distinct()];
        IQueryable<Spu> spuQueryable = _context.Set<Spu>();
        List<Spu> spus = await spuQueryable.Where(x => spuIds.Contains(x.Id)).ToListAsync(cancellationToken);
        Dictionary<long, Spu> spuById = spus.ToDictionary(x => x.Id);

        List<long> warehouseIds = [.. aggregates.Select(x => x.WarehouseId).Distinct()];
        IQueryable<Warehouse> warehouseQueryable = _context.Set<Warehouse>();
        List<Warehouse> warehouses = await warehouseQueryable.Where(x => warehouseIds.Contains(x.Id)).ToListAsync(cancellationToken);
        Dictionary<long, Warehouse> warehouseById = warehouses.ToDictionary(x => x.Id);

        var result = new List<SkuInfoDto>(aggregates.Count);
        foreach (SkuAggregateRow aggregate in aggregates)
        {
            if (!spuById.TryGetValue(aggregate.SpuId, out Spu? spu))
            {
                continue;
            }

            warehouseById.TryGetValue(aggregate.WarehouseId, out Warehouse? warehouse);
            result.Add(new SkuInfoDto
            {
                SkuId = aggregate.SkuId,
                SpuId = aggregate.SpuId,
                SpuCode = spu.Code,
                SpuName = spu.Name,
                SpuAttributes = spu.Attributes,
                WarehouseId = aggregate.WarehouseId,
                WarehouseCode = warehouse?.Code,
                WarehouseName = warehouse?.Name,
                SpecAttributes = SpecAttributesDto.From(aggregate.SpecAttributes),
                Qty = aggregate.Qty,
            });
        }

        return result;
    }

    /// <summary>
    /// 解析度数类型: SPH > 0 为正散(+/-), 否则负散(-/-)
    /// </summary>
    private static string ResolveDegreesType(SpecAttributeVO? skuAttributes)
    {
        return DegreesTypeEnumExtensions.FromSph(ReadSph(skuAttributes)).ToValue();
    }

    /// <summary>
    /// 读取 Sku 属性里的 SPH(球镜度数)
    /// </summary>
    private static int ReadSph(SpecAttributeVO? skuAttributes)
    {
        return skuAttributes?.Sph ?? 0;
    }

    /// <summary>
    /// 度数类型对应的后缀: 负散为 "-", 其余为 "+"
    /// </summary>
    public static string ResolveSuffix(string? degreesType)
    {
        return degreesType == DegreesTypeText.FuSan ? "-" : "+";
    }

    /// <summary>
    /// 成品 + 度数类型 的聚合键
    /// </summary>
    public static string SpuKey(long spuId, string? degreesType)
    {
        return spuId.ToString() + ":" + degreesType;
    }

    /// <summary>
    /// SKU 级聚合键
    /// </summary>
    private static string SkuKey(long spuId, long skuId, long warehouseId)
    {
        return spuId.ToString()
            + ":" + skuId.ToString()
            + ":" + warehouseId.ToString();
    }

    /// <summary>
    /// Sku 属性转成稳定的字符串键(用于内存分组, 对应 SQL 里按 SpecAttributes 列分组)
    /// </summary>
    private static string AttributesKey(SpecAttributeVO? skuAttributes)
    {
        if (skuAttributes is null)
        {
            return string.Empty;
        }

        return skuAttributes.ToSignature();
    }

    /// <summary>
    /// 净变化: 入库为负, 出库为正(对应 NetChangeQty 片段)
    /// </summary>
    private static double NetChange(string? stockActionOrderType, double? qty)
    {
        double value = qty ?? 0;
        if (string.Equals(stockActionOrderType, TypeEnter, StringComparison.Ordinal))
        {
            return -value;
        }

        return string.Equals(stockActionOrderType, TypeLeave, StringComparison.Ordinal) ? value : 0;
    }

    /// <summary>
    /// 库存聚合键(用于在内存里算度数类型)
    /// </summary>
    private sealed record StockKey(long SpuId, SpecAttributeVO? SpecAttributes, double Qty, long? SkuId = null, long? WarehouseId = null);

    /// <summary>
    /// SKU 聚合行
    /// </summary>
    private sealed record SkuAggregateRow(
        long SpuId,
        long SkuId,
        long WarehouseId,
        SpecAttributeVO? SpecAttributes,
        double Qty);

    /// <summary>
    /// 出入库明细行(投影用)
    /// </summary>
    private sealed record LogRow(
        long? SpuId,
        long? SkuId,
        long? WarehouseId,
        string? StockActionOrderType,
        string? BusinessType,
        string? DegreesType,
        SpecAttributeVO? SpecAttributes,
        double? Qty);

}
