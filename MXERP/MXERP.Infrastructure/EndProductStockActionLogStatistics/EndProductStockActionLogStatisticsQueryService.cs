using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Common.Contracts;
using MXERP.Application.EndProductStockActionLogStatistics.Queries;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Dictionaries;
using MXERP.Domain.EndProductCodeConfigs;
using MXERP.Domain.Spus;
using MXERP.Domain.StockActionLogs;
using MXERP.Domain.Stocks;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Warehouses;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.EntityFrameworkCore;

namespace MXERP.Infrastructure.EndProductStockActionLogStatistics;

/// <summary>
/// 成品出入库记录统计查询服务
/// </summary>
/// <remarks>
/// <para>对应 Java 侧 EndProductStockActionLogStatisticsQueryServiceImpl。</para>
/// <para>Java 侧的 EndProductUnion 用 JSON_VALUE(SkuAttributes,'$.SPH') 判定度数类型; EF 没有对应的 SQL 翻译,
/// 所以这里把 Stock 行取到内存后再算 DegreesType, 再按 (SpuId, DegreesType) 去重。</para>
/// <para>出入库明细统一走 StockActionLogView(keyless 视图实体), 净变化口径与 Java 一致: 入库为负、出库为正。</para>
/// </remarks>
[ScopedService]
public sealed class EndProductStockActionLogStatisticsQueryService : IEndProductStockActionLogStatisticsQueryService
{
    /// <summary>
    /// 产品类型: 成品
    /// </summary>
    private const string EndProductType = "EndProduct";

    /// <summary>
    /// 入库单类型
    /// </summary>
    private const string TypeEnter = "EnterStockOrder";

    /// <summary>
    /// 出库单类型
    /// </summary>
    private const string TypeLeave = "LeaveStockOrder";

    /// <summary>
    /// 钻取类型: 库存
    /// </summary>
    private const string StatTypeStock = "Stock";

    /// <summary>
    /// 入库业务类型字典分类
    /// </summary>
    private const string DictEnterBusinessType = "EnterStockBusinessType";

    /// <summary>
    /// 出库业务类型字典分类
    /// </summary>
    private const string DictLeaveBusinessType = "LeaveStockBusinessType";

    /// <summary>
    /// 正散度数类型
    /// </summary>
    private const string ZhengSanDegreesType = "+/-";

    /// <summary>
    /// 负散度数类型
    /// </summary>
    private const string FuSanDegreesType = "-/-";

    /// <summary>
    /// 导出固定列
    /// </summary>
    private static readonly string[] FixedExportHeaders = ["供应商代码", "镜种代码", "镜种名称", "库存"];

