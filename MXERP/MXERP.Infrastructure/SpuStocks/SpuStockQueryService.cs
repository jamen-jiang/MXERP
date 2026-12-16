using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.SpuStocks.Queries;
using MXERP.Application.Summarys;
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
/// 查询统一走只读上下文暴露的 SpuStockSummary, 字段映射由 SpuStockRegister 负责。</para>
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
        IQueryable<SpuStockSummary> stocks = _context.SpuStockSummary
            .Where(x => x.SpuStockView.ProductType == productType)
            .WhereIf(spuId != null, x => x.SpuStockView.SpuId == spuId.GetValueOrDefault())
            .WhereIf(warehouseId != null, x => x.SpuStockView.WarehouseId == warehouseId.GetValueOrDefault());

        return await stocks
            .OrderBy(x => x.SpuSummary.Spu.Code)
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

        List<SpuStockSummary> candidates = await _context.SpuStockSummary
            .Where(x => x.SpuStockView.ProductType == productType && spuIds.Contains(x.SpuStockView.SpuId) && warehouseIds.Contains(x.SpuStockView.WarehouseId))
            .ToListAsync(cancellationToken);

        HashSet<string> keySet = [.. keys];
        return candidates
            .Where(x => keySet.Contains(x.SpuStockView.SpuId + "|" + x.SpuStockView.WarehouseId))
            .Adapt<List<SpuStockDto>>()
            .OrderBy(x => x.SpuCode)
            .ToList();
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SpuStockDto>> GetPageAsync(GetPageSpuStocksQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<SpuStockSummary> stocks = _context.SpuStockSummary;

        stocks = stocks.WhereIf(!query.ProductType.IsNullOrWhiteSpace(), x => x.SpuStockView.ProductType == query.ProductType!);
        stocks = stocks.WhereIf(query.SpuId != null, x => x.SpuStockView.SpuId == query.SpuId.GetValueOrDefault());
        stocks = stocks.WhereIf(query.WarehouseId != null, x => x.SpuStockView.WarehouseId == query.WarehouseId.GetValueOrDefault());
        stocks = stocks.WhereIf(query.IsGreaterThanZero == true, x => x.SpuStockView.Qty > 0d);
        stocks = stocks.WhereIf(query.IsGreaterThanZero == false, x => x.SpuStockView.Qty == 0d);
        stocks = stocks.WhereIf(query.IsFreezeQtyGreaterThanZero == true, x => x.SpuStockView.FreezeQty > 0d);
        stocks = stocks.WhereIf(query.IsFreezeQtyGreaterThanZero == false, x => x.SpuStockView.FreezeQty == 0d);
        stocks = stocks.WhereIf(!query.Group.IsNullOrWhiteSpace(), x => x.SpuStockView.WarehouseId != A008WarehouseId && _context.Spu.Any(spu => spu.Id == x.SpuStockView.SpuId && spu.Group == query.Group!));
        stocks = stocks.WhereIf(query.SupplierId != null, x => _context.Spu.Any(spu => spu.Id == x.SpuStockView.SpuId && spu.SupplierId == query.SupplierId.GetValueOrDefault()));

        int totalCount = await stocks.CountAsync(cancellationToken);
        List<SpuStockDto> items = await stocks
            .OrderBy(x => x.SpuSummary.Spu.Code)
            .ThenBy(x => x.Warehouse.Code)
            .ProjectToType<SpuStockDto>()
            .PageBy(query)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SpuStockDto>(totalCount, items);
    }
}
