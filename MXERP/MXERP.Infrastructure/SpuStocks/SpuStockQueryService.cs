using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.SpuStocks.Queries;
using MXERP.Application.Views;
using MXERP.Domain.Spus;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.EntityFrameworkCore;

namespace MXERP.Infrastructure.SpuStocks;

/// <summary>
/// 产品库存查询服务
/// </summary>
/// <remarks>
/// <para>数据来自数据库视图 SpuStockView(db/migration/R__create_SpuStockView.sql)。
/// 查询统一走只读上下文暴露的 SpuStockView, 字段映射由 SpuStockMappingProfile 负责。</para>
/// <para>group 过滤时与 Java 一致额外排除 16 号仓(A008)。</para>
/// </remarks>
[ScopedService]
public sealed class SpuStockQueryService : ISpuStockQueryService
{
    /// <summary>
    /// 组别过滤时排除的仓库Id(A008)
    /// </summary>
    private const long A008WarehouseId = 16L;

    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="dbContext">只读数据库上下文</param>
    public SpuStockQueryService(MXERPReadOnlyDbContext dbContext)
    {
        _context = dbContext;
    }

    /// <inheritdoc />
    public async Task<List<SpuStockDto>> GetListByProductTypeAndSpuIdAndWarehouseIdAsync(
        string productType,
        long? spuId,
        long? warehouseId,
        CancellationToken cancellationToken = default)
    {
        IQueryable<SpuStockView> stocks = _context.SpuStockView
            .Where(x => x.ProductType == productType)
            .WhereIf(spuId != null, x => x.SpuId == spuId.GetValueOrDefault())
            .WhereIf(warehouseId != null, x => x.WarehouseId == warehouseId.GetValueOrDefault());

        return await stocks
            .OrderBy(x => x.SpuView.Spu.Code)
            .ProjectToType<SpuStockDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<SpuStockDto>> GetListByProductTypeAndKeysAsync(
        string productType,
        IReadOnlyCollection<string> keys,
        CancellationToken cancellationToken = default)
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

            if (long.TryParse(parts[0], out long spuId) && long.TryParse(parts[1], out long warehouseId))
            {
                spuIds.Add(spuId);
                warehouseIds.Add(warehouseId);
            }
        }

        if (spuIds.Count == 0)
        {
            return [];
        }

        List<SpuStockView> candidates = await _context.SpuStockView
            .Where(x => x.ProductType == productType && spuIds.Contains(x.SpuId) && warehouseIds.Contains(x.WarehouseId))
            .ToListAsync(cancellationToken);

        HashSet<string> keySet = [.. keys];
        return candidates
            .Where(x => keySet.Contains(x.SpuId + "|" + x.WarehouseId))
            .Adapt<List<SpuStockDto>>()
            .OrderBy(x => x.SpuCode)
            .ToList();
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SpuStockDto>> GetPageAsync(GetPageSpuStocksQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<SpuStockView> stocks = _context.SpuStockView;

        stocks = stocks.WhereIf(!string.IsNullOrWhiteSpace(query.ProductType), x => x.ProductType == query.ProductType!);
        stocks = stocks.WhereIf(query.SpuId != null, x => x.SpuId == query.SpuId.GetValueOrDefault());
        stocks = stocks.WhereIf(query.WarehouseId != null, x => x.WarehouseId == query.WarehouseId.GetValueOrDefault());
        stocks = stocks.WhereIf(query.IsGreaterThanZero == true, x => x.Qty > 0d);
        stocks = stocks.WhereIf(query.IsGreaterThanZero == false, x => x.Qty == 0d);
        stocks = stocks.WhereIf(query.IsFreezeQtyGreaterThanZero == true, x => x.FreezeQty > 0d);
        stocks = stocks.WhereIf(query.IsFreezeQtyGreaterThanZero == false, x => x.FreezeQty == 0d);
        stocks = stocks.WhereIf(!string.IsNullOrWhiteSpace(query.Group), x => x.WarehouseId != A008WarehouseId && _context.Spu.Any(spu => spu.Id == x.SpuId && spu.Group == query.Group!));
        stocks = stocks.WhereIf(query.SupplierId != null, x => _context.Spu.Any(spu => spu.Id == x.SpuId && spu.SupplierId == query.SupplierId.GetValueOrDefault()));

        int totalCount = await stocks.CountAsync(cancellationToken);
        List<SpuStockDto> items = await stocks
            .OrderBy(x => x.SpuView.Spu.Code)
            .ThenBy(x => x.Warehouse.Code)
            .ProjectToType<SpuStockDto>()
            .PageBy(query)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SpuStockDto>(totalCount, items);
    }
}
