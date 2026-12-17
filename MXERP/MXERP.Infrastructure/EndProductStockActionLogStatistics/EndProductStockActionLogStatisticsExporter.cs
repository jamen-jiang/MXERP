using System.Data;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.EndProductStockActionLogStatistics.Queries;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.EndProductCodeConfigs;
using MXERP.Infrastructure.EFCore;

using Snow.EntityFrameworkCore;

namespace MXERP.Infrastructure.EndProductStockActionLogStatistics;

/// <summary>
/// 成品出入库统计导出。
/// </summary>
internal sealed class EndProductStockActionLogStatisticsExporter
{
    private const string TypeEnter = "EnterStockOrder";
    private const string TypeLeave = "LeaveStockOrder";
    private const string DictEnterBusinessType = "EnterStockBusinessType";
    private const string DictLeaveBusinessType = "LeaveStockBusinessType";

    private static readonly string[] FixedExportHeaders = ["供应商代码", "镜种代码", "镜种名称", "库存"];

    private readonly MXERPReadOnlyDbContext _context;
    private readonly EndProductStockActionLogStatisticsDetailService _detailService;


    public EndProductStockActionLogStatisticsExporter(
        MXERPReadOnlyDbContext dbContext,
        EndProductStockActionLogStatisticsDetailService detailService)
    {
        _context = dbContext;
        _detailService = detailService;
    }

    /// <summary>
    /// 生成成品出入库统计导出 sheet 列表
    /// </summary>
    /// <param name="query">导出查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>导出 sheet 列表</returns>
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
                Name = categoryCode,
                Table = BuildDataTable(categoryRows, shared),
            });
        }

        return sheets;
    }

    /// <summary>
    /// 加载导出用成品主数据: 内连成品代码配置(带出 Category), 按配置的 Sort / Id 排序
    /// </summary>
    private async Task<List<EndProductRow>> LoadExportRowsAsync(long? spuId, IReadOnlyList<string> spuCodes, CancellationToken cancellationToken)
    {
        List<EndProductRow> rows = await _detailService.LoadEndProductRowsAsync(spuId, cancellationToken);
        if (rows.Count == 0)
        {
            return rows;
        }

        IQueryable<EndProductCodeConfig> configQueryable = _context.Set<EndProductCodeConfig>();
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
    /// 加载导出公共数据(当前库存 / 净变化 / 明细分组 / 字典项)
    /// </summary>
    private async Task<ExportSharedData> LoadSharedDataAsync(
        EndProductStockActionLogStatisticsRequest query,
        CancellationToken cancellationToken)
    {
        return new ExportSharedData(
            await _detailService.GetCurrentStockMapAsync(query.SpuId, cancellationToken),
            await _detailService.GetChangeMapAsync(query.SpuId, query.FinishedTimeEnd, cancellationToken),
            await _detailService.GetGroupListAsync(query, cancellationToken),
            await _detailService.LoadDictItemsAsync(DictEnterBusinessType, cancellationToken),
            await _detailService.LoadDictItemsAsync(DictLeaveBusinessType, cancellationToken));
    }

    /// <summary>
    /// 组装为导出用的数据表(固定列用中文列名, 动态列直接用字典 label)
    /// </summary>
    private static DataTable BuildDataTable(List<EndProductRow> rows, ExportSharedData shared)
    {
        var table = new DataTable();
        foreach (string header in BuildExportHeaders(shared))
        {
            table.Columns.Add(header, typeof(object));
        }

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
        foreach (EndProductRow row in rows)
        {
            DataRow dataRow = table.NewRow();
            dataRow["供应商代码"] = row.SupplierCode ?? string.Empty;

            // 成品代码/名称加 +/- 后缀
            string suffix = EndProductStockActionLogStatisticsDetailService.ResolveSuffix(row.DegreesType);
            dataRow["镜种代码"] = (row.SpuCode ?? string.Empty) + suffix;
            dataRow["镜种名称"] = (row.SpuName ?? string.Empty) + suffix;

            // 库存 = 当前库存 + 结束时间之后的净变化(导出取整)
            string key = EndProductStockActionLogStatisticsDetailService.SpuKey(row.SpuId, row.DegreesType);
            double currentStock = shared.CurrentStockMap.TryGetValue(key, out double stock) ? stock : 0;
            double change = shared.ChangeMap.TryGetValue(key, out double delta) ? delta : 0;
            dataRow["库存"] = (int)(currentStock + change);

            // 该行明细按 类型:业务类型 汇总
            List<GroupRow> rowLogs = logsBySpu.TryGetValue(row.SpuCode + ":" + row.DegreesType, out List<GroupRow>? found) ? found : [];
            Dictionary<string, double> qtyByType = [];
            foreach (GroupRow log in rowLogs)
            {
                string typeKey = (log.StockActionOrderType ?? string.Empty) + ":" + (log.BusinessType ?? string.Empty);
                qtyByType[typeKey] = (qtyByType.TryGetValue(typeKey, out double sum) ? sum : 0) + log.Qty;
            }

            // 入库业务类型列(key 用 label)
            foreach (DictItem item in shared.EnterItems)
            {
                dataRow[item.Label] = qtyByType.TryGetValue(TypeEnter + ":" + item.Value, out double qty) ? qty : 0;
            }

            // 出库业务类型列(key 用 label)
            foreach (DictItem item in shared.LeaveItems)
            {
                dataRow[item.Label] = qtyByType.TryGetValue(TypeLeave + ":" + item.Value, out double qty) ? qty : 0;
            }

            table.Rows.Add(dataRow);
        }

        return table;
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
    /// 导出公共数据(与分类无关, 一次查询后复用)
    /// </summary>
    private sealed record ExportSharedData(
        Dictionary<string, double> CurrentStockMap,
        Dictionary<string, double> ChangeMap,
        List<GroupRow> Logs,
        List<DictItem> EnterItems,
        List<DictItem> LeaveItems);

}
