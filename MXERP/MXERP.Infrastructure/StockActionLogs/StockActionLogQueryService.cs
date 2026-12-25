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
    /// <summary>
    /// Sku 属性键的合法字符, 用于拼接 JSON_VALUE 的路径, 防止注入
    /// </summary>
    private static readonly Regex AttributeKeyPattern = new(
        "^[A-Za-z0-9_]+$",
        RegexOptions.Compiled
    );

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
    public async Task<List<StockActionLogDto>> GetListAsync(
        GetSpuStockActionLogSkuInfosQuery query,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(query);

        MXERPReadOnlyDbContext dbContext = DbContext;

        IQueryable<StockActionLogSummary> logQueryable =
            dbContext.StockActionLogSummary.AsNoTracking();

        List<StockActionLogSummary> rows = await logQueryable
            .Where(x =>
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
            .ToListAsync(cancellationToken);
        return rows.Adapt<List<StockActionLogDto>>();
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<StockActionLogDto>> GetPageAsync(
        GetPageStockActionLogsQuery query,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(query);

        MXERPReadOnlyDbContext dbContext = DbContext;

        IQueryable<StockActionLogSummary> logQueryable = await BuildSpecAttributesQueryableAsync(
            dbContext,
            query.SpecAttributes,
            cancellationToken
        );
        logQueryable = await BuildAttributesQueryableAsync(
            dbContext,
            logQueryable,
            query.Attributes,
            cancellationToken
        );

        string? stockActionOrderNumber = query.StockActionOrderNumber;
        string? creator = query.Creator;

        IQueryable<Spu> spuQueryable = DbContext.Set<Spu>();

        IQueryable<StockActionLogSummary> filtered = logQueryable
            .WhereIf(
                !query.ProductType.IsNullOrWhiteSpace(),
                x => x.StockActionLogView.ProductType == query.ProductType
            )
            .WhereIf(
                !query.StockActionOrderType.IsNullOrWhiteSpace(),
                x => x.StockActionLogView.StockActionOrderType == query.StockActionOrderType
            )
            .WhereIf(
                !stockActionOrderNumber.IsNullOrWhiteSpace(),
                x => x.StockActionLogView.StockActionOrderNumber.Contains(stockActionOrderNumber!)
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
                !creator.IsNullOrWhiteSpace(),
                x =>
                    x.StockActionLogView.Finisher != null
                    && x.StockActionLogView.Finisher.Contains(creator!)
            )
            .WhereIf(
                query.FinishedTimeStart.HasValue,
                x => x.StockActionLogView.FinishedTime >= query.FinishedTimeStart
            )
            .WhereIf(
                query.FinishedTimeEnd.HasValue,
                x => x.StockActionLogView.FinishedTime <= query.FinishedTimeEnd
            )
            .WhereIf(
                query.SupplierId.HasValue,
                x =>
                    spuQueryable.Any(spu =>
                        spu.Id == x.StockActionLogView.SpuId
                        && spu.SupplierId == query.SupplierId.GetValueOrDefault()
                    )
            )
            .OrderByDescending(x => x.StockActionLogView.FinishedTime);

        int totalCount = await filtered.CountAsync(cancellationToken);

        List<StockActionLogSummary> rows = await filtered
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
    private static async Task<IQueryable<StockActionLogSummary>> BuildSpecAttributesQueryableAsync(
        MXERPReadOnlyDbContext dbContext,
        Dictionary<string, string?>? skuAttributes,
        CancellationToken cancellationToken
    )
    {
        IQueryable<StockActionLogSummary> queryable =
            dbContext.StockActionLogSummary.AsNoTracking();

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
            skuQueryable = skuQueryable.Where(x =>
                JsonFunctions.JsonValue(EF.Property<string>(x, nameof(Sku.SpecAttributes)), path)
                == value
            );
        }

        List<long> skuIds = await skuQueryable
            .Select(x => x.Id)
            .Distinct()
            .ToListAsync(cancellationToken);

        return skuIds.Count == 0
            ? queryable.Where(x => false)
            : queryable.Where(x => skuIds.Contains(x.StockActionLogView.SkuId));
    }

    /// <summary>
    /// 按 Sku 非关键属性过滤出入库记录
    /// </summary>
    private static async Task<IQueryable<StockActionLogSummary>> BuildAttributesQueryableAsync(
        MXERPReadOnlyDbContext dbContext,
        IQueryable<StockActionLogSummary> queryable,
        Dictionary<string, string?>? skuAttributes,
        CancellationToken cancellationToken
    )
    {
        if (skuAttributes is null || skuAttributes.Count == 0)
        {
            return queryable;
        }

        IQueryable<Sku> skuQueryable = dbContext.Set<Sku>();

        foreach (KeyValuePair<string, string?> pair in skuAttributes)
        {
            if (
                pair.Key.IsNullOrWhiteSpace()
                || !AttributeKeyPattern.IsMatch(pair.Key)
                || pair.Value.IsNullOrWhiteSpace()
            )
            {
                continue;
            }

            string path = "$." + pair.Key;
            string value = pair.Value!;
            skuQueryable = skuQueryable.Where(x =>
                JsonFunctions.JsonValue(EF.Property<string>(x, nameof(Sku.Attributes)), path)
                == value
            );
        }

        List<long> skuIds = await skuQueryable
            .Select(x => x.Id)
            .Distinct()
            .ToListAsync(cancellationToken);

        return skuIds.Count == 0
            ? queryable.Where(x => false)
            : queryable.Where(x => skuIds.Contains(x.StockActionLogView.SkuId));
    }
}
