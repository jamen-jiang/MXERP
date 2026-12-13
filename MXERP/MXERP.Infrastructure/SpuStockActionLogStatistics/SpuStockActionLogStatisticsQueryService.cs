using Microsoft.EntityFrameworkCore;
using MXERP.Application.Common.Dtos;
using MXERP.Application.SpuStockActionLogStatistics.Queries;
using MXERP.Domain.Companies;
using MXERP.Domain.Dictionaries;
using MXERP.Domain.Spus;
using MXERP.Domain.SpuStockActionLogs;
using MXERP.Domain.SpuStocks;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Warehouses;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.EntityFrameworkCore;

namespace MXERP.Infrastructure.SpuStockActionLogStatistics;

/// <summary>
/// 出入库统计汇总查询服务。
/// </summary>
[ScopedService]
public sealed class SpuStockActionLogStatisticsQueryService
    : ISpuStockActionLogStatisticsQueryService
{
    private const string TypeEnter = "EnterStockOrder";
    private const string TypeLeave = "LeaveStockOrder";
    private const string DictEnterBusinessType = "EnterStockBusinessType";
    private const string DictLeaveBusinessType = "LeaveStockBusinessType";

    private readonly MXERPReadOnlyDbContext _context;
    private readonly SpuStockActionLogStatisticsDetailService _detailService;
    private readonly SpuStockActionLogStatisticsExporter _exporter;


    public SpuStockActionLogStatisticsQueryService(MXERPReadOnlyDbContext dbContext)
    {
        _context = dbContext;
        _detailService = new SpuStockActionLogStatisticsDetailService(dbContext);
        _exporter = new SpuStockActionLogStatisticsExporter(_detailService);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SpuStockActionLogStatisticsDto>> GetPageAsync(
        GetPageSpuStockActionLogStatisticsQuery query,
        CancellationToken cancellationToken = default
    )
    {
        // 1. 主数据: 对齐 Java 的 ORDER BY spu.Code, wh.Code
        List<SpuStockRow> rows = await LoadStockRowsAsync(
            query.ProductType,
            query.SpuId,
            query.WarehouseId,
            cancellationToken
        );
        rows =
        [
            .. rows.OrderBy(x => x.SpuCode ?? string.Empty, StringComparer.Ordinal)
                .ThenBy(x => x.WarehouseCode ?? string.Empty, StringComparer.Ordinal),
        ];

        int totalCount = rows.Count;
        int pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        int pageSize = query.PageSize < 1 ? 10 : query.PageSize;
        List<SpuStockRow> pageRows = [.. rows.Skip((pageIndex - 1) * pageSize).Take(pageSize)];

        if (pageRows.Count == 0)
        {
            return new PagedResultDto<SpuStockActionLogStatisticsDto>(totalCount, []);
        }

        List<SpuStockActionLogStatisticsDto> records = await AssembleAsync(
            query,
            pageRows,
            cancellationToken
        );
        return new PagedResultDto<SpuStockActionLogStatisticsDto>(totalCount, records);
    }

    /// <inheritdoc />
    public Task<List<SkuInfoDto>> GetSkuInfosAsync(
        GetSpuStockActionLogStatisticsSkuInfosQuery query,
        CancellationToken cancellationToken = default
    )
    {
        return _detailService.GetSkuInfosAsync(query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<List<SpuStockActionLogStatisticsExportSheet>> GetDetailSheetsAsync(
        ExportSpuStockActionLogStatisticsDetailQuery query,
        CancellationToken cancellationToken = default
    )
    {
        return _exporter.GetDetailSheetsAsync(query, cancellationToken);
    }

    // ==================== 主数据 ====================

    /// <summary>
    /// 加载库存主数据: SpuStockView + Spu + Supplier + Warehouse
    /// </summary>
    private async Task<List<SpuStockRow>> LoadStockRowsAsync(
        string productType,
        long? spuId,
        long? warehouseId,
        CancellationToken cancellationToken
    )
    {
        MXERPReadOnlyDbContext dbContext = _context;
        IQueryable<SpuStockView> stockQueryable = dbContext.Set<SpuStockView>();
        IQueryable<Spu> spuQueryable = _context.Set<Spu>();
        IQueryable<Supplier> supplierQueryable = _context.Set<Supplier>();
        IQueryable<Warehouse> warehouseQueryable = _context.Set<Warehouse>();

        return await (
            from stock in stockQueryable
            where stock.ProductType == productType
            where spuId == null || stock.SpuId == spuId.Value
            where warehouseId == null || stock.WarehouseId == warehouseId.Value
            join spu in spuQueryable on stock.SpuId equals spu.Id
            join supplier in supplierQueryable
                on spu.SupplierId equals supplier.Id
                into supplierJoin
            from supplier in supplierJoin.DefaultIfEmpty()
            join warehouse in warehouseQueryable
                on stock.WarehouseId equals warehouse.Id
                into warehouseJoin
            from warehouse in warehouseJoin.DefaultIfEmpty()
            select new SpuStockRow(
                stock.SpuId,
                spu.Code,
                spu.Name,
                spu.IsDisabled,
                supplier == null ? null : supplier.Code,
                supplier == null ? null : supplier.OldCode,
                stock.WarehouseId,
                warehouse == null ? null : warehouse.Code,
                warehouse == null ? null : warehouse.Name,
                stock.Qty
            )
        ).ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 组装分页响应
    /// </summary>
    private async Task<List<SpuStockActionLogStatisticsDto>> AssembleAsync(
        GetPageSpuStockActionLogStatisticsQuery query,
        List<SpuStockRow> views,
        CancellationToken cancellationToken
    )
    {
        Dictionary<(long? SpuId, long? WarehouseId), double> openingMap =
            await GetOpeningEndingMapAsync(
                query.ProductType,
                query.FinishedTimeStart,
                query.SpuId,
                query.WarehouseId,
                cancellationToken
            );
        Dictionary<(long? SpuId, long? WarehouseId), double> endingMap =
            await GetOpeningEndingMapAsync(
                query.ProductType,
                query.FinishedTimeEnd,
                query.SpuId,
                query.WarehouseId,
                cancellationToken
            );

        List<GroupRow> logs = await GetGroupListAsync(query, cancellationToken);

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
        List<string> customerValues = [.. customerItems.Select(x => x.Value)];

        var records = new List<SpuStockActionLogStatisticsDto>(views.Count);
        foreach (SpuStockRow view in views)
        {
            var row = new SpuStockActionLogStatisticsDto()
            {
                SpuId = view.SpuId,
                SpuCode = view.SpuCode,
                SpuName = view.SpuName,
                SupplierCode = view.SupplierCode,
                SupplierOldCode =
                    view.SpuIsDisabled && !string.IsNullOrEmpty(view.SupplierOldCode)
                        ? "停订-" + view.SupplierOldCode
                        : view.SupplierOldCode,
                WarehouseId = view.WarehouseId,
                WarehouseCode = view.WarehouseCode,
                WarehouseName = view.WarehouseName,
            };

            int currentQty = (int)view.Qty;
            row.Opening =
                currentQty + (int)openingMap.GetValueOrDefault((view.SpuId, view.WarehouseId), 0d);
            row.Ending =
                currentQty + (int)endingMap.GetValueOrDefault((view.SpuId, view.WarehouseId), 0d);

            List<GroupRow> rowLogs =
            [
                .. logs.Where(x =>
                    Nullable.Equals(x.SpuId, view.SpuId)
                    && Nullable.Equals(x.WarehouseId, view.WarehouseId)
                ),
            ];

            foreach (DictionaryItem item in enterItems)
            {
                row.Dynamics[item.Value] = rowLogs
                    .Where(x =>
                        string.Equals(x.StockActionOrderType, TypeEnter, StringComparison.Ordinal)
                        && string.Equals(item.Value, x.BusinessType, StringComparison.Ordinal)
                    )
                    .Sum(x => (int)x.Qty);
            }

            foreach (DictionaryItem item in customerItems)
            {
                row.Dynamics[item.Value] = rowLogs
                    .Where(x =>
                        string.Equals(x.StockActionOrderType, TypeLeave, StringComparison.Ordinal)
                        && string.Equals(item.Value, x.CompanyCode, StringComparison.Ordinal)
                    )
                    .Sum(x => (int)x.Qty);
            }

            foreach (DictionaryItem item in leaveItems)
            {
                row.Dynamics[item.Value] = rowLogs
                    .Where(x =>
                        string.Equals(x.StockActionOrderType, TypeLeave, StringComparison.Ordinal)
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

        return records;
    }

    // ==================== 视图查询 ====================

    /// <summary>
    /// 期初/期末(Spu + 仓库粒度): 某时间点之后的净变化
    /// </summary>
    private async Task<
        Dictionary<(long? SpuId, long? WarehouseId), double>
    > GetOpeningEndingMapAsync(
        string productType,
        DateTime? date,
        long? spuId,
        long? warehouseId,
        CancellationToken cancellationToken
    )
    {
        // 与 Java 一致: MyBatis 生成 FinishedTime >= NULL, 结果集为空
        if (date is null)
        {
            return [];
        }

        DateTime target = date.Value;
        MXERPReadOnlyDbContext dbContext = _context;
        IQueryable<SpuStockActionLogView> logs = dbContext.Set<SpuStockActionLogView>();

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
                Qty = g.Sum(x =>
                    x.StockActionOrderType == TypeEnter ? -(x.Qty ?? 0d)
                    : x.StockActionOrderType == TypeLeave ? (x.Qty ?? 0d)
                    : 0d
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
    /// 按 (类型, 业务类型, 公司代码, 产品, 仓库) 分组汇总
    /// </summary>
    private async Task<List<GroupRow>> GetGroupListAsync(
        GetPageSpuStockActionLogStatisticsQuery query,
        CancellationToken cancellationToken
    )
    {
        // 与 Java 一致: 时间区间任一为空, SQL 比较结果为未知, 结果集为空
        if (query.FinishedTimeStart is null || query.FinishedTimeEnd is null)
        {
            return [];
        }

        DateTime start = query.FinishedTimeStart.Value;
        DateTime end = query.FinishedTimeEnd.Value;
        long? spuId = query.SpuId;
        long? warehouseId = query.WarehouseId;

        MXERPReadOnlyDbContext dbContext = _context;
        IQueryable<SpuStockActionLogView> logs = dbContext.Set<SpuStockActionLogView>();
        IQueryable<Company> companies = _context.Set<Company>();

        var rows = await (
            from a in logs
            join co in companies on a.CompanyId equals (long?)co.Id into companyJoin
            from co in companyJoin.DefaultIfEmpty()
            where a.ProductType == query.ProductType
            where a.FinishedTime >= start
            where a.FinishedTime <= end
            where spuId == null || a.SpuId == spuId.Value
            where warehouseId == null || a.WarehouseId == warehouseId.Value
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
                Qty = g.Sum(x => x.Qty ?? 0d),
            }
        ).ToListAsync(cancellationToken);

        return
        [
            .. rows.Select(x => new GroupRow(
                x.StockActionOrderType,
                x.BusinessType,
                x.CompanyCode,
                x.SpuId,
                x.WarehouseId,
                x.Qty
            )),
        ];
    }

    // ==================== 内部类型 ====================

    /// <summary>
    /// 库存主数据行
    /// </summary>
    private sealed record SpuStockRow(
        long SpuId,
        string? SpuCode,
        string? SpuName,
        bool SpuIsDisabled,
        string? SupplierCode,
        string? SupplierOldCode,
        long WarehouseId,
        string? WarehouseCode,
        string? WarehouseName,
        double Qty
    );

    /// <summary>
    /// 分组汇总行
    /// </summary>
    private sealed record GroupRow(
        string? StockActionOrderType,
        string? BusinessType,
        string? CompanyCode,
        long? SpuId,
        long? WarehouseId,
        double Qty
    );
}
