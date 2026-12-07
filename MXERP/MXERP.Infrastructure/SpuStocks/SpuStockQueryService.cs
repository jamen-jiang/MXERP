using Microsoft.EntityFrameworkCore;
using MXERP.Application.SpuStocks.Queries;
using MXERP.Domain.Spus;
using MXERP.Domain.SpuStocks;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Units;
using MXERP.Domain.Warehouses;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.EntityFrameworkCore;

namespace MXERP.Infrastructure.SpuStocks;

/// <summary>
/// 产品库存查询服务
/// </summary>
/// <remarks>
/// <para>数据来自数据库视图 SpuStockView(db/migration/R__create_SpuStockView.sql)。
/// 视图没有 Id 列, 不能当实体登记仓储, 所以这里直接拿 DbContext 用 Set&lt;SpuStockView&gt;() 查,
/// 再左连接产品/供应商/单位/仓库补齐代码与名称(对应 Java SpuStockQueryMapper 的四个 JOIN)。</para>
/// <para>group 过滤时与 Java 一致额外排除 16 号仓(A008)。</para>
/// </remarks>
[ScopedService]
public sealed class SpuStockQueryService : ISpuStockQueryService
{
    /// <summary>
    /// 组别过滤时排除的仓库Id(A008)
    /// </summary>
    private const long A008WarehouseId = 16L;

        private readonly Snow.Uow.IUnitOfWorkManager _unitOfWorkManager;
    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    /// 当前数据库上下文（优先取工作单元上下文，无工作单元时解析作用域上下文）。
    /// </summary>
    private MXERPDbContext DbContext =>
        _unitOfWorkManager.Current is Snow.EntityFrameworkCore.EfUnitOfWork unitOfWork
            ? unitOfWork.GetDbContext<MXERPDbContext>()
            : (MXERPDbContext)_serviceProvider.GetService(typeof(MXERPDbContext))!;
    private readonly IReadOnlyRepository<Spu> _spuRepository;
    private readonly IReadOnlyRepository<Supplier> _supplierRepository;
    private readonly IReadOnlyRepository<Unit> _unitRepository;
    private readonly IReadOnlyRepository<Warehouse> _warehouseRepository;

    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="supplierRepository">供应商仓储</param>
    /// <param name="unitRepository">单位仓储</param>
    /// <param name="warehouseRepository">仓库仓储</param>
    public SpuStockQueryService(
        Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider,
        IReadOnlyRepository<Spu> spuRepository,
        IReadOnlyRepository<Supplier> supplierRepository,
        IReadOnlyRepository<Unit> unitRepository,
        IReadOnlyRepository<Warehouse> warehouseRepository)
    {
                _unitOfWorkManager = unitOfWorkManager;
        _serviceProvider = serviceProvider;
        _spuRepository = spuRepository;
        _supplierRepository = supplierRepository;
        _unitRepository = unitRepository;
        _warehouseRepository = warehouseRepository;
    }