        private readonly Snow.Uow.IUnitOfWorkManager _unitOfWorkManager;
    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    /// 当前数据库上下文（优先取工作单元上下文，无工作单元时解析作用域上下文）。
    /// </summary>
    private MXERPDbContext DbContext =>
        _unitOfWorkManager.Current is Snow.EntityFrameworkCore.EfUnitOfWork unitOfWork
            ? unitOfWork.GetDbContext<MXERPDbContext>()
            : (MXERPDbContext)_serviceProvider.GetService(typeof(MXERPDbContext))!;
    private readonly IReadOnlyRepository<Stock> _stockRepository;
    private readonly IReadOnlyRepository<Spu> _spuRepository;
    private readonly IReadOnlyRepository<Supplier> _supplierRepository;
    private readonly IReadOnlyRepository<EndProductCodeConfig> _configRepository;
    private readonly IReadOnlyRepository<Warehouse> _warehouseRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    public EndProductStockActionLogStatisticsQueryService(
        Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider,
        IReadOnlyRepository<Stock> stockRepository,
        IReadOnlyRepository<Spu> spuRepository,
        IReadOnlyRepository<Supplier> supplierRepository,
        IReadOnlyRepository<EndProductCodeConfig> configRepository,
        IReadOnlyRepository<Warehouse> warehouseRepository)
    {
                _unitOfWorkManager = unitOfWorkManager;
        _serviceProvider = serviceProvider;
        _stockRepository = stockRepository;
        _spuRepository = spuRepository;
        _supplierRepository = supplierRepository;
        _configRepository = configRepository;
        _warehouseRepository = warehouseRepository;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<EndProductStockActionLogStatisticsDto>> GetPageAsync(
        GetPageEndProductStockActionLogStatisticsQuery query,
        CancellationToken cancellationToken = default)
    {
        // 1. 成品主数据: 按 (SpuId, 度数类型) 去重, 排序对齐 Java 的 ORDER BY l.SpuCode, l.DegreesType
        List<EndProductRow> rows = await LoadEndProductRowsAsync(query.SpuId, cancellationToken);
        rows = [.. rows.OrderBy(x => x.SpuCode, StringComparer.Ordinal).ThenBy(x => x.DegreesType, StringComparer.Ordinal)];

        int totalCount = rows.Count;
        int pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        int pageSize = query.PageSize < 1 ? 10 : query.PageSize;
        List<EndProductRow> pageRows = [.. rows.Skip((pageIndex - 1) * pageSize).Take(pageSize)];

        if (pageRows.Count == 0)
        {
            return new PagedResultDto<EndProductStockActionLogStatisticsDto>(totalCount, []);
        }

        // 2. 组装
        List<EndProductStockActionLogStatisticsDto> records = await AssembleAsync(query, pageRows, cancellationToken);
        return new PagedResultDto<EndProductStockActionLogStatisticsDto>(totalCount, records);
    }

    /// <inheritdoc />
    public async Task<List<EndProductStockActionLogStatisticsExportSheet>> GetExportSheetsAsync(
        ExportFixedEndProductStockActionLogStatisticsQuery query,
        CancellationToken cancellationToken = default)
    {
        List<EndProductStockActionLogStatisticsExportSheet> sheets = [];

        // 1. 成品主数据(带 Category, 只取配置里存在的组合)
        List<EndProductRow> rows = await LoadExportRowsAsync(query.SpuId, query.SpuCodes, cancellationToken);
        if (rows.Count == 0)
        {
            return sheets;
        }

        // 2. 公共数据只查一次(与分类无关)
        ExportSharedData shared = await LoadSharedDataAsync(query, cancellationToken);
        List<string> headers = BuildExportHeaders(shared);

        // 3. 按分类分组后分别组装行
        Dictionary<string, List<EndProductRow>> rowsByCategory = [];
        foreach (EndProductRow row in rows)
        {
            string category = row.Category ?? string.Empty;
            if (!rowsByCategory.TryGetValue(category, out List<EndProductRow>? categoryRows))
            {
                categoryRows = [];
                rowsByCategory[category] = categoryRows;
            }

            categoryRows.Add(row);
        }

        foreach (EndProductCodeCategoryEnum category in Enum.GetValues<EndProductCodeCategoryEnum>())
        {
            string categoryCode = category.GetEnumDescription();
            List<EndProductRow> categoryRows = rowsByCategory.TryGetValue(categoryCode, out List<EndProductRow>? found) ? found : [];

            sheets.Add(new EndProductStockActionLogStatisticsExportSheet
            {
                Category = categoryCode,
                Headers = headers,
                Rows = BuildMapRows(categoryRows, shared),
            });
        }

        return sheets;
    }

    /// <inheritdoc />
    public async Task<List<SkuInfoDto>> GetSkuInfosAsync(
        GetEndProductStockActionLogStatisticsSkuInfosQuery query,
        CancellationToken cancellationToken = default)
    {
        // 分支: 库存 = 当前库存 + 某时间点之后的净变化
        if (string.Equals(query.Type, StatTypeStock, StringComparison.Ordinal))
        {
            return await GetStockSkuInfosAsync(query.SpuId, query.DegreesType, query.CreatedOnEnd, cancellationToken);
        }

        // 分支: 按业务类型查明细
        return await GetSkuInfosByBusinessTypeAsync(query, cancellationToken);
    }

    /// <summary>
    /// 加载成品主数据(按 (SpuId, 度数类型) 去重), 对应 Java 的 EndProductUnion 片段
    /// </summary>
    private async Task<List<EndProductRow>> LoadEndProductRowsAsync(long? spuId, CancellationToken cancellationToken)
    {
        IQueryable<Stock> stockQueryable = await _stockRepository.GetQueryableAsync();
        IQueryable<Stock> filtered = stockQueryable.Where(x => x.ProductType == EndProductType);
        if (spuId is not null)
        {
            filtered = filtered.Where(x => x.SpuId == spuId.Value);
        }

        List<StockKey> stockKeys = await filtered
            .Select(x => new StockKey(x.SpuId, x.SkuAttributes, x.Qty))
            .ToListAsync(cancellationToken);

        if (stockKeys.Count == 0)
        {
            return [];
        }

        List<long> spuIds = [.. stockKeys.Select(x => x.SpuId).Distinct()];
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        List<Spu> spus = await spuQueryable.Where(x => spuIds.Contains(x.Id)).ToListAsync(cancellationToken);
        Dictionary<long, Spu> spuById = spus.ToDictionary(x => x.Id);

        List<long> supplierIds = [.. spus.Select(x => x.SupplierId).Distinct()];
        Dictionary<long, Supplier> supplierById = [];
        if (supplierIds.Count > 0)
        {
            IQueryable<Supplier> supplierQueryable = await _supplierRepository.GetQueryableAsync();
            List<Supplier> suppliers = await supplierQueryable.Where(x => supplierIds.Contains(x.Id)).ToListAsync(cancellationToken);
            supplierById = suppliers.ToDictionary(x => x.Id);
        }

        HashSet<string> seen = [];
        List<EndProductRow> rows = [];
        foreach (StockKey stockKey in stockKeys)
        {
            string degreesType = ResolveDegreesType(stockKey.SkuAttributes);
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
    /// 加载导出用成品主数据: 内连成品代码配置(带出 Category), 按配置的 Sort / Id 排序
    /// </summary>
    private async Task<List<EndProductRow>> LoadExportRowsAsync(long? spuId, IReadOnlyList<string> spuCodes, CancellationToken cancellationToken)
    {
        List<EndProductRow> rows = await LoadEndProductRowsAsync(spuId, cancellationToken);
        if (rows.Count == 0)
        {
            return rows;
        }

        IQueryable<EndProductCodeConfig> configQueryable = await _configRepository.GetQueryableAsync();
        List<EndProductCodeConfig> configs = await configQueryable
            .OrderBy(x => x.Sort)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);

        Dictionary<string, EndProductRow> rowByKey = [];
        foreach (EndProductRow row in rows)
        {
            rowByKey[row.SpuId + "_" + row.DegreesType] = row;
        }

        HashSet<string>? codeSet = spuCodes is { Count: > 0 } ? [.. spuCodes] : null;
        List<EndProductRow> result = [];
        foreach (EndProductCodeConfig config in configs)
        {
            string key = config.SpuId + "_" + config.DegreesType;
            if (codeSet is not null && !codeSet.Contains(key))
            {
                continue;
            }

            if (!rowByKey.TryGetValue(key, out EndProductRow? row))
            {
                continue;
            }

            result.Add(row with { Category = config.Category });
        }

        return result;
    }

    /// <summary>
    /// 导出公共数据(与分类无关, 一次查询后复用)
    /// </summary>
    private sealed record ExportSharedData(
        Dictionary<string, double> CurrentStockMap,
        Dictionary<string, double> ChangeMap,
        List<GroupRow> Logs,
        List<DictItem> EnterItems,
        List<DictItem> LeaveItems);

    /// <summary>
    /// 成品主数据行
    /// </summary>
    private sealed record EndProductRow(
        long SpuId,
        long? SupplierId,
        string? SupplierCode,
        string SpuCode,
        string SpuName,
        string? Description,
        string DegreesType,
        string? Category);

    /// <summary>
    /// 库存聚合键(用于在内存里算度数类型)
    /// </summary>
    private sealed record StockKey(long SpuId, SortedDictionary<string, object?>? SkuAttributes, double Qty, long? SkuId = null, long? WarehouseId = null);

    /// <summary>
    /// 分组汇总行
    /// </summary>
    private sealed record GroupRow(
        string? SpuCode,
        string? StockActionOrderType,
        string? BusinessType,
        string? DegreesType,
        double Qty);

    /// <summary>
    /// SKU 聚合行
    /// </summary>
    private sealed record SkuAggregateRow(
        long SpuId,
        long SkuId,
        long WarehouseId,
        SortedDictionary<string, object?>? SkuAttributes,
        double Qty);

    /// <summary>
    /// 字典项
    /// </summary>
    private sealed record DictItem(string Value, string Label);

    /// <summary>
    /// 加载导出公共数据(当前库存 / 净变化 / 明细分组 / 字典项)
    /// </summary>
    private async Task<ExportSharedData> LoadSharedDataAsync(
        EndProductStockActionLogStatisticsRequest query,
        CancellationToken cancellationToken)
    {
        return new ExportSharedData(
            await GetCurrentStockMapAsync(query.SpuId, cancellationToken),
            await GetChangeMapAsync(query.SpuId, query.CreatedOnEnd, cancellationToken),
            await GetGroupListAsync(query, cancellationToken),
            await LoadDictItemsAsync(DictEnterBusinessType, cancellationToken),
            await LoadDictItemsAsync(DictLeaveBusinessType, cancellationToken));
    }

    /// <summary>
    /// 组装统计响应列表(分页用, dynamics 的 key 用字典值)
    /// </summary>
    private async Task<List<EndProductStockActionLogStatisticsDto>> AssembleAsync(
        EndProductStockActionLogStatisticsRequest query,
        List<EndProductRow> rows,
        CancellationToken cancellationToken)
    {
        Dictionary<string, double> currentStockMap = await GetCurrentStockMapAsync(query.SpuId, cancellationToken);
        Dictionary<string, double> changeMap = await GetChangeMapAsync(query.SpuId, query.CreatedOnEnd, cancellationToken);
        List<GroupRow> logs = await GetGroupListAsync(query, cancellationToken);
        List<DictItem> enterItems = await LoadDictItemsAsync(DictEnterBusinessType, cancellationToken);
        List<DictItem> leaveItems = await LoadDictItemsAsync(DictLeaveBusinessType, cancellationToken);

        List<EndProductStockActionLogStatisticsDto> records = new(rows.Count);
        foreach (EndProductRow row in rows)
        {
            EndProductStockActionLogStatisticsDto dto = new()
            {
                SpuId = row.SpuId,
                SupplierCode = row.SupplierCode,
                DegreesType = row.DegreesType,
                SpuCode = row.SpuCode + ResolveSuffix(row.DegreesType),
                SpuName = row.SpuName + ResolveSuffix(row.DegreesType),
            };

            // 库存 = 当前库存 + 结束时间之后的净变化
            string key = SpuKey(row.SpuId, row.DegreesType);
            double currentStock = currentStockMap.TryGetValue(key, out double stock) ? stock : 0d;
            double change = changeMap.TryGetValue(key, out double delta) ? delta : 0d;
            dto.Stock = currentStock + change;

            // 该行对应的明细
            List<GroupRow> rowLogs = [.. logs.Where(x =>
                string.Equals(x.SpuCode, row.SpuCode, StringComparison.Ordinal)
                && string.Equals(x.DegreesType, row.DegreesType, StringComparison.Ordinal))];

            // 入库业务类型列(key 用 value)
            foreach (DictItem item in enterItems)
            {
                double qty = rowLogs
                    .Where(x => string.Equals(x.StockActionOrderType, TypeEnter, StringComparison.Ordinal)
                        && string.Equals(x.BusinessType, item.Value, StringComparison.Ordinal))
                    .Sum(x => x.Qty);
                dto.Dynamics[item.Value] = qty;
            }

            // 出库业务类型列(key 用 value)
            foreach (DictItem item in leaveItems)
            {
                double qty = rowLogs
                    .Where(x => string.Equals(x.StockActionOrderType, TypeLeave, StringComparison.Ordinal)
                        && string.Equals(x.BusinessType, item.Value, StringComparison.Ordinal))
                    .Sum(x => x.Qty);
                dto.Dynamics[item.Value] = qty;
            }

            records.Add(dto);
        }

        return records;
    }

    /// <summary>
    /// 组装为导出用的行数据(固定列用中文列名, 动态列直接用字典 label)
    /// </summary>
    private static List<Dictionary<string, object?>> BuildMapRows(List<EndProductRow> rows, ExportSharedData shared)
    {
        // 1. 明细按 spuCode:degreesType 建索引, 避免逐行扫描整个明细列表
        Dictionary<string, List<GroupRow>> logsBySpu = [];
        foreach (GroupRow log in shared.Logs)
        {
            string logKey = (log.SpuCode ?? string.Empty) + ":" + (log.DegreesType ?? string.Empty);
            if (!logsBySpu.TryGetValue(logKey, out List<GroupRow>? logRows))
            {
                logRows = [];
                logsBySpu[logKey] = logRows;
            }

            logRows.Add(log);
        }

        // 2. 逐行组装
        List<Dictionary<string, object?>> result = new(rows.Count);
        foreach (EndProductRow row in rows)
        {
            Dictionary<string, object?> map = [];
            map["供应商代码"] = row.SupplierCode ?? string.Empty;

            // 成品代码/名称加 +/- 后缀
            string suffix = ResolveSuffix(row.DegreesType);
            map["镜种代码"] = (row.SpuCode ?? string.Empty) + suffix;
            map["镜种名称"] = (row.SpuName ?? string.Empty) + suffix;

            // 库存 = 当前库存 + 结束时间之后的净变化(导出取整)
            string key = SpuKey(row.SpuId, row.DegreesType);
            double currentStock = shared.CurrentStockMap.TryGetValue(key, out double stock) ? stock : 0d;
            double change = shared.ChangeMap.TryGetValue(key, out double delta) ? delta : 0d;
            map["库存"] = (int)(currentStock + change);

            // 该行明细按 类型:业务类型 汇总
            List<GroupRow> rowLogs = logsBySpu.TryGetValue(row.SpuCode + ":" + row.DegreesType, out List<GroupRow>? found) ? found : [];
            Dictionary<string, double> qtyByType = [];
            foreach (GroupRow log in rowLogs)
            {
                string typeKey = (log.StockActionOrderType ?? string.Empty) + ":" + (log.BusinessType ?? string.Empty);
                qtyByType[typeKey] = (qtyByType.TryGetValue(typeKey, out double sum) ? sum : 0d) + log.Qty;
            }

            // 入库业务类型列(key 用 label)
            foreach (DictItem item in shared.EnterItems)
            {
                map[item.Label] = qtyByType.TryGetValue(TypeEnter + ":" + item.Value, out double qty) ? qty : 0d;
            }

            // 出库业务类型列(key 用 label)
            foreach (DictItem item in shared.LeaveItems)
            {
                map[item.Label] = qtyByType.TryGetValue(TypeLeave + ":" + item.Value, out double qty) ? qty : 0d;
            }

            result.Add(map);
        }

        return result;
    }

    /// <summary>
    /// 导出表头: 固定列 + 入库字典 label + 出库字典 label(去重保序)
    /// </summary>
    private static List<string> BuildExportHeaders(ExportSharedData shared)
    {
        List<string> headers = [.. FixedExportHeaders];
        HashSet<string> seen = [.. headers];

        foreach (DictItem item in shared.EnterItems)
        {
            if (seen.Add(item.Label))
            {
                headers.Add(item.Label);
            }
        }

        foreach (DictItem item in shared.LeaveItems)
        {
            if (seen.Add(item.Label))
            {
                headers.Add(item.Label);
            }
        }

        return headers;
    }

    /// <summary>
    /// 解析度数类型: SPH > 0 为正散(+/-), 否则负散(-/-)
    /// </summary>
    private static string ResolveDegreesType(SortedDictionary<string, object?>? skuAttributes)
    {
        return ReadSph(skuAttributes) > 0 ? ZhengSanDegreesType : FuSanDegreesType;
    }

    /// <summary>
    /// 读取 Sku 属性里的 SPH(球镜度数)
    /// </summary>
    private static int ReadSph(SortedDictionary<string, object?>? skuAttributes)
    {
        if (skuAttributes is null || skuAttributes.Count == 0)
        {
            return 0;
        }

        foreach (KeyValuePair<string, object?> pair in skuAttributes)
        {
            if (string.Equals(pair.Key, "SPH", StringComparison.OrdinalIgnoreCase))
            {
                return ToInt32(pair.Value);
            }
        }

        return 0;
    }

    /// <summary>
    /// 对象转 int: 解析失败返回 0(对应 SQL 的 TRY_CAST)
    /// </summary>
    private static int ToInt32(object? value)
    {
        switch (value)
        {
            case null:
                return 0;
            case JsonElement element:
                return element.ValueKind switch
                {
                    JsonValueKind.Number => element.TryGetInt32(out int number)
                        ? number
                        : (element.TryGetDouble(out double real) ? (int)real : 0),
                    JsonValueKind.String => int.TryParse(element.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed)
                        ? parsed
                        : 0,
                    _ => 0,
                };
            case IConvertible convertible and not string:
                try
                {
                    return convertible.ToInt32(CultureInfo.InvariantCulture);
                }
                catch (Exception)
                {
                    return 0;
                }
            default:
                return int.TryParse(value.ToString()?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int result)
                    ? result
                    : 0;
        }
    }

    /// <summary>
    /// 度数类型对应的后缀: 负散为 "-", 其余为 "+"
    /// </summary>
    private static string ResolveSuffix(string? degreesType)
    {
        return string.Equals(degreesType, FuSanDegreesType, StringComparison.Ordinal) ? "-" : "+";
    }

    /// <summary>
    /// 成品 + 度数类型 的聚合键
    /// </summary>
    private static string SpuKey(long spuId, string? degreesType)
    {
        return spuId.ToString(CultureInfo.InvariantCulture) + ":" + degreesType;
    }

    /// <summary>
    /// SKU 级聚合键
    /// </summary>
    private static string SkuKey(long spuId, long skuId, long warehouseId)
    {
        return spuId.ToString(CultureInfo.InvariantCulture)
            + ":" + skuId.ToString(CultureInfo.InvariantCulture)
            + ":" + warehouseId.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Sku 属性转成稳定的字符串键(用于内存分组, 对应 SQL 里按 SkuAttributes 列分组)
    /// </summary>
    private static string AttributesKey(SortedDictionary<string, object?>? skuAttributes)
    {
        if (skuAttributes is null || skuAttributes.Count == 0)
        {
            return string.Empty;
        }

        return string.Join(",", skuAttributes.Select(x => x.Key + "=" + x.Value));
    }

    /// <summary>
    /// 净变化: 入库为负, 出库为正(对应 NetChangeQty 片段)
    /// </summary>
    private static double NetChange(string? stockActionOrderType, double? qty)
    {
        double value = qty ?? 0d;
        if (string.Equals(stockActionOrderType, TypeEnter, StringComparison.Ordinal))
        {
            return -value;
        }

        return string.Equals(stockActionOrderType, TypeLeave, StringComparison.Ordinal) ? value : 0d;
    }

    /// <summary>
    /// 当前库存(按 成品Id + 度数类型 聚合), 对应 getCurrentStockList
    /// </summary>
    private async Task<Dictionary<string, double>> GetCurrentStockMapAsync(long? spuId, CancellationToken cancellationToken)
    {
        IQueryable<Stock> queryable = await _stockRepository.GetQueryableAsync();
        queryable = queryable.Where(x => x.ProductType == EndProductType);
        if (spuId is not null)
        {
            queryable = queryable.Where(x => x.SpuId == spuId.Value);
        }

        List<StockKey> stockRows = await queryable
            .Select(x => new StockKey(x.SpuId, x.SkuAttributes, x.Qty))
            .ToListAsync(cancellationToken);

        Dictionary<string, double> result = [];
        foreach (StockKey row in stockRows)
        {
            string key = SpuKey(row.SpuId, ResolveDegreesType(row.SkuAttributes));
            result[key] = result.TryGetValue(key, out double sum) ? sum + row.Qty : row.Qty;
        }

        return result;
    }

    /// <summary>
    /// 某时间点之后的净变化(按 成品Id + 度数类型 聚合), 对应 getOpeningEndingList
    /// </summary>
    private async Task<Dictionary<string, double>> GetChangeMapAsync(long? spuId, DateTime? date, CancellationToken cancellationToken)
    {
        // 与 Java 保持一致: date 为空时 MyBatis 生成 "FinishedTime >= NULL", 结果集为空
        if (date is null)
        {
            return [];
        }

        MXERPDbContext dbContext = DbContext;
        IQueryable<StockActionLogView> logQueryable = dbContext.Set<StockActionLogView>()
            .AsNoTracking()
            .Where(x => x.ProductType == EndProductType && x.FinishedTime >= date.Value);

        if (spuId is not null)
        {
            logQueryable = logQueryable.Where(x => x.SpuId == spuId.Value);
        }

        List<LogRow> logs = await logQueryable
            .Select(x => new LogRow(x.SpuId, x.SkuId, x.WarehouseId, x.StockActionOrderType, x.BusinessType, x.DegreesType, x.SkuAttributes, x.Qty))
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
    private async Task<List<GroupRow>> GetGroupListAsync(
        EndProductStockActionLogStatisticsRequest query,
        CancellationToken cancellationToken)
    {
        // 与 Java 保持一致: 时间区间任一为空时 SQL 比较恒为假, 结果集为空
        if (query.CreatedOnStart is null || query.CreatedOnEnd is null)
        {
            return [];
        }

        MXERPDbContext dbContext = DbContext;
        IQueryable<StockActionLogView> logQueryable = dbContext.Set<StockActionLogView>()
            .AsNoTracking()
            .Where(x => x.ProductType == EndProductType
                && x.FinishedTime >= query.CreatedOnStart.Value
                && x.FinishedTime <= query.CreatedOnEnd.Value);

        if (query.SpuId is not null)
        {
            logQueryable = logQueryable.Where(x => x.SpuId == query.SpuId.Value);
        }

        if (!string.IsNullOrEmpty(query.DegreesType))
        {
            logQueryable = logQueryable.Where(x => x.DegreesType == query.DegreesType);
        }

        List<LogRow> logs = await logQueryable
            .Select(x => new LogRow(x.SpuId, x.SkuId, x.WarehouseId, x.StockActionOrderType, x.BusinessType, x.DegreesType, x.SkuAttributes, x.Qty))
            .ToListAsync(cancellationToken);

        if (logs.Count == 0)
        {
            return [];
        }

        // INNER JOIN Spu: 取产品代码, 产品已删除或不存在则整行丢弃
        List<long> spuIds = [.. logs.Where(x => x.SpuId is not null).Select(x => x.SpuId!.Value).Distinct()];
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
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
            double qty = log.Qty ?? 0d;
            sumByKey[key] = sumByKey.TryGetValue(key, out double sum) ? sum + qty : qty;
            rowByKey[key] = new GroupRow(spuCode, log.StockActionOrderType, log.BusinessType, log.DegreesType, 0d);
        }

        List<GroupRow> result = new(sumByKey.Count);
        foreach (KeyValuePair<string, double> pair in sumByKey)
        {
            result.Add(rowByKey[pair.Key] with { Qty = pair.Value });
        }

        return result;
    }

    /// <summary>
    /// 加载字典项(按分类), 对应 dictionaryQueryMapper.getByCategory
    /// </summary>
    private async Task<List<DictItem>> LoadDictItemsAsync(string category, CancellationToken cancellationToken)
    {
        MXERPDbContext dbContext = DbContext;
        Dictionary? dictionary = await dbContext.Dictionaries
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Category == category, cancellationToken);

        if (dictionary is null)
        {
            return [];
        }

        List<DictionaryItem> items = await dbContext.DictionaryItems
            .AsNoTracking()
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

        long targetSpuId = spuId.Value;
        MXERPDbContext dbContext = DbContext;

        // 1. SKU 级净变化
        Dictionary<string, double> changeMap = [];
        if (date is not null)
        {
            IQueryable<StockActionLogView> changeQueryable = dbContext.Set<StockActionLogView>()
                .AsNoTracking()
                .Where(x => x.ProductType == EndProductType
                    && x.SpuId == targetSpuId
                    && x.FinishedTime >= date.Value);

            if (!string.IsNullOrEmpty(degreesType))
            {
                changeQueryable = changeQueryable.Where(x => x.DegreesType == degreesType);
            }

            List<LogRow> changeRows = await changeQueryable
                .Select(x => new LogRow(x.SpuId, x.SkuId, x.WarehouseId, x.StockActionOrderType, x.BusinessType, x.DegreesType, x.SkuAttributes, x.Qty))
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
        IQueryable<Stock> stockQueryable = await _stockRepository.GetQueryableAsync();
        List<StockKey> stockRows = await stockQueryable
            .Where(x => x.ProductType == EndProductType && x.SpuId == targetSpuId)
            .Select(x => new StockKey(x.SpuId, x.SkuAttributes, x.Qty, x.SkuId, x.WarehouseId))
            .ToListAsync(cancellationToken);

        // 3. 按 (SpuId, SkuId, WarehouseId, SkuAttributes) 聚合后叠加净变化
        Dictionary<string, SkuAggregateRow> aggregateByKey = [];
        foreach (StockKey row in stockRows)
        {
            if (!string.IsNullOrEmpty(degreesType) && !string.Equals(ResolveDegreesType(row.SkuAttributes), degreesType, StringComparison.Ordinal))
            {
                continue;
            }

            SkuAggregateRow? aggregate = FindStockAggregate(row);
            if (aggregate is null)
            {
                continue;
            }

            string key = SkuKey(aggregate.SpuId, aggregate.SkuId, aggregate.WarehouseId) + "|" + AttributesKey(aggregate.SkuAttributes);
            aggregateByKey[key] = aggregateByKey.TryGetValue(key, out SkuAggregateRow? exists)
                ? exists with { Qty = exists.Qty + aggregate.Qty }
                : aggregate;
        }

        List<SkuAggregateRow> aggregates = [];
        foreach (SkuAggregateRow aggregate in aggregateByKey.Values)
        {
            double change = changeMap.TryGetValue(SkuKey(aggregate.SpuId, aggregate.SkuId, aggregate.WarehouseId), out double delta) ? delta : 0d;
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
        if (query.CreatedOnStart is null || query.CreatedOnEnd is null)
        {
            return [];
        }

        MXERPDbContext dbContext = DbContext;
        IQueryable<StockActionLogView> logQueryable = dbContext.Set<StockActionLogView>()
            .AsNoTracking()
            .Where(x => x.ProductType == EndProductType
                && x.FinishedTime >= query.CreatedOnStart.Value
                && x.FinishedTime <= query.CreatedOnEnd.Value);

        if (query.SpuId is not null)
        {
            logQueryable = logQueryable.Where(x => x.SpuId == query.SpuId.Value);
        }

        if (!string.IsNullOrEmpty(query.Type))
        {
            logQueryable = logQueryable.Where(x => x.BusinessType == query.Type);
        }

        if (!string.IsNullOrEmpty(query.DegreesType))
        {
            logQueryable = logQueryable.Where(x => x.DegreesType == query.DegreesType);
        }

        List<LogRow> logs = await logQueryable
            .Select(x => new LogRow(x.SpuId, x.SkuId, x.WarehouseId, x.StockActionOrderType, x.BusinessType, x.DegreesType, x.SkuAttributes, x.Qty))
            .ToListAsync(cancellationToken);

        Dictionary<string, SkuAggregateRow> aggregateByKey = [];
        foreach (LogRow log in logs)
        {
            if (log.SpuId is null || log.SkuId is null || log.WarehouseId is null)
            {
                continue;
            }

            string key = SkuKey(log.SpuId.Value, log.SkuId.Value, log.WarehouseId.Value) + "|" + AttributesKey(log.SkuAttributes);
            double qty = log.Qty ?? 0d;
            aggregateByKey[key] = aggregateByKey.TryGetValue(key, out SkuAggregateRow? exists)
                ? exists with { Qty = exists.Qty + qty }
                : new SkuAggregateRow(log.SpuId.Value, log.SkuId.Value, log.WarehouseId.Value, log.SkuAttributes, qty);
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
            : new SkuAggregateRow(row.SpuId, row.SkuId.Value, row.WarehouseId.Value, row.SkuAttributes, row.Qty);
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
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        List<Spu> spus = await spuQueryable.Where(x => spuIds.Contains(x.Id)).ToListAsync(cancellationToken);
        Dictionary<long, Spu> spuById = spus.ToDictionary(x => x.Id);

        List<long> warehouseIds = [.. aggregates.Select(x => x.WarehouseId).Distinct()];
        IQueryable<Warehouse> warehouseQueryable = await _warehouseRepository.GetQueryableAsync();
        List<Warehouse> warehouses = await warehouseQueryable.Where(x => warehouseIds.Contains(x.Id)).ToListAsync(cancellationToken);
        Dictionary<long, Warehouse> warehouseById = warehouses.ToDictionary(x => x.Id);

        List<SkuInfoDto> result = new(aggregates.Count);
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
                SkuAttributes = aggregate.SkuAttributes,
                Qty = aggregate.Qty,
            });
        }

        return result;
    }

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
        SortedDictionary<string, object?>? SkuAttributes,
        double? Qty);
}

