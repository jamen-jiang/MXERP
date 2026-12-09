using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.SpuStockActionLogs.Queries;
using MXERP.Application.Views;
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
    public async Task<PagedResultDto<SpuStockActionLogDto>> GetPageAsync(GetPageSpuStockActionLogsQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        MXERPReadOnlyDbContext dbContext = DbContext;

        string? stockActionOrderNumber = query.StockActionOrderNumber;
        string? createdByName = query.CreatedByName;

        IQueryable<SpuStockActionLogDto> projected = dbContext.SpuStockActionLogView
            .WhereIf(!string.IsNullOrWhiteSpace(query.ProductType), x => x.ProductType == query.ProductType)
            .WhereIf(!string.IsNullOrWhiteSpace(query.StockActionOrderType), x => x.StockActionOrderType == query.StockActionOrderType)
            .WhereIf(!string.IsNullOrWhiteSpace(stockActionOrderNumber), x => x.StockActionOrderNumber.Contains(stockActionOrderNumber!))
            .WhereIf(!string.IsNullOrWhiteSpace(query.RelationType), x => x.RelationType == query.RelationType)
            .WhereIf(!string.IsNullOrWhiteSpace(query.BusinessType), x => x.BusinessType == query.BusinessType)
            .WhereIf(query.StoreId.HasValue, x => x.StoreId == query.StoreId)
            .WhereIf(query.CompanyId.HasValue, x => x.CompanyId == query.CompanyId)
            .WhereIf(query.SpuId.HasValue, x => x.SpuId == query.SpuId)
            .WhereIf(query.WarehouseId.HasValue, x => x.WarehouseId == query.WarehouseId)
            .WhereIf(!string.IsNullOrWhiteSpace(createdByName), x => x.FinishedByName != null && x.FinishedByName.Contains(createdByName!))
            .WhereIf(query.CreatedOnStart.HasValue, x => x.FinishedOn >= query.CreatedOnStart)
            .WhereIf(query.CreatedOnEnd.HasValue, x => x.FinishedOn <= query.CreatedOnEnd)
            .WhereIf(query.SupplierId.HasValue, x => x.Spu != null && x.Spu.SupplierId == query.SupplierId.GetValueOrDefault())
            .OrderByDescending(x => x.FinishedOn)
            .ProjectToType<SpuStockActionLogDto>();

        int totalCount = await projected.CountAsync(cancellationToken);

        List<SpuStockActionLogDto> items = await projected
            .PageBy(query)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SpuStockActionLogDto>(totalCount, items);
    }
}