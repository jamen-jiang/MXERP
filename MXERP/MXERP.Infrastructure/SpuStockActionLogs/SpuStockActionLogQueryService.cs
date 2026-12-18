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
    /// 当前只读数据库上下文。
    /// </summary>
    private MXERPReadOnlyDbContext DbContext => _context;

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

        MXERPReadOnlyDbContext dbContext = DbContext;

        string? stockActionOrderNumber = query.StockActionOrderNumber;
        string? creator = query.Creator;

        IQueryable<SpuStockActionLogDto> projected = dbContext
            .SpuStockActionLogSummary.WhereIf(!query.ProductType.IsNullOrWhiteSpace(), x =>
                x.SpuStockActionLogView.ProductType == query.ProductType
            )
            .WhereIf(!query.StockActionOrderType.IsNullOrWhiteSpace(), x =>
                x.SpuStockActionLogView.StockActionOrderType == query.StockActionOrderType
            )
            .WhereIf(!stockActionOrderNumber.IsNullOrWhiteSpace(), x =>
                x.SpuStockActionLogView.StockActionOrderNumber.Contains(stockActionOrderNumber!)
            )
            .WhereIf(!query.RelationType.IsNullOrWhiteSpace(), x =>
                x.SpuStockActionLogView.RelationType == query.RelationType
            )
            .WhereIf(!query.BusinessType.IsNullOrWhiteSpace(), x =>
                x.SpuStockActionLogView.BusinessType == query.BusinessType
            )
            .WhereIf(query.StoreId.HasValue, x => x.SpuStockActionLogView.StoreId == query.StoreId)
            .WhereIf(query.CustomerGroupId.HasValue, x =>
                x.SpuStockActionLogView.CustomerGroupId == query.CustomerGroupId
            )
            .WhereIf(query.SpuId.HasValue, x => x.SpuStockActionLogView.SpuId == query.SpuId)
            .WhereIf(query.WarehouseId.HasValue, x =>
                x.SpuStockActionLogView.WarehouseId == query.WarehouseId
            )
            .WhereIf(!creator.IsNullOrWhiteSpace(), x =>
                x.SpuStockActionLogView.Finisher != null
                && x.SpuStockActionLogView.Finisher.Contains(creator!)
            )
            .WhereIf(query.FinishedTimeStart.HasValue, x =>
                x.SpuStockActionLogView.FinishedTime >= query.FinishedTimeStart
            )
            .WhereIf(query.FinishedTimeEnd.HasValue, x =>
                x.SpuStockActionLogView.FinishedTime <= query.FinishedTimeEnd
            )
            .WhereIf(query.SupplierId.HasValue, x =>
                x.Spu != null && x.Spu.SupplierId == query.SupplierId.GetValueOrDefault()
            )
            .OrderByDescending(x => x.SpuStockActionLogView.FinishedTime)
            .ProjectToType<SpuStockActionLogDto>();

        int totalCount = await projected.CountAsync(cancellationToken);

        List<SpuStockActionLogDto> items = await projected
            .PageBy(query)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SpuStockActionLogDto>(totalCount, items);
    }
}
