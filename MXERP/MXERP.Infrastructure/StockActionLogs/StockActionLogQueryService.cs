using System.Text.RegularExpressions;
using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.StockActionLogs.Queries;
using MXERP.Application.SpuStockActionLogs.Queries;
using MXERP.Application.Views;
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
/// 视图没有 Id 列, 不能当实体登记仓储; 查询走只读上下文的 StockActionLogView 组合视图, 由 Mapster 投影成 DTO。
/// </remarks>
[ScopedService]
public sealed class StockActionLogQueryService : IStockActionLogQueryService
{
    /// <summary>
    /// Sku 属性键的合法字符, 用于拼接 JSON_VALUE 的路径, 防止注入
    /// </summary>
    private static readonly Regex AttributeKeyPattern = new("^[A-Za-z0-9_]+$", RegexOptions.Compiled);

    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 当前只读数据库上下文。
    /// </summary>
    private MXERPReadOnlyDbContext DbContext => _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="dbContext">只读数据库上下文</param>
    public StockActionLogQueryService(MXERPReadOnlyDbContext dbContext)
    {
        _context = dbContext;
    }

    /// <inheritdoc />
    public async Task<List<StockActionLogDto>> GetListAsync(GetSpuStockActionLogSkuInfosQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        MXERPReadOnlyDbContext dbContext = DbContext;

        IQueryable<StockActionLogView> logQueryable = dbContext.StockActionLogView.AsNoTracking();

        List<StockActionLogView> rows = await logQueryable
            .Where(x => x.ProductType == query.ProductType
                && x.StockActionOrderType == query.StockActionOrderType
                && x.StockActionOrderId == query.StockActionOrderId
                && x.SpuId == query.SpuId
                && x.WarehouseId == query.WarehouseId
                && x.RelationType == query.RelationType
                && x.StoreId == query.StoreId
                && x.CompanyId == query.CompanyId)
            .OrderByDescending(x => x.FinishedOn)
            .ToListAsync(cancellationToken);
        return rows.Adapt<List<StockActionLogDto>>();
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<StockActionLogDto>> GetPageAsync(GetPageStockActionLogsQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        MXERPReadOnlyDbContext dbContext = DbContext;

        IQueryable<StockActionLogView> logQueryable = await BuildSpecAttributesQueryableAsync(dbContext, query.SpecAttributes, cancellationToken);

        string? stockActionOrderNumber = query.StockActionOrderNumber;
        string? creator = query.Creator;

        IQueryable<Spu> spuQueryable = DbContext.Set<Spu>();

        IQueryable<StockActionLogView> filtered = logQueryable
            .WhereIf(!query.ProductType.IsNullOrWhiteSpace(), x => x.ProductType == query.ProductType)
            .WhereIf(!query.StockActionOrderType.IsNullOrWhiteSpace(), x => x.StockActionOrderType == query.StockActionOrderType)
            .WhereIf(!stockActionOrderNumber.IsNullOrWhiteSpace(), x => x.StockActionOrderNumber.Contains(stockActionOrderNumber!))
            .WhereIf(!query.RelationType.IsNullOrWhiteSpace(), x => x.RelationType == query.RelationType)
            .WhereIf(!query.BusinessType.IsNullOrWhiteSpace(), x => x.BusinessType == query.BusinessType)
            .WhereIf(query.SpuId.HasValue, x => x.SpuId == query.SpuId)
            .WhereIf(query.WarehouseId.HasValue, x => x.WarehouseId == query.WarehouseId)
            .WhereIf(!creator.IsNullOrWhiteSpace(), x => x.FinishedByName != null && x.FinishedByName.Contains(creator!))
            .WhereIf(query.FinishedTimeStart.HasValue, x => x.FinishedOn >= query.FinishedTimeStart)
            .WhereIf(query.FinishedTimeEnd.HasValue, x => x.FinishedOn <= query.FinishedTimeEnd)
            .WhereIf(query.SupplierId.HasValue, x => spuQueryable.Any(spu => spu.Id == x.SpuId && spu.SupplierId == query.SupplierId.GetValueOrDefault()))
            .OrderByDescending(x => x.FinishedOn);

        int totalCount = await filtered.CountAsync(cancellationToken);

        List<StockActionLogView> rows = await filtered
            .PageBy(query)
            .ToListAsync(cancellationToken);
        List<StockActionLogDto> items = rows.Adapt<List<StockActionLogDto>>();

        return new PagedResultDto<StockActionLogDto>(totalCount, items);
    }

    /// <summary>
    /// 构造视图查询; 带 Sku 属性过滤时用 JSON_VALUE 逐键精确匹配
    /// </summary>
    /// <param name="dbContext">数据库上下文</param>
    /// <param name="skuAttributes">Sku 属性过滤条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>视图查询</returns>
    private static async Task<IQueryable<StockActionLogView>> BuildSpecAttributesQueryableAsync(MXERPReadOnlyDbContext dbContext, Dictionary<string, string?>? skuAttributes, CancellationToken cancellationToken)
    {
        IQueryable<StockActionLogView> queryable = dbContext.StockActionLogView.AsNoTracking();

        if (skuAttributes is null || skuAttributes.Count == 0)
        {
            return queryable;
        }

        IQueryable<Sku> skuQueryable = dbContext.Set<Sku>();

        foreach (KeyValuePair<string, string?> pair in skuAttributes)
        {
            if (!AttributeKeyPattern.IsMatch(pair.Key))
            {
                continue;
            }

            string path = SpecAttributeJsonPath.Current(pair.Key);
            string value = pair.Value ?? string.Empty;
            skuQueryable = skuQueryable.Where(x => JsonFunctions.JsonValue(EF.Property<string>(x, nameof(Sku.SpecAttributes)), path) == value);
        }

        List<long> skuIds = await skuQueryable.Select(x => x.Id).Distinct().ToListAsync(cancellationToken);

        return skuIds.Count == 0
            ? queryable.Where(x => false)
            : queryable.Where(x => skuIds.Contains(x.SkuId));
    }
}