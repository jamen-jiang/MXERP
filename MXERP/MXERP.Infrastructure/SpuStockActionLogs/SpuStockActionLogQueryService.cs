using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.SpuStockActionLogs.Queries;
using MXERP.Application.Summarys;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.EntityFrameworkCore;

namespace MXERP.Infrastructure.SpuStockActionLogs;

/// <summary>
/// 产品出入库记录查询服务
/// </summary>
/// <remarks>
/// 数据来自数据库视图 SpuStockActionLogView(db/migration/R__create_SpuStockActionLogView.sql)。
/// 查询走只读上下文的组合视图, 由 Mapster 投影成 DTO。
/// </remarks>
[ScopedService]
public sealed class SpuStockActionLogQueryService : ISpuStockActionLogQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="dbContext">只读数据库上下文</param>
    public SpuStockActionLogQueryService(MXERPReadOnlyDbContext dbContext)
    {
        _context = dbContext;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SpuStockActionLogDto>> GetPageAsync(
        GetPageSpuStockActionLogsQuery query,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(query);

        var projected = _context
            .SpuStockActionLogSummary.WhereIf(
                !query.ProductType.IsNullOrWhiteSpace(),
                x => x.SpuStockActionLogView.ProductType == query.ProductType
            )
            .WhereIf(
                !query.StockActionOrderType.IsNullOrWhiteSpace(),
                x => x.SpuStockActionLogView.StockActionOrderType == query.StockActionOrderType
            )
            .WhereIf(
                !query.StockActionOrderNumber.IsNullOrWhiteSpace(),
                x =>
                    x.SpuStockActionLogView.StockActionOrderNumber.Contains(
                        query.StockActionOrderNumber!
                    )
            )
            .WhereIf(
                !query.RelationType.IsNullOrWhiteSpace(),
                x => x.SpuStockActionLogView.RelationType == query.RelationType
            )
            .WhereIf(
                !query.BusinessType.IsNullOrWhiteSpace(),
                x => x.SpuStockActionLogView.BusinessType == query.BusinessType
            )
            .WhereIf(query.StoreId.HasValue, x => x.SpuStockActionLogView.StoreId == query.StoreId)
            .WhereIf(
                query.CustomerGroupId.HasValue,
                x => x.SpuStockActionLogView.CustomerGroupId == query.CustomerGroupId
            )
            .WhereIf(query.SpuId.HasValue, x => x.SpuStockActionLogView.SpuId == query.SpuId)
            .WhereIf(
                query.WarehouseId.HasValue,
                x => x.SpuStockActionLogView.WarehouseId == query.WarehouseId
            )
            .WhereIf(
                !query.Creator.IsNullOrWhiteSpace(),
                x =>
                    x.SpuStockActionLogView.Finisher != null
                    && x.SpuStockActionLogView.Finisher.Contains(query.Creator!)
            )
            .WhereIf(
                query.FinishedTimeStart.HasValue,
                x => x.SpuStockActionLogView.FinishedTime >= query.FinishedTimeStart
            )
            .WhereIf(
                query.FinishedTimeEnd.HasValue,
                x => x.SpuStockActionLogView.FinishedTime <= query.FinishedTimeEnd
            )
            .WhereIf(
                query.SupplierId.HasValue,
                x => x.Spu != null && x.Spu.SupplierId == query.SupplierId.GetValueOrDefault()
            );

        int totalCount = await projected.CountAsync(cancellationToken);

        List<SpuStockActionLogDto> items = await projected
            .OrderByDescending(x => x.SpuStockActionLogView.FinishedTime)
            .PageBy(query)
            .ProjectToType<SpuStockActionLogDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SpuStockActionLogDto>(totalCount, items);
    }
}
