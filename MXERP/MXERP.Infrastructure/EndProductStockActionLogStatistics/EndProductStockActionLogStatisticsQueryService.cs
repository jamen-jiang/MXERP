using MXERP.Application.Common.Dtos;
using MXERP.Application.EndProductStockActionLogStatistics.Queries;
using MXERP.Infrastructure.EFCore;

using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.EndProductStockActionLogStatistics;

/// <summary>
/// 成品出入库记录统计查询服务。
/// </summary>
[ScopedService]
public sealed class EndProductStockActionLogStatisticsQueryService : IEndProductStockActionLogStatisticsQueryService
{
    private const string TypeEnter = "EnterStockOrder";
    private const string TypeLeave = "LeaveStockOrder";
    private const string DictEnterBusinessType = "EnterStockBusinessType";
    private const string DictLeaveBusinessType = "LeaveStockBusinessType";

    private readonly EndProductStockActionLogStatisticsDetailService _detailService;
    private readonly EndProductStockActionLogStatisticsExporter _exporter;

    /// <summary>
    /// 构造器。
    /// </summary>
    public EndProductStockActionLogStatisticsQueryService(MXERPReadOnlyDbContext dbContext)
    {
        _detailService = new EndProductStockActionLogStatisticsDetailService(dbContext);
        _exporter = new EndProductStockActionLogStatisticsExporter(dbContext, _detailService);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<EndProductStockActionLogStatisticsDto>> GetPageAsync(
        GetPageEndProductStockActionLogStatisticsQuery query,
        CancellationToken cancellationToken = default)
    {
        // 1. 成品主数据: 按 (SpuId, 度数类型) 去重, 排序对齐 Java 的 ORDER BY l.SpuCode, l.DegreesType
        List<EndProductRow> rows = await _detailService.LoadEndProductRowsAsync(query.SpuId, cancellationToken);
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
        return await _exporter.GetExportSheetsAsync(query, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SkuInfoDto>> GetSkuInfosAsync(
        GetEndProductStockActionLogStatisticsSkuInfosQuery query,
        CancellationToken cancellationToken = default)
    {
        return await _detailService.GetSkuInfosAsync(query, cancellationToken);
    }

    /// <summary>
    /// 组装统计响应列表(分页用, dynamics 的 key 用字典值)
    /// </summary>
    private async Task<List<EndProductStockActionLogStatisticsDto>> AssembleAsync(
        EndProductStockActionLogStatisticsRequest query,
        List<EndProductRow> rows,
        CancellationToken cancellationToken)
    {
        Dictionary<string, double> currentStockMap = await _detailService.GetCurrentStockMapAsync(query.SpuId, cancellationToken);
        Dictionary<string, double> changeMap = await _detailService.GetChangeMapAsync(query.SpuId, query.FinishedTimeEnd, cancellationToken);
        List<GroupRow> logs = await _detailService.GetGroupListAsync(query, cancellationToken);
        List<DictItem> enterItems = await _detailService.LoadDictItemsAsync(DictEnterBusinessType, cancellationToken);
        List<DictItem> leaveItems = await _detailService.LoadDictItemsAsync(DictLeaveBusinessType, cancellationToken);

        var records = new List<EndProductStockActionLogStatisticsDto>(rows.Count);
        foreach (EndProductRow row in rows)
        {
            var dto = new EndProductStockActionLogStatisticsDto()
            {
                SpuId = row.SpuId,
                SupplierCode = row.SupplierCode,
                DegreesType = row.DegreesType,
                SpuCode = row.SpuCode + EndProductStockActionLogStatisticsDetailService.ResolveSuffix(row.DegreesType),
                SpuName = row.SpuName + EndProductStockActionLogStatisticsDetailService.ResolveSuffix(row.DegreesType),
            };

            // 库存 = 当前库存 + 结束时间之后的净变化
            string key = EndProductStockActionLogStatisticsDetailService.SpuKey(row.SpuId, row.DegreesType);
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

}

/// <summary>
/// 成品主数据行
/// </summary>
internal sealed record EndProductRow(
    long SpuId,
    long? SupplierId,
    string? SupplierCode,
    string SpuCode,
    string SpuName,
    string? Description,
    string DegreesType,
    string? Category);

/// <summary>
/// 分组汇总行
/// </summary>
internal sealed record GroupRow(
    string? SpuCode,
    string? StockActionOrderType,
    string? BusinessType,
    string? DegreesType,
    double Qty);

/// <summary>
/// 字典项
/// </summary>
internal sealed record DictItem(string Value, string Label);
