using System.Text.RegularExpressions;
using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.SpuStockActionLogs.Queries;
using MXERP.Application.StockActionLogs.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.Skus;
using MXERP.Domain.Spus;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.EntityFrameworkCore;

namespace MXERP.Infrastructure.StockActionLogs;

/// <summary>
/// 出入库记录查询服务
/// </summary>
/// <remarks>
/// 数据来自数据库视图 StockActionLogView(db/migration/R__create_StockActionLogView.sql)。
/// 视图没有 Id 列, 不能当实体登记仓储; 查询走只读上下文的 StockActionLogSummary 组合读取模型, 由 Mapster 投影成 DTO。
/// </remarks>
[ScopedService]
public sealed class StockActionLogQueryService : IStockActionLogQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="dbContext">只读数据库上下文</param>
    public StockActionLogQueryService(MXERPReadOnlyDbContext dbContext)
    {
        _context = dbContext;
    }

    /// <inheritdoc />
    public async Task<List<StockActionLogDto>> GetListAsync(
        GetSpuStockActionLogSkuInfosQuery query,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(query);

        var list = await _context
            .StockActionLogSummary.Where(x =>
                x.StockActionLogView.ProductType == query.ProductType
                && x.StockActionLogView.StockActionOrderType == query.StockActionOrderType
                && x.StockActionLogView.StockActionOrderId == query.StockActionOrderId
                && x.StockActionLogView.SpuId == query.SpuId
                && x.StockActionLogView.WarehouseId == query.WarehouseId
                && x.StockActionLogView.RelationType == query.RelationType
                && x.StockActionLogView.StoreId == query.StoreId
                && x.StockActionLogView.CustomerGroupId == query.CustomerGroupId
            )
            .OrderByDescending(x => x.StockActionLogView.FinishedTime)
            .ProjectToType<StockActionLogDto>()
            .ToListAsync(cancellationToken);
        return list;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<StockActionLogDto>> GetPageAsync(
        GetPageStockActionLogsQuery query,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(query);

        var filtered = _context
            .StockActionLogSummary.WhereIf(
                !query.ProductType.IsNullOrWhiteSpace(),
                x => x.StockActionLogView.ProductType == query.ProductType
            )
            .WhereIf(
                !query.StockActionOrderType.IsNullOrWhiteSpace(),
                x => x.StockActionLogView.StockActionOrderType == query.StockActionOrderType
            )
            .WhereIf(
                !query.StockActionOrderNumber.IsNullOrWhiteSpace(),
                x =>
                    x.StockActionLogView.StockActionOrderNumber.Contains(
                        query.StockActionOrderNumber!
                    )
            )
            .WhereIf(
                !query.RelationType.IsNullOrWhiteSpace(),
                x => x.StockActionLogView.RelationType == query.RelationType
            )
            .WhereIf(
                !query.BusinessType.IsNullOrWhiteSpace(),
                x => x.StockActionLogView.BusinessType == query.BusinessType
            )
            .WhereIf(query.SpuId.HasValue, x => x.StockActionLogView.SpuId == query.SpuId)
            .WhereIf(
                query.WarehouseId.HasValue,
                x => x.StockActionLogView.WarehouseId == query.WarehouseId
            )
            .WhereIf(
                !query.Creator.IsNullOrWhiteSpace(),
                x =>
                    x.StockActionLogView.Finisher != null
                    && x.StockActionLogView.Finisher.Contains(query.Creator!)
            )
            .WhereIf(
                query.FinishedTimeStart.HasValue,
                x => x.StockActionLogView.FinishedTime >= query.FinishedTimeStart
            )
            .WhereIf(
                query.FinishedTimeEnd.HasValue,
                x => x.StockActionLogView.FinishedTime <= query.FinishedTimeEnd
            )
            .WhereIf(query.SupplierId.HasValue, x => x.SkuSummary.Supplier.Id == query.SupplierId);

        int totalCount = await filtered.CountAsync(cancellationToken);

        var list = await filtered
            .OrderByDescending(x => x.StockActionLogView.FinishedTime)
            .PageBy(query)
            .ProjectToType<StockActionLogDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<StockActionLogDto>(totalCount, list);
    }
}