    /// <inheritdoc />
    public async Task<List<SpuStockDto>> GetListByProductTypeAndSpuIdAndWarehouseIdAsync(
        string productType,
        long? spuId,
        long? warehouseId,
        CancellationToken cancellationToken = default)
    {
        IQueryable<SpuStockView> stocks = await GetStockQueryableAsync(cancellationToken);
        stocks = stocks.Where(x => x.ProductType == productType);
        stocks = spuId == null ? stocks : stocks.Where(x => x.SpuId == spuId.Value);
        stocks = warehouseId == null ? stocks : stocks.Where(x => x.WarehouseId == warehouseId.Value);

        IQueryable<SpuStockDto> projected = await BuildProjectionAsync(stocks, cancellationToken);
        return await projected
            .OrderBy(x => x.SpuCode)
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

        IQueryable<SpuStockView> stocks = await GetStockQueryableAsync(cancellationToken);
        List<SpuStockView> candidates = await stocks
            .Where(x => x.ProductType == productType && spuIds.Contains(x.SpuId) && warehouseIds.Contains(x.WarehouseId))
            .ToListAsync(cancellationToken);

        HashSet<string> keySet = [.. keys];
        List<SpuStockView> matched = [.. candidates.Where(x => keySet.Contains(x.SpuId + "|" + x.WarehouseId))];

        IQueryable<SpuStockDto> projected = await BuildProjectionAsync(matched.AsQueryable(), cancellationToken);
        return await projected
            .OrderBy(x => x.SpuCode)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<SpuStockDto>> GetPageAsync(GetPageSpuStocksQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<SpuStockView> stocks = await BuildFilteredQueryableAsync(query, cancellationToken);
        IQueryable<SpuStockDto> projected = await BuildProjectionAsync(stocks, cancellationToken);

        int totalCount = await projected.CountAsync(cancellationToken);
        // 对齐 Java SpuStockQueryMapper.getPage: ORDER BY spu.Code, w.Code
        List<SpuStockDto> items = await projected
            .OrderBy(x => x.SpuCode)
            .ThenBy(x => x.WarehouseCode)
            .PageBy(query)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SpuStockDto>(totalCount, items);
    }

    /// <summary>
    /// 取库存视图(只读)
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>库存视图查询</returns>
    private async Task<IQueryable<SpuStockView>> GetStockQueryableAsync(CancellationToken cancellationToken)
    {
        MXERPDbContext dbContext = DbContext;
        return dbContext.Set<SpuStockView>().AsNoTracking();
    }

    /// <summary>
    /// 按分页条件过滤库存视图
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>过滤后的库存视图查询</returns>
    private async Task<IQueryable<SpuStockView>> BuildFilteredQueryableAsync(GetPageSpuStocksQuery query, CancellationToken cancellationToken)
    {
        IQueryable<SpuStockView> stocks = await GetStockQueryableAsync(cancellationToken);

        stocks = stocks.WhereIf(!string.IsNullOrWhiteSpace(query.ProductType), x => x.ProductType == query.ProductType!);
        stocks = stocks.WhereIf(query.SpuId != null, x => x.SpuId == query.SpuId!.Value);
        stocks = stocks.WhereIf(query.WarehouseId != null, x => x.WarehouseId == query.WarehouseId!.Value);
        stocks = stocks.WhereIf(query.IsGreaterThanZero == true, x => x.Qty > 0d);
        stocks = stocks.WhereIf(query.IsGreaterThanZero == false, x => x.Qty == 0d);
        stocks = stocks.WhereIf(query.IsFreezeQtyGreaterThanZero == true, x => x.FreezeQty > 0d);
        stocks = stocks.WhereIf(query.IsFreezeQtyGreaterThanZero == false, x => x.FreezeQty == 0d);

        if (!string.IsNullOrWhiteSpace(query.Group))
        {
            string groupName = query.Group!;
            IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
            stocks = stocks.Where(x => x.WarehouseId != A008WarehouseId && spuQueryable.Any(spu => spu.Id == x.SpuId && spu.Group == groupName));
        }

        if (query.SupplierId != null)
        {
            long supplierId = query.SupplierId.Value;
            IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
            stocks = stocks.Where(x => spuQueryable.Any(spu => spu.Id == x.SpuId && spu.SupplierId == supplierId));
        }

        return stocks;
    }

    /// <summary>
    /// 把库存视图左连接产品/供应商/单位/仓库后投影成 DTO
    /// </summary>
    /// <param name="stocks">库存视图查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>产品库存 DTO 查询</returns>
    private async Task<IQueryable<SpuStockDto>> BuildProjectionAsync(IQueryable<SpuStockView> stocks, CancellationToken cancellationToken)
    {
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        IQueryable<Supplier> supplierQueryable = await _supplierRepository.GetQueryableAsync();
        IQueryable<Unit> unitQueryable = await _unitRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouseQueryable = await _warehouseRepository.GetQueryableAsync();

        return from stock in stocks
               join spu in spuQueryable on stock.SpuId equals spu.Id into spuJoin
               from spu in spuJoin.DefaultIfEmpty()
               join supplier in supplierQueryable on (spu == null ? 0L : spu.SupplierId) equals supplier.Id into supplierJoin
               from supplier in supplierJoin.DefaultIfEmpty()
               join unit in unitQueryable on (spu == null ? 0L : spu.UnitId) equals unit.Id into unitJoin
               from unit in unitJoin.DefaultIfEmpty()
               join warehouse in warehouseQueryable on stock.WarehouseId equals warehouse.Id into warehouseJoin
               from warehouse in warehouseJoin.DefaultIfEmpty()
               select new SpuStockDto
               {
                   ProductType = stock.ProductType,
                   SpuId = stock.SpuId,
                   SpuCode = spu == null ? string.Empty : spu.Code,
                   SpuName = spu == null ? string.Empty : spu.Name,
                   SpuDescription = spu == null ? null : spu.Description,
                   SupplierId = spu == null ? 0L : spu.SupplierId,
                   SupplierCode = supplier == null ? string.Empty : supplier.Code,
                   SupplierName = supplier == null ? string.Empty : supplier.Name,
                   UnitCode = unit == null ? string.Empty : unit.Code,
                   WarehouseId = stock.WarehouseId,
                   WarehouseCode = warehouse == null ? string.Empty : warehouse.Code,
                   WarehouseName = warehouse == null ? string.Empty : warehouse.Name,
                   Qty = stock.Qty,
                   FreezeQty = stock.FreezeQty,
                   UpperLimitQty = stock.UpperLimitQty,
                   LowerLimitQty = stock.LowerLimitQty,
                   SpuAttributes = spu == null ? null : spu.Attributes,
               };
    }
}
