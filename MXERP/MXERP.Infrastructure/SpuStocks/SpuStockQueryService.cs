using Microsoft.EntityFrameworkCore;
using MXERP.Application.SpuStocks.Queries;
using MXERP.Domain.Spus;
using MXERP.Domain.SpuStocks;
using MXERP.Domain.Warehouses;
using MXERP.Infrastructure.EFCore;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.EntityFrameworkCore;

namespace MXERP.Infrastructure.SpuStocks;

/// <summary>
/// 产品库存查询服务
/// </summary>
/// <remarks>
/// 数据来自数据库视图 SpuStockView(db/migration/R__create_SpuStockView.sql)。
/// 视图没有 Id 列, 不能当实体登记仓储, 所以这里直接拿 DbContext 用 Set&lt;SpuStockView&gt;() 查,
/// 再左连接产品与仓库补齐代码/名称/属性(对应 Java SpuStockQueryMapper 的三个 LEFT JOIN)。
/// </remarks>
[ScopedService]
public sealed class SpuStockQueryService : ISpuStockQueryService
{
    private readonly IDbContextProvider<MXERPDbContext> _dbContextProvider;
    private readonly IReadOnlyRepository<Spu> _spuRepository;
    private readonly IReadOnlyRepository<Warehouse> _warehouseRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="dbContextProvider">数据库上下文提供者</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="warehouseRepository">仓库仓储</param>
    public SpuStockQueryService(
        IDbContextProvider<MXERPDbContext> dbContextProvider,
        IReadOnlyRepository<Spu> spuRepository,
        IReadOnlyRepository<Warehouse> warehouseRepository)
    {
        _dbContextProvider = dbContextProvider;
        _spuRepository = spuRepository;
        _warehouseRepository = warehouseRepository;
    }

    /// <inheritdoc />
    public async Task<List<SpuStockDto>> GetListByProductTypeAndSpuIdAndWarehouseIdAsync(
        string productType,
        long? spuId,
        long? warehouseId,
        CancellationToken cancellationToken = default)
    {
        MXERPDbContext dbContext = await _dbContextProvider.GetDbContextAsync();

        IQueryable<SpuStockView> stockQueryable = dbContext.Set<SpuStockView>().AsNoTracking();
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouseQueryable = await _warehouseRepository.GetQueryableAsync();

        return await (
            from stock in stockQueryable
            where stock.ProductType == productType
            join spu in spuQueryable on stock.SpuId equals spu.Id into spuJoin
            from spu in spuJoin.DefaultIfEmpty()
            join warehouse in warehouseQueryable on stock.WarehouseId equals warehouse.Id into warehouseJoin
            from warehouse in warehouseJoin.DefaultIfEmpty()
            where spuId == null || stock.SpuId == spuId.Value
            where warehouseId == null || stock.WarehouseId == warehouseId.Value
            orderby spu.Code
            select new SpuStockDto
            {
                ProductType = stock.ProductType,
                SpuId = stock.SpuId,
                SpuCode = spu == null ? string.Empty : spu.Code,
                SpuName = spu == null ? string.Empty : spu.Name,
                SpuDescription = spu == null ? null : spu.Description,
                WarehouseId = stock.WarehouseId,
                WarehouseCode = warehouse == null ? string.Empty : warehouse.Code,
                WarehouseName = warehouse == null ? string.Empty : warehouse.Name,
                Qty = stock.Qty,
                FreezeQty = stock.FreezeQty,
                UpperLimitQty = stock.UpperLimitQty,
                LowerLimitQty = stock.LowerLimitQty,
                SpuAttributes = spu == null ? null : spu.Attributes,
            })
            .ToListAsync(cancellationToken);
    }
}
