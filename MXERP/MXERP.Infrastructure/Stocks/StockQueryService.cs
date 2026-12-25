using System.Text.RegularExpressions;
using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Stocks.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Spus;
using MXERP.Domain.Stocks;
using MXERP.Domain.Warehouses;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.EntityFrameworkCore;

namespace MXERP.Infrastructure.Stocks;

/// <summary>
/// 库存查询服务
/// </summary>
[ScopedService]
public sealed class StockQueryService : IStockQueryService
{
    /// <summary>
    /// 每日库存统计中单独列出的仓库Id
    /// </summary>
    private const long A008WarehouseId = 16L;

    /// <summary>
    /// Sku属性键名白名单, 防止拼接到 JSON_VALUE 路径时被注入
    /// </summary>
    private static readonly Regex AttributeKeyPattern = new(
        "^[A-Za-z0-9_]+$",
        RegexOptions.Compiled
    );

    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    public StockQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<StockDto?> GetByProductTypeAndSkuIdAndWarehouseIdAsync(
        string productType,
        long skuId,
        long warehouseId,
        CancellationToken cancellationToken = default
    )
    {
        List<StockDto> list = await ProjectAsync(
            _context.StockSummary.Where(x =>
                x.Stock.ProductType == productType
                && x.Stock.SkuId == skuId
                && x.Stock.WarehouseId == warehouseId
            ),
            cancellationToken
        );
        return list.FirstOrDefault();
    }

    /// <inheritdoc />
    public async Task<List<StockDto>> GetListByProductTypeAndKeysAsync(
        string productType,
        IReadOnlyCollection<string> keys,
        CancellationToken cancellationToken = default
    )
    {
        if (keys == null || keys.Count == 0)
        {
            return [];
        }

        List<long> spuIds = [];
        List<long> warehouseIds = [];
        foreach (string key in keys)
        {
            string[] parts = key.Split('|');
            if (parts.Length != 2)
            {
                continue;
            }

            if (
                long.TryParse(parts[0], out long spuId)
                && long.TryParse(parts[1], out long warehouseId)
            )
            {
                spuIds.Add(spuId);
                warehouseIds.Add(warehouseId);
            }
        }

        if (spuIds.Count == 0)
        {
            return [];
        }

        List<StockSummary> candidates = await _context
            .StockSummary.Where(x =>
                x.Stock.ProductType == productType
                && spuIds.Contains(x.Stock.SpuId)
                && warehouseIds.Contains(x.Stock.WarehouseId)
            )
            .ToListAsync(cancellationToken);

        HashSet<string> keySet = [.. keys];
        List<StockDto> projected = candidates.Adapt<List<StockDto>>();
        return [.. projected.Where(x => keySet.Contains(x.SpuId + "|" + x.WarehouseId))];
    }

