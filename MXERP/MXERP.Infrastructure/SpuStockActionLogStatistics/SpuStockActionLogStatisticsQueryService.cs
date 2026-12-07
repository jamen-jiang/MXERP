using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Common.Contracts;
using MXERP.Application.SpuStockActionLogStatistics.Queries;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Companies;
using MXERP.Domain.Dictionaries;
using MXERP.Domain.Skus;
using MXERP.Domain.Spus;
using MXERP.Domain.SpuStockActionLogs;
using MXERP.Domain.SpuStocks;
using MXERP.Domain.Suppliers;
using MXERP.Domain.StockActionLogs;
using MXERP.Domain.Stocks;
using MXERP.Domain.Warehouses;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.EntityFrameworkCore;

namespace MXERP.Infrastructure.SpuStockActionLogStatistics;

/// <summary>
/// 出入库统计查询服务
/// </summary>
/// <remarks>
/// <para>对应 Java 侧 SpuStockActionLogStatisticsQueryServiceImpl(792 行)。</para>
/// <para>主数据来自视图 SpuStockView, 出入库流水来自视图 SpuStockActionLogView(按单据 + 产品 + 仓库汇总),
/// SKU 级期初/期末用 StockActionLogView 的净变化口径: 入库为负、出库为正。</para>
/// <para>视图没有 Id 列, 不能登记仓储, 统一走 dbContext.Set&lt;TView&gt;()。</para>
/// </remarks>
[ScopedService]
public sealed class SpuStockActionLogStatisticsQueryService : ISpuStockActionLogStatisticsQueryService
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
    /// 钻取类型: 期初
    /// </summary>
    private const string StatTypeOpening = "Opening";

    /// <summary>
    /// 钻取类型: 期末
    /// </summary>
    private const string StatTypeEnding = "Ending";

    /// <summary>
    /// 入库业务类型字典分类
    /// </summary>
    private const string DictEnterBusinessType = "EnterStockBusinessType";

    /// <summary>
    /// 出库业务类型字典分类
    /// </summary>
    private const string DictLeaveBusinessType = "LeaveStockBusinessType";

    /// <summary>
    /// 成品客户代码字典分类
    /// </summary>
    private const string DictEndProductCustomer = "EndProductStatisticsReportCustomerConfig";

    /// <summary>
    /// 半成品客户代码字典分类
    /// </summary>
    private const string DictSemiProductCustomer = "SemiProductStatisticsReportCustomerConfig";

    /// <summary>
    /// 眼别编码(对应 Java EyeTypeEnum.getCode())
    /// </summary>
    private static readonly string[] EyeTypeCodes = [.. Enum.GetValues<EyeTypeEnum>().Select(x => x.ToString())];

    /// <summary>
    /// 成品固定列
    /// </summary>
    private static readonly string[] EndProductFixedHeaders = ["供应商代码", "产品代码", "产品名称", "SPH", "CYL", "期初库存", "期末库存"];

    /// <summary>
    /// 半成品固定列
    /// </summary>
    private static readonly string[] SemiProductFixedHeaders = ["供应商代码", "供应商旧代码", "产品代码", "产品名称", "Diameter", "Base", "Add"];

        private readonly Snow.Uow.IUnitOfWorkManager _unitOfWorkManager;
    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    /// 当前数据库上下文（优先取工作单元上下文，无工作单元时解析作用域上下文）。
    /// </summary>
    private MXERPDbContext DbContext =>
        _unitOfWorkManager.Current is Snow.EntityFrameworkCore.EfUnitOfWork unitOfWork
            ? unitOfWork.GetDbContext<MXERPDbContext>()
            : (MXERPDbContext)_serviceProvider.GetService(typeof(MXERPDbContext))!;
    private readonly IReadOnlyRepository<Spu> _spuRepository;
    private readonly IReadOnlyRepository<Supplier> _supplierRepository;
    private readonly IReadOnlyRepository<Warehouse> _warehouseRepository;
    private readonly IReadOnlyRepository<Sku> _skuRepository;
    private readonly IReadOnlyRepository<Company> _companyRepository;
    private readonly IReadOnlyRepository<Stock> _stockRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    public SpuStockActionLogStatisticsQueryService(
        Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider,
        IReadOnlyRepository<Spu> spuRepository,
        IReadOnlyRepository<Supplier> supplierRepository,
        IReadOnlyRepository<Warehouse> warehouseRepository,
        IReadOnlyRepository<Sku> skuRepository,
        IReadOnlyRepository<Company> companyRepository,
        IReadOnlyRepository<Stock> stockRepository)
    {
                _unitOfWorkManager = unitOfWorkManager;
        _serviceProvider = serviceProvider;
        _spuRepository = spuRepository;
        _supplierRepository = supplierRepository;
        _warehouseRepository = warehouseRepository;
        _skuRepository = skuRepository;
        _companyRepository = companyRepository;
        _stockRepository = stockRepository;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SpuStockActionLogStatisticsDto>> GetPageAsync(
        GetPageSpuStockActionLogStatisticsQuery query,
        CancellationToken cancellationToken = default)
    {
        // 1. 主数据: 对齐 Java 的 ORDER BY spu.Code, wh.Code
        List<SpuStockRow> rows = await LoadStockRowsAsync(query.ProductType, query.SpuId, query.WarehouseId, cancellationToken);
        rows = [.. rows
            .OrderBy(x => x.SpuCode ?? string.Empty, StringComparer.Ordinal)
            .ThenBy(x => x.WarehouseCode ?? string.Empty, StringComparer.Ordinal)];

        int totalCount = rows.Count;
        int pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        int pageSize = query.PageSize < 1 ? 10 : query.PageSize;
        List<SpuStockRow> pageRows = [.. rows.Skip((pageIndex - 1) * pageSize).Take(pageSize)];

        if (pageRows.Count == 0)
        {
            return new PagedResultDto<SpuStockActionLogStatisticsDto>(totalCount, []);
        }

        List<SpuStockActionLogStatisticsDto> records = await AssembleAsync(query, pageRows, cancellationToken);
        return new PagedResultDto<SpuStockActionLogStatisticsDto>(totalCount, records);
    }

    /// <inheritdoc />
    public async Task<List<SkuInfoDto>> GetSkuInfosAsync(
        GetSpuStockActionLogStatisticsSkuInfosQuery query,
        CancellationToken cancellationToken = default)
    {
        bool isOpening = string.Equals(query.Type, StatTypeOpening, StringComparison.Ordinal);
        bool isEnding = string.Equals(query.Type, StatTypeEnding, StringComparison.Ordinal);

        // 期初/期末: 当前库存 + 时间点之后的净变化
        if (isOpening || isEnding)
        {
            DateTime? date = isOpening ? query.CreatedOnStart : query.CreatedOnEnd;
            return await GetStockDetailTempAsync(query.ProductType, date, query.SpuId, query.WarehouseId, cancellationToken);
        }

        // 其它: 业务类型或客户代码
        List<string> customerCodes = [.. (await LoadDictItemsAsync(GetCustomerCategory(query.ProductType), cancellationToken)).Select(x => x.Value)];
        bool isCustomerCode = query.Type is not null && customerCodes.Contains(query.Type, StringComparer.Ordinal);

        return await GetSkuInfosByTypeAsync(
            query.ProductType,
            query.Type,
            isCustomerCode,
            customerCodes,
            query.CreatedOnStart,
            query.CreatedOnEnd,
            query.SpuId,
            query.WarehouseId,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SpuStockActionLogStatisticsExportSheet>> GetDetailSheetsAsync(
        ExportSpuStockActionLogStatisticsDetailQuery query,
        CancellationToken cancellationToken = default)
    {
        // 1. SKU 级当前库存(按 spuId|warehouseId 过滤)
        List<SkuInfoDto> stocks = await GetSkuStockListAsync(query.ProductType, query.SpuId, query.WarehouseId, query.UniqueValues, cancellationToken);
        if (stocks.Count == 0)
        {
            return [];
        }

        // 2. 三组字典
        List<DictItem> enterItems = await LoadDictItemsAsync(DictEnterBusinessType, cancellationToken);
        List<DictItem> leaveItems = await LoadDictItemsAsync(DictLeaveBusinessType, cancellationToken);
        List<DictItem> customerItems = await LoadDictItemsAsync(GetCustomerCategory(query.ProductType), cancellationToken);

        // 3. 每组字典值对应的 SKU 数量映射
        Dictionary<string, Dictionary<string, double>> enterQtyMaps = [];
        foreach (DictItem item in enterItems)
        {
            enterQtyMaps[item.Value] = await LoadQtyMapAsync(query, item.Value, cancellationToken);
        }

        Dictionary<string, Dictionary<string, double>> customerQtyMaps = [];
        foreach (DictItem item in customerItems)
        {
            customerQtyMaps[item.Value] = await LoadQtyMapAsync(query, item.Value, cancellationToken);
        }

        Dictionary<string, Dictionary<string, double>> leaveQtyMaps = [];
        foreach (DictItem item in leaveItems)
        {
            leaveQtyMaps[item.Value] = await LoadQtyMapAsync(query, item.Value, cancellationToken);
        }

        // 4. 期初/期末
        Dictionary<string, double> openingMap = await BuildOpeningEndingMapAsync(stocks, query.ProductType, query.CreatedOnStart, query.SpuId, query.WarehouseId, cancellationToken);
        Dictionary<string, double> endingMap = await BuildOpeningEndingMapAsync(stocks, query.ProductType, query.CreatedOnEnd, query.SpuId, query.WarehouseId, cancellationToken);

        bool isEndProduct = string.Equals(query.ProductType, EndProductType, StringComparison.Ordinal);
        List<string> headers = BuildHeaders(isEndProduct, enterItems, customerItems, leaveItems);

        // 5. 按仓库分 sheet
        List<SpuStockActionLogStatisticsExportSheet> sheets = [];
        foreach (IGrouping<long?, SkuInfoDto> group in stocks.GroupBy(x => x.WarehouseId).OrderBy(x => x.Key ?? 0L))
        {
            long warehouseId = group.Key ?? 0L;
            List<SkuInfoDto> warehouseStocks = [.. group];
            string? warehouseName = warehouseStocks[0].WarehouseName;
            string sheetName = string.IsNullOrEmpty(warehouseName)
                ? "仓库" + warehouseId.ToString(CultureInfo.InvariantCulture)
                : warehouseName;

            List<Dictionary<string, object?>> rows = isEndProduct
                ? BuildEndProductRows(warehouseStocks, warehouseId, openingMap, endingMap, enterItems, customerItems, leaveItems, enterQtyMaps, customerQtyMaps, leaveQtyMaps)
                : BuildSemiProductRows(warehouseStocks, warehouseId, openingMap, endingMap, enterItems, customerItems, leaveItems, enterQtyMaps, customerQtyMaps, leaveQtyMaps);

            sheets.Add(new SpuStockActionLogStatisticsExportSheet
            {
                SheetName = sheetName,
                Headers = headers,
                Rows = rows,
            });
        }

        return sheets;
    }

    // ==================== 主数据 ====================

    /// <summary>
    /// 加载库存主数据: SpuStockView + Spu + Supplier + Warehouse
    /// </summary>
    private async Task<List<SpuStockRow>> LoadStockRowsAsync(
        string productType,
        long? spuId,
        long? warehouseId,
        CancellationToken cancellationToken)
    {
        MXERPDbContext dbContext = DbContext;
        IQueryable<SpuStockView> stockQueryable = dbContext.Set<SpuStockView>().AsNoTracking();
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        IQueryable<Supplier> supplierQueryable = await _supplierRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouseQueryable = await _warehouseRepository.GetQueryableAsync();

        return await (
            from stock in stockQueryable
            where stock.ProductType == productType
            where spuId == null || stock.SpuId == spuId.Value
            where warehouseId == null || stock.WarehouseId == warehouseId.Value
            join spu in spuQueryable on stock.SpuId equals spu.Id
            join supplier in supplierQueryable on spu.SupplierId equals supplier.Id into supplierJoin
            from supplier in supplierJoin.DefaultIfEmpty()
            join warehouse in warehouseQueryable on stock.WarehouseId equals warehouse.Id into warehouseJoin
            from warehouse in warehouseJoin.DefaultIfEmpty()
            select new SpuStockRow(
                stock.SpuId,
                spu.Code,
                spu.Name,
                supplier == null ? null : supplier.Code,
                supplier == null ? null : supplier.OldCode,
                stock.WarehouseId,
                warehouse == null ? null : warehouse.Code,
                warehouse == null ? null : warehouse.Name,
                stock.Qty))
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 组装分页响应
    /// </summary>
    private async Task<List<SpuStockActionLogStatisticsDto>> AssembleAsync(
        GetPageSpuStockActionLogStatisticsQuery query,
        List<SpuStockRow> views,
        CancellationToken cancellationToken)
    {
        Dictionary<string, double> openingMap = await GetOpeningEndingMapAsync(query.ProductType, query.CreatedOnStart, query.SpuId, query.WarehouseId, cancellationToken);
        Dictionary<string, double> endingMap = await GetOpeningEndingMapAsync(query.ProductType, query.CreatedOnEnd, query.SpuId, query.WarehouseId, cancellationToken);

        List<GroupRow> logs = await GetGroupListAsync(query, cancellationToken);

        List<DictItem> enterItems = await LoadDictItemsAsync(DictEnterBusinessType, cancellationToken);
        List<DictItem> leaveItems = await LoadDictItemsAsync(DictLeaveBusinessType, cancellationToken);
        List<DictItem> customerItems = await LoadDictItemsAsync(GetCustomerCategory(query.ProductType), cancellationToken);
        List<string> customerValues = [.. customerItems.Select(x => x.Value)];

        List<SpuStockActionLogStatisticsDto> records = new(views.Count);
        foreach (SpuStockRow view in views)
        {
            SpuStockActionLogStatisticsDto row = new()
            {
                SpuId = view.SpuId,
                SpuCode = view.SpuCode,
                SpuName = view.SpuName,
                SupplierCode = view.SupplierCode,
                SupplierOldCode = view.SupplierOldCode,
                WarehouseId = view.WarehouseId,
                WarehouseCode = view.WarehouseCode,
                WarehouseName = view.WarehouseName,
            };

            string key = StockKey(view.SpuId, view.WarehouseId);
            int currentQty = (int)view.Qty;
            row.Opening = currentQty + (int)openingMap.GetValueOrDefault(key, 0d);
            row.Ending = currentQty + (int)endingMap.GetValueOrDefault(key, 0d);

            List<GroupRow> rowLogs = [.. logs.Where(x =>
                Nullable.Equals(x.SpuId, view.SpuId) && Nullable.Equals(x.WarehouseId, view.WarehouseId))];

            foreach (DictItem item in enterItems)
            {
                row.Dynamics[item.Value] = rowLogs
                    .Where(x => string.Equals(x.StockActionOrderType, TypeEnter, StringComparison.Ordinal)
                        && string.Equals(item.Value, x.BusinessType, StringComparison.Ordinal))
                    .Sum(x => (int)x.Qty);
            }

            foreach (DictItem item in customerItems)
            {
                row.Dynamics[item.Value] = rowLogs
                    .Where(x => string.Equals(x.StockActionOrderType, TypeLeave, StringComparison.Ordinal)
                        && string.Equals(item.Value, x.CompanyCode, StringComparison.Ordinal))
                    .Sum(x => (int)x.Qty);
            }

            foreach (DictItem item in leaveItems)
            {
                row.Dynamics[item.Value] = rowLogs
                    .Where(x => string.Equals(x.StockActionOrderType, TypeLeave, StringComparison.Ordinal)
                        && !customerValues.Contains(x.CompanyCode ?? string.Empty, StringComparer.Ordinal)
                        && string.Equals(item.Value, x.BusinessType, StringComparison.Ordinal))
                    .Sum(x => (int)x.Qty);
            }

            records.Add(row);
        }

        return records;
    }

    // ==================== 视图查询 ====================

    /// <summary>
    /// 期初/期末(Spu + 仓库粒度): 某时间点之后的净变化
    /// </summary>
    private async Task<Dictionary<string, double>> GetOpeningEndingMapAsync(
        string productType,
        DateTime? date,
        long? spuId,
        long? warehouseId,
        CancellationToken cancellationToken)
    {
        // 与 Java 一致: MyBatis 生成 FinishedTime >= NULL, 结果集为空
        if (date is null)
        {
            return [];
        }

        DateTime target = date.Value;
        MXERPDbContext dbContext = DbContext;
        IQueryable<SpuStockActionLogView> logs = dbContext.Set<SpuStockActionLogView>().AsNoTracking();

        var rows = await (
            from a in logs
            where a.ProductType == productType
            where a.FinishedTime >= target
            where spuId == null || a.SpuId == spuId.Value
            where warehouseId == null || a.WarehouseId == warehouseId.Value
            group a by new { a.SpuId, a.WarehouseId } into g
            select new
            {
                g.Key.SpuId,
                g.Key.WarehouseId,
                Qty = g.Sum(x => x.StockActionOrderType == TypeEnter
                    ? -(x.Qty ?? 0d)
                    : x.StockActionOrderType == TypeLeave ? (x.Qty ?? 0d) : 0d),
            })
            .ToListAsync(cancellationToken);

        Dictionary<string, double> result = [];
        foreach (var row in rows)
        {
            // Java 的 Collectors.toMap 遇到重复键取前者
            result.TryAdd(StockKey(row.SpuId, row.WarehouseId), row.Qty);
        }

        return result;
    }

    /// <summary>
    /// 按 (类型, 业务类型, 公司代码, 产品, 仓库) 分组汇总
    /// </summary>
    private async Task<List<GroupRow>> GetGroupListAsync(
        GetPageSpuStockActionLogStatisticsQuery query,
        CancellationToken cancellationToken)
    {
        // 与 Java 一致: 时间区间任一为空, SQL 比较结果为未知, 结果集为空
        if (query.CreatedOnStart is null || query.CreatedOnEnd is null)
        {
            return [];
        }

        DateTime start = query.CreatedOnStart.Value;
        DateTime end = query.CreatedOnEnd.Value;
        long? spuId = query.SpuId;
        long? warehouseId = query.WarehouseId;

        MXERPDbContext dbContext = DbContext;
        IQueryable<SpuStockActionLogView> logs = dbContext.Set<SpuStockActionLogView>().AsNoTracking();
        IQueryable<Company> companies = await _companyRepository.GetQueryableAsync();

        var rows = await (
            from a in logs
            join co in companies on a.CompanyId equals (long?)co.Id into companyJoin
            from co in companyJoin.DefaultIfEmpty()
            where a.ProductType == query.ProductType
            where a.FinishedTime >= start
            where a.FinishedTime <= end
            where spuId == null || a.SpuId == spuId.Value
            where warehouseId == null || a.WarehouseId == warehouseId.Value
            group a by new { a.StockActionOrderType, a.BusinessType, CompanyCode = co == null ? null : co.Code, a.SpuId, a.WarehouseId } into g
            select new
            {
                g.Key.StockActionOrderType,
                g.Key.BusinessType,
                g.Key.CompanyCode,
                g.Key.SpuId,
                g.Key.WarehouseId,
                Qty = g.Sum(x => x.Qty ?? 0d),
            })
            .ToListAsync(cancellationToken);

        return [.. rows.Select(x => new GroupRow(x.StockActionOrderType, x.BusinessType, x.CompanyCode, x.SpuId, x.WarehouseId, x.Qty))];
    }

    /// <summary>
    /// 钻取: 按业务类型 / 客户代码查询 SKU 明细
    /// </summary>
    private async Task<List<SkuInfoDto>> GetSkuInfosByTypeAsync(
        string productType,
        string? type,
        bool isCustomerCode,
        List<string> customerCodes,
        DateTime? createdOnStart,
        DateTime? createdOnEnd,
        long? spuId,
        long? warehouseId,
        CancellationToken cancellationToken)
    {
        // 与 Java 一致: 时间区间任一为空, 结果集为空
        if (createdOnStart is null || createdOnEnd is null)
        {
            return [];
        }

        DateTime start = createdOnStart.Value;
        DateTime end = createdOnEnd.Value;
        MXERPDbContext dbContext = DbContext;
        IQueryable<StockActionLogView> logs = dbContext.Set<StockActionLogView>().AsNoTracking();
        IQueryable<Company> companies = await _companyRepository.GetQueryableAsync();
        IQueryable<Spu> spus = await _spuRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouses = await _warehouseRepository.GetQueryableAsync();

        IQueryable<LogSkuProjection> baseQuery =
            from a in logs
            join co in companies on a.CompanyId equals (long?)co.Id into companyJoin
            from co in companyJoin.DefaultIfEmpty()
            join spu in spus on a.SpuId equals (long?)spu.Id into spuJoin
            from spu in spuJoin.DefaultIfEmpty()
            join wh in warehouses on a.WarehouseId equals (long?)wh.Id into whJoin
            from wh in whJoin.DefaultIfEmpty()
            where a.ProductType == productType
            where a.FinishedTime >= start
            where a.FinishedTime <= end
            where spuId == null || a.SpuId == spuId.Value
            where warehouseId == null || a.WarehouseId == warehouseId.Value
            select new LogSkuProjection
            {
                SpuId = a.SpuId,
                SkuId = a.SkuId,
                WarehouseId = a.WarehouseId,
                SpuCode = spu == null ? null : spu.Code,
                SpuName = spu == null ? null : spu.Name,
                WarehouseCode = wh == null ? null : wh.Code,
                WarehouseName = wh == null ? null : wh.Name,
                Qty = a.Qty,
                SkuAttributes = a.SkuAttributes,
                StockActionOrderType = a.StockActionOrderType,
                BusinessType = a.BusinessType,
                CompanyCode = co == null ? null : co.Code,
            };

        if (isCustomerCode)
        {
            baseQuery = baseQuery.Where(x => x.CompanyCode == type && x.StockActionOrderType == TypeLeave);
        }
        else
        {
            baseQuery = baseQuery.Where(x => x.BusinessType == type);
            if (customerCodes.Count > 0)
            {
                // 对齐 Java: a.StockActionOrderType != 'LeaveStockOrder' OR co.Code NOT IN (客户代码)
                baseQuery = baseQuery.Where(x => x.StockActionOrderType != TypeLeave
                    || (x.CompanyCode != null && !customerCodes.Contains(x.CompanyCode)));
            }
        }

        List<LogSkuProjection> rows = await baseQuery.ToListAsync(cancellationToken);

        return [.. rows
            .GroupBy(x => new
            {
                x.SpuId,
                x.SkuId,
                x.WarehouseId,
                x.SpuCode,
                x.SpuName,
                x.WarehouseCode,
                x.WarehouseName,
                Attributes = AttributesKey(x.SkuAttributes),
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
                SkuAttributes = g.First().SkuAttributes,
                Qty = g.Sum(x => x.Qty ?? 0d),
            })];
    }

    /// <summary>
    /// 钻取: SKU 级期初/期末净变化
    /// </summary>
    private async Task<List<SkuChangeRow>> GetOpeningEndingSkuInfoListAsync(
        string productType,
        DateTime? date,
        long? spuId,
        long? warehouseId,
        CancellationToken cancellationToken)
    {
        // 与 Java 一致: FinishedTime >= NULL 结果集为空
        if (date is null)
        {
            return [];
        }

        DateTime target = date.Value;
        MXERPDbContext dbContext = DbContext;
        IQueryable<StockActionLogView> logs = dbContext.Set<StockActionLogView>().AsNoTracking();

        var rows = await (
            from a in logs
            where a.ProductType == productType
            where a.FinishedTime >= target
            where spuId == null || a.SpuId == spuId.Value
            where warehouseId == null || a.WarehouseId == warehouseId.Value
            group a by new { a.SpuId, a.SkuId, a.WarehouseId } into g
            select new
            {
                g.Key.SpuId,
                g.Key.SkuId,
                g.Key.WarehouseId,
                Qty = g.Sum(x => x.StockActionOrderType == TypeEnter
                    ? -(x.Qty ?? 0d)
                    : x.StockActionOrderType == TypeLeave ? (x.Qty ?? 0d) : 0d),
            })
            .ToListAsync(cancellationToken);

        return [.. rows.Select(x => new SkuChangeRow(x.SpuId, x.SkuId, x.WarehouseId, x.Qty))];
    }

    /// <summary>
    /// SKU 当前库存列表(Sku INNER JOIN SpuStockView, LEFT JOIN Stock/Supplier/Warehouse)
    /// </summary>
    private async Task<List<SkuInfoDto>> GetSkuStockListAsync(
        string productType,
        long? spuId,
        long? warehouseId,
        List<string>? uniqueValues,
        CancellationToken cancellationToken)
    {
        MXERPDbContext dbContext = DbContext;
        IQueryable<Sku> skus = await _skuRepository.GetQueryableAsync();
        IQueryable<Spu> spus = await _spuRepository.GetQueryableAsync();
        IQueryable<Supplier> suppliers = await _supplierRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouses = await _warehouseRepository.GetQueryableAsync();
        IQueryable<SpuStockView> spuStocks = dbContext.Set<SpuStockView>().AsNoTracking();
        IQueryable<Stock> stocks = await _stockRepository.GetQueryableAsync();

        var rows = await (
            from sku in skus
            join ssv in spuStocks on sku.SpuId equals ssv.SpuId
            join spu in spus on sku.SpuId equals spu.Id
            join sup in suppliers on spu.SupplierId equals sup.Id into supplierJoin
            from sup in supplierJoin.DefaultIfEmpty()
            join wh in warehouses on ssv.WarehouseId equals wh.Id into warehouseJoin
            from wh in warehouseJoin.DefaultIfEmpty()
            join sk in stocks on new { SkuId = sku.Id, ssv.WarehouseId } equals new { sk.SkuId, sk.WarehouseId } into stockJoin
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
                g.Key.SupplierCode,
                g.Key.SupplierOldCode,
                g.Key.SupplierName,
                g.Key.WarehouseCode,
                g.Key.WarehouseName,
                Qty = g.Sum(x => x.sk == null ? 0d : (x.sk.Qty)),
            })
            .ToListAsync(cancellationToken);

        // KeyAttributes 是 JSON 列, 不能进 GROUP BY, 单独按 SkuId 回填
        List<long> skuIds = [.. rows.Select(x => x.SkuId).Distinct()];
        Dictionary<long, SortedDictionary<string, object?>?> attributes = skuIds.Count == 0
            ? []
            : await (await _skuRepository.GetQueryableAsync())
                .Where(x => skuIds.Contains(x.Id))
                .Select(x => new { x.Id, x.KeyAttributes })
                .ToDictionaryAsync(x => x.Id, x => x.KeyAttributes, cancellationToken);

        HashSet<string>? uniqueSet = uniqueValues is { Count: > 0 }
            ? [.. uniqueValues]
            : null;

        List<SkuInfoDto> result = [];
        foreach (var row in rows)
        {
            string uniqueKey = row.SpuId.ToString(CultureInfo.InvariantCulture) + "|" + row.WarehouseId.ToString(CultureInfo.InvariantCulture);
            if (uniqueSet is not null && !uniqueSet.Contains(uniqueKey))
            {
                continue;
            }

            result.Add(new SkuInfoDto
            {
                Id = row.SkuId,
                SkuId = row.SkuId,
                SpuId = row.SpuId,
                SpuCode = row.SpuCode,
                SpuName = row.SpuName,
                SupplierId = row.SupplierId,
                SupplierCode = row.SupplierCode,
                SupplierOldCode = row.SupplierOldCode,
                SupplierName = row.SupplierName,
                WarehouseId = row.WarehouseId,
                WarehouseCode = row.WarehouseCode,
                WarehouseName = row.WarehouseName,
                SkuAttributes = attributes.GetValueOrDefault(row.SkuId),
                Qty = row.Qty,
            });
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
        CancellationToken cancellationToken)
    {
        List<SkuChangeRow> changes = await GetOpeningEndingSkuInfoListAsync(productType, date, spuId, warehouseId, cancellationToken);
        Dictionary<string, double> changeMap = [];
        foreach (SkuChangeRow change in changes)
        {
            // Java 的 Collectors.toMap 遇到重复键取前者
            changeMap.TryAdd(SkuKey(change.SpuId, change.SkuId, change.WarehouseId), change.Qty);
        }

        List<SkuInfoDto> stocks = await GetSkuStockListAsync(productType, spuId, warehouseId, null, cancellationToken);
        foreach (SkuInfoDto stock in stocks)
        {
            stock.Qty += changeMap.GetValueOrDefault(SkuKey(stock.SpuId, stock.SkuId, stock.WarehouseId), 0d);
        }

        return stocks;
    }

    /// <summary>
    /// 期初/期末映射: key=skuId:warehouseId, value=当前库存 + 净变化
    /// </summary>
    private async Task<Dictionary<string, double>> BuildOpeningEndingMapAsync(
        List<SkuInfoDto> stocks,
        string productType,
        DateTime? date,
        long? spuId,
        long? warehouseId,
        CancellationToken cancellationToken)
    {
        List<SkuChangeRow> changes = await GetOpeningEndingSkuInfoListAsync(productType, date, spuId, warehouseId, cancellationToken);
        Dictionary<string, double> changeMap = [];
        foreach (SkuChangeRow change in changes)
        {
            changeMap.TryAdd(SkuKey(change.SpuId, change.SkuId, change.WarehouseId), change.Qty);
        }

        Dictionary<string, double> result = [];
        foreach (SkuInfoDto stock in stocks)
        {
            string fullKey = SkuKey(stock.SpuId, stock.SkuId, stock.WarehouseId);
            string shortKey = ShortSkuKey(stock.SkuId, stock.WarehouseId);
            result[shortKey] = stock.Qty + changeMap.GetValueOrDefault(fullKey, 0d);
        }

        return result;
    }

    /// <summary>
    /// 按字典值加载 SKU 数量映射: key=skuId:warehouseId
    /// </summary>
    private async Task<Dictionary<string, double>> LoadQtyMapAsync(
        ExportSpuStockActionLogStatisticsDetailQuery query,
        string type,
        CancellationToken cancellationToken)
    {
        GetSpuStockActionLogStatisticsSkuInfosQuery skuQuery = new(
            query.ProductType,
            type,
            query.SpuId,
            query.WarehouseId,
            query.CreatedOnStart,
            query.CreatedOnEnd);

        List<SkuInfoDto> skuInfos = await GetSkuInfosAsync(skuQuery, cancellationToken);

        Dictionary<string, double> result = [];
        foreach (SkuInfoDto sku in skuInfos)
        {
            result[ShortSkuKey(sku.SkuId, sku.WarehouseId)] = sku.Qty;
        }

        return result;
    }

    /// <summary>
    /// 加载字典项(按分类)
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

    // ==================== 导出行组装 ====================

    /// <summary>
    /// 构造成品 sheet 行
    /// </summary>
    private static List<Dictionary<string, object?>> BuildEndProductRows(
        List<SkuInfoDto> warehouseStocks,
        long warehouseId,
        Dictionary<string, double> openingMap,
        Dictionary<string, double> endingMap,
        List<DictItem> enterItems,
        List<DictItem> customerItems,
        List<DictItem> leaveItems,
        Dictionary<string, Dictionary<string, double>> enterQtyMaps,
        Dictionary<string, Dictionary<string, double>> customerQtyMaps,
        Dictionary<string, Dictionary<string, double>> leaveQtyMaps)
    {
        List<Dictionary<string, object?>> rows = [];

        foreach (SkuInfoDto stock in warehouseStocks)
        {
            Dictionary<string, object?> row = [];
            string skuKey = ShortSkuKey(stock.SkuId, warehouseId);

            row["供应商代码"] = stock.SupplierCode ?? string.Empty;
            row["产品代码"] = stock.SpuCode ?? string.Empty;
            row["产品名称"] = stock.SpuName ?? string.Empty;
            row["SPH"] = GetSkuAttr(stock, "SPH");
            row["CYL"] = GetSkuAttr(stock, "CYL");
            row["期初库存"] = (int)openingMap.GetValueOrDefault(skuKey, 0d);
            row["期末库存"] = (int)endingMap.GetValueOrDefault(skuKey, 0d);

            foreach (DictItem item in enterItems)
            {
                row[item.Label] = QtyOf(enterQtyMaps, item.Value, skuKey);
            }

            foreach (DictItem item in customerItems)
            {
                row[item.Label] = QtyOf(customerQtyMaps, item.Value, skuKey);
            }

            foreach (DictItem item in leaveItems)
            {
                row[item.Label] = QtyOf(leaveQtyMaps, item.Value, skuKey);
            }

            rows.Add(row);
        }

        return rows;
    }

    /// <summary>
    /// 构造半成品 sheet 行(按 SpuId + Diameter + Base + Add 分组, 按 EyeType 展开列)
    /// </summary>
    private static List<Dictionary<string, object?>> BuildSemiProductRows(
        List<SkuInfoDto> warehouseStocks,
        long warehouseId,
        Dictionary<string, double> openingMap,
        Dictionary<string, double> endingMap,
        List<DictItem> enterItems,
        List<DictItem> customerItems,
        List<DictItem> leaveItems,
        Dictionary<string, Dictionary<string, double>> enterQtyMaps,
        Dictionary<string, Dictionary<string, double>> customerQtyMaps,
        Dictionary<string, Dictionary<string, double>> leaveQtyMaps)
    {
        List<SemiKey> semiKeys = [.. warehouseStocks
            .Select(x => new SemiKey(
                x.SupplierCode ?? string.Empty,
                x.SupplierOldCode ?? string.Empty,
                x.SpuId,
                x.SpuCode ?? string.Empty,
                x.SpuName ?? string.Empty,
                GetIntSkuAttr(x, "Diameter"),
                GetIntSkuAttr(x, "Base"),
                GetIntSkuAttr(x, "Add")))
            .Distinct()
            .OrderBy(x => x.SpuCode, StringComparer.Ordinal)
            .ThenBy(x => x.Base)
            .ThenBy(x => x.Diameter)
            .ThenBy(x => x.Add)];

        List<Dictionary<string, object?>> rows = [];

        foreach (SemiKey key in semiKeys)
        {
            Dictionary<string, object?> row = [];
            row["供应商代码"] = key.SupplierCode;
            row["供应商旧代码"] = key.SupplierOldCode;
            row["产品代码"] = key.SpuCode;
            row["产品名称"] = key.SpuName;
            row["Diameter"] = key.Diameter;
            row["Base"] = key.Base;
            row["Add"] = key.Add;

            foreach (string eyeType in EyeTypeCodes)
            {
                // 找该 (SpuId, Diameter, Base, Add, EyeType) 对应的 SKU
                long? skuId = warehouseStocks
                    .Where(x => Nullable.Equals(x.SpuId, key.SpuId)
                        && string.Equals(GetSkuAttr(x, "EyeType"), eyeType, StringComparison.Ordinal)
                        && GetIntSkuAttr(x, "Diameter") == key.Diameter
                        && GetIntSkuAttr(x, "Base") == key.Base
                        && GetIntSkuAttr(x, "Add") == key.Add)
                    .Select(x => x.SkuId)
                    .FirstOrDefault();

                string skuKey = ShortSkuKey(skuId, warehouseId);

                row["期初库存" + eyeType] = (int)openingMap.GetValueOrDefault(skuKey, 0d);
                row["期末库存" + eyeType] = (int)endingMap.GetValueOrDefault(skuKey, 0d);

                foreach (DictItem item in enterItems)
                {
                    row[item.Label + eyeType] = QtyOf(enterQtyMaps, item.Value, skuKey);
                }

                foreach (DictItem item in customerItems)
                {
                    row[item.Label + eyeType] = QtyOf(customerQtyMaps, item.Value, skuKey);
                }

                foreach (DictItem item in leaveItems)
                {
                    row[item.Label + eyeType] = QtyOf(leaveQtyMaps, item.Value, skuKey);
                }
            }

            rows.Add(row);
        }

        return rows;
    }

    /// <summary>
    /// 构造导出列顺序(对齐 Java writeMapSheet 的 keySet 顺序: 固定列 + 按眼别展开)
    /// </summary>
    private static List<string> BuildHeaders(
        bool isEndProduct,
        List<DictItem> enterItems,
        List<DictItem> customerItems,
        List<DictItem> leaveItems)
    {
        List<string> headers = [];
        foreach (string header in isEndProduct ? EndProductFixedHeaders : SemiProductFixedHeaders)
        {
            AddHeader(headers, header);
        }

        if (isEndProduct)
        {
            foreach (DictItem item in enterItems)
            {
                AddHeader(headers, item.Label);
            }

            foreach (DictItem item in customerItems)
            {
                AddHeader(headers, item.Label);
            }

            foreach (DictItem item in leaveItems)
            {
                AddHeader(headers, item.Label);
            }

            return headers;
        }

        foreach (string eyeType in EyeTypeCodes)
        {
            AddHeader(headers, "期初库存" + eyeType);
            AddHeader(headers, "期末库存" + eyeType);

            foreach (DictItem item in enterItems)
            {
                AddHeader(headers, item.Label + eyeType);
            }

            foreach (DictItem item in customerItems)
            {
                AddHeader(headers, item.Label + eyeType);
            }

            foreach (DictItem item in leaveItems)
            {
                AddHeader(headers, item.Label + eyeType);
            }
        }

        return headers;
    }

    /// <summary>
    /// 追加列名(去重, 保留首次出现顺序)
    /// </summary>
    private static void AddHeader(List<string> headers, string header)
    {
        if (!headers.Contains(header, StringComparer.Ordinal))
        {
            headers.Add(header);
        }
    }

    // ==================== 私有工具 ====================

    /// <summary>
    /// 客户代码字典分类: 成品/半成品各一套
    /// </summary>
    private static string GetCustomerCategory(string productType)
    {
        return string.Equals(productType, EndProductType, StringComparison.Ordinal)
            ? DictEndProductCustomer
            : DictSemiProductCustomer;
    }

    /// <summary>
    /// 取数量映射里的值, 缺失按 0
    /// </summary>
    private static double QtyOf(Dictionary<string, Dictionary<string, double>> qtyMaps, string value, string skuKey)
    {
        return qtyMaps.TryGetValue(value, out Dictionary<string, double>? map)
            ? map.GetValueOrDefault(skuKey, 0d)
            : 0d;
    }

    /// <summary>
    /// 库存 key: spuId:warehouseId
    /// </summary>
    private static string StockKey(long? spuId, long? warehouseId)
    {
        return Format(spuId) + ":" + Format(warehouseId);
    }

    /// <summary>
    /// SKU key: spuId:skuId:warehouseId
    /// </summary>
    private static string SkuKey(long? spuId, long? skuId, long? warehouseId)
    {
        return Format(spuId) + ":" + Format(skuId) + ":" + Format(warehouseId);
    }

    /// <summary>
    /// 短 SKU key: skuId:warehouseId
    /// </summary>
    private static string ShortSkuKey(long? skuId, long? warehouseId)
    {
        return Format(skuId) + ":" + Format(warehouseId);
    }

    /// <summary>
    /// 与 Java 字符串拼接一致: null 输出 "null"
    /// </summary>
    private static string Format(long? value)
    {
        return value is null ? "null" : value.Value.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// 取 SKU 属性(大小写不敏感, 对齐 SQL JSON_VALUE 行为)
    /// </summary>
    private static string GetSkuAttr(SkuInfoDto sku, string key)
    {
        if (sku.SkuAttributes is null)
        {
            return string.Empty;
        }

        foreach (KeyValuePair<string, object?> pair in sku.SkuAttributes)
        {
            if (string.Equals(pair.Key, key, StringComparison.OrdinalIgnoreCase))
            {
                return pair.Value?.ToString() ?? string.Empty;
            }
        }

        return string.Empty;
    }

    /// <summary>
    /// 取 SKU 整型属性, 转换失败按 0
    /// </summary>
    private static int GetIntSkuAttr(SkuInfoDto sku, string key)
    {
        string text = GetSkuAttr(sku, key).Trim();
        return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value) ? value : 0;
    }

    /// <summary>
    /// 属性字典的稳定字符串(用于内存分组)
    /// </summary>
    private static string AttributesKey(SortedDictionary<string, object?>? attributes)
    {
        if (attributes is null || attributes.Count == 0)
        {
            return string.Empty;
        }

        return string.Join(",", attributes.Select(x => x.Key + "=" + (x.Value?.ToString() ?? string.Empty)));
    }

    // ==================== 内部类型 ====================

    /// <summary>
    /// 库存主数据行
    /// </summary>
    private sealed record SpuStockRow(
        long SpuId,
        string? SpuCode,
        string? SpuName,
        string? SupplierCode,
        string? SupplierOldCode,
        long WarehouseId,
        string? WarehouseCode,
        string? WarehouseName,
        double Qty);

    /// <summary>
    /// 分组汇总行
    /// </summary>
    private sealed record GroupRow(
        string? StockActionOrderType,
        string? BusinessType,
        string? CompanyCode,
        long? SpuId,
        long? WarehouseId,
        double Qty);

    /// <summary>
    /// SKU 净变化行
    /// </summary>
    private sealed record SkuChangeRow(long? SpuId, long? SkuId, long? WarehouseId, double Qty);

    /// <summary>
    /// 字典项
    /// </summary>
    private sealed record DictItem(string Value, string Label);

    /// <summary>
    /// 半成品分组 key
    /// </summary>
    private sealed record SemiKey(
        string SupplierCode,
        string SupplierOldCode,
        long? SpuId,
        string SpuCode,
        string SpuName,
        int Diameter,
        int Base,
        int Add);

    /// <summary>
    /// 出入库流水投影
    /// </summary>
    private sealed class LogSkuProjection
    {
        /// <summary>
        /// 产品Id
        /// </summary>
        public long? SpuId { get; set; }

        /// <summary>
        /// SkuId
        /// </summary>
        public long? SkuId { get; set; }

        /// <summary>
        /// 仓库Id
        /// </summary>
        public long? WarehouseId { get; set; }

        /// <summary>
        /// 产品代码
        /// </summary>
        public string? SpuCode { get; set; }

        /// <summary>
        /// 产品名称
        /// </summary>
        public string? SpuName { get; set; }

        /// <summary>
        /// 仓库代码
        /// </summary>
        public string? WarehouseCode { get; set; }

        /// <summary>
        /// 仓库名称
        /// </summary>
        public string? WarehouseName { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public double? Qty { get; set; }

        /// <summary>
        /// Sku属性
        /// </summary>
        public SortedDictionary<string, object?>? SkuAttributes { get; set; }

        /// <summary>
        /// 出入库类型
        /// </summary>
        public string? StockActionOrderType { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        public string? BusinessType { get; set; }

        /// <summary>
        /// 公司代码
        /// </summary>
        public string? CompanyCode { get; set; }
    }
}