    /// <inheritdoc />
    public async Task<List<StockDto>> GetListByProductTypeAndSpuIdAndWarehouseIdAsync(
        string productType,
        long spuId,
        long warehouseId,
        CancellationToken cancellationToken = default
    )
    {
        return await ProjectAsync(
            _context.StockSummary.Where(x =>
                x.Stock.ProductType == productType
                && x.Stock.SpuId == spuId
                && x.Stock.WarehouseId == warehouseId
            ),
            cancellationToken
        );
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<StockDto>> GetPageAsync(
        GetPageStocksQuery query,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<StockSummary> queryable = await BuildFilteredQueryable(query);

        int totalCount = await queryable.CountAsync(cancellationToken);
        // 对齐 Java StockQueryMapper: ORDER BY sp.Code, w.Code
        List<StockDto> items = await queryable
            .OrderBy(x => x.Stock.SpuId)
            .ThenBy(x => x.Stock.WarehouseId)
            .PageBy(query)
            .ProjectToType<StockDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<StockDto>(totalCount, items);
    }

    /// <inheritdoc />
    public async Task<List<EveryDayStockDto>> GetEveryDayStockAsync(
        string productType,
        CancellationToken cancellationToken = default
    )
    {
        List<EveryDayStockDto> list = [];

        foreach (
            SpuGroupEnum group in new[]
            {
                SpuGroupEnum.Common,
                SpuGroupEnum.Unusual,
                SpuGroupEnum.Dull,
                SpuGroupEnum.New,
            }
        )
        {
            string groupName = group.ToString();
            double qty = await SumQtyByGroupExcludeWarehouseAsync(
                productType,
                groupName,
                A008WarehouseId,
                cancellationToken
            );
            list.Add(
                new EveryDayStockDto
                {
                    Name = group.GetEnumDescription(),
                    Group = groupName,
                    Value = qty,
                }
            );
        }

        double a008Qty = await SumQtyByWarehouseIdAsync(
            productType,
            A008WarehouseId,
            cancellationToken
        );
        Warehouse? warehouse = await _context.Warehouse.FirstOrDefaultAsync(
            x => x.Id == A008WarehouseId,
            cancellationToken
        );
        list.Add(
            new EveryDayStockDto
            {
                Name = warehouse?.Name ?? string.Empty,
                WarehouseId = A008WarehouseId,
                Value = a008Qty,
            }
        );

        return list;
    }

    private async Task<IQueryable<StockSummary>> BuildFilteredQueryable(GetPageStocksQuery query)
    {
        IQueryable<StockSummary> queryable = BuildSpecAttributesQueryable(query.SpecAttributes);
        queryable = BuildAttributesQueryable(queryable, query.Attributes);

        queryable = queryable.WhereIf(
            !query.ProductType.IsNullOrWhiteSpace(),
            x => x.Stock.ProductType == query.ProductType!
        );
        queryable = queryable.WhereIf(query.SpuId is > 0, x => x.Stock.SpuId == query.SpuId!.Value);
        queryable = queryable.WhereIf(
            query.WarehouseId is > 0,
            x => x.Stock.WarehouseId == query.WarehouseId!.Value
        );
        queryable = queryable.WhereIf(query.IsGreaterThanZero == true, x => x.Stock.Qty > 0);
        queryable = queryable.WhereIf(
            query.IsFreezeQtyGreaterThanZero == true,
            x => x.Stock.FreezeQty > 0
        );

        List<long> supplierSpuIds = query.SupplierId is > 0
            ? await _context
                .Spu.Where(x => x.SupplierId == query.SupplierId.GetValueOrDefault())
                .Select(x => x.Id)
                .ToListAsync()
            : new List<long>();
        queryable = queryable.WhereIf(
            query.SupplierId is > 0,
            x => supplierSpuIds.Contains(x.Stock.SpuId)
        );

        return queryable;
    }

    /// <summary>
    /// 按 Sku 非关键属性逐键过滤
    /// </summary>
    /// <param name="queryable">库存查询</param>
    /// <param name="skuAttributes">属性过滤条件</param>
    private IQueryable<StockSummary> BuildAttributesQueryable(
        IQueryable<StockSummary> queryable,
        Dictionary<string, string?>? skuAttributes
    )
    {
        if (skuAttributes == null || skuAttributes.Count == 0)
        {
            return queryable;
        }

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
            queryable = queryable.Where(x =>
                JsonFunctions.JsonValue(EF.Property<string>(x.SkuSummary.Sku, "Attributes"), path)
                == value
            );
        }

        return queryable;
    }

    /// <summary>
    /// 按 Sku 属性逐键过滤
    /// </summary>
    /// <remarks>
    /// <para>EF Core 的 SqlServerDbFunctionsExtensions 没有 JsonValue, 与 Java 的
    /// JSON_VALUE(st.SpecAttributes, CONCAT('$.', key)) = value 等价只能走 JsonFunctions.JsonValue 翻译。</para>
    /// <para>键名先过白名单正则, 值作为参数传入。</para>
    /// </remarks>
    private IQueryable<StockSummary> BuildSpecAttributesQueryable(
        Dictionary<string, string?>? skuAttributes
    )
    {
        IQueryable<StockSummary> queryable = _context.StockSummary;

        if (skuAttributes == null || skuAttributes.Count == 0)
        {
            return queryable;
        }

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

            string path = SpecAttributeJsonPath.Current(pair.Key);
            string value = pair.Value!;
            queryable = queryable.Where(x =>
                JsonFunctions.JsonValue(
                    EF.Property<string>(x.Stock, nameof(Stock.SpecAttributes)),
                    path
                ) == value
            );
        }

        return queryable;
    }

    private async Task<double> SumQtyByGroupExcludeWarehouseAsync(
        string productType,
        string groupName,
        long excludeWarehouseId,
        CancellationToken cancellationToken
    )
    {
        double? sum = await (
            from view in _context.StockSummary
            join spu in _context.Spu on view.Stock.SpuId equals spu.Id
            where
                view.Stock.ProductType == productType
                && view.Stock.WarehouseId != excludeWarehouseId
                && spu.Group == groupName
            select (double?)view.Stock.Qty
        ).SumAsync(cancellationToken);
        return sum ?? 0;
    }

    private async Task<double> SumQtyByWarehouseIdAsync(
        string productType,
        long warehouseId,
        CancellationToken cancellationToken
    )
    {
        double? sum = await _context
            .StockSummary.Where(x =>
                x.Stock.ProductType == productType && x.Stock.WarehouseId == warehouseId
            )
            .Select(x => (double?)x.Stock.Qty)
            .SumAsync(cancellationToken);
        return sum ?? 0;
    }

    private async Task<List<StockDto>> ProjectAsync(
        IQueryable<StockSummary> source,
        CancellationToken cancellationToken
    )
    {
        return await source.ProjectToType<StockDto>().ToListAsync(cancellationToken);
    }
}
