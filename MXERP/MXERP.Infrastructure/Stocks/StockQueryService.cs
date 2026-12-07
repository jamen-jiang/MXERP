using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Stocks.Queries;
using MXERP.Domain.Spus;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Stocks;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Units;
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
    private static readonly Regex AttributeKeyPattern = new("^[A-Za-z0-9_]+$", RegexOptions.Compiled);

        private readonly Snow.Uow.IUnitOfWorkManager _unitOfWorkManager;
    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    /// 当前数据库上下文（优先取工作单元上下文，无工作单元时解析作用域上下文）。
    /// </summary>
    private MXERPDbContext DbContext =>
        _unitOfWorkManager.Current is Snow.EntityFrameworkCore.EfUnitOfWork unitOfWork
            ? unitOfWork.GetDbContext<MXERPDbContext>()
            : (MXERPDbContext)_serviceProvider.GetService(typeof(MXERPDbContext))!;
    private readonly IReadOnlyRepository<Stock> _stockRepository;
    private readonly IReadOnlyRepository<Spu> _spuRepository;
    private readonly IReadOnlyRepository<Supplier> _supplierRepository;
    private readonly IReadOnlyRepository<Unit> _unitRepository;
    private readonly IReadOnlyRepository<Warehouse> _warehouseRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    public StockQueryService(
        Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider,
        IReadOnlyRepository<Stock> stockRepository,
        IReadOnlyRepository<Spu> spuRepository,
        IReadOnlyRepository<Supplier> supplierRepository,
        IReadOnlyRepository<Unit> unitRepository,
        IReadOnlyRepository<Warehouse> warehouseRepository)
    {
                _unitOfWorkManager = unitOfWorkManager;
        _serviceProvider = serviceProvider;
        _stockRepository = stockRepository;
        _spuRepository = spuRepository;
        _supplierRepository = supplierRepository;
        _unitRepository = unitRepository;
        _warehouseRepository = warehouseRepository;
    }

    /// <inheritdoc />
    public async Task<StockDto?> GetByProductTypeAndSkuIdAndWarehouseIdAsync(string productType, long skuId, long warehouseId, CancellationToken cancellationToken = default)
    {
        IQueryable<Stock> queryable = await _stockRepository.GetQueryableAsync();
        List<StockDto> list = await ProjectAsync(
            queryable.Where(x => x.ProductType == productType && x.SkuId == skuId && x.WarehouseId == warehouseId),
            cancellationToken);
        return list.FirstOrDefault();
    }

    /// <inheritdoc />
    public async Task<List<StockDto>> GetListByProductTypeAndKeysAsync(string productType, IReadOnlyCollection<string> keys, CancellationToken cancellationToken = default)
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

        IQueryable<Stock> queryable = await _stockRepository.GetQueryableAsync();
        List<Stock> candidates = await queryable
            .Where(x => x.ProductType == productType && spuIds.Contains(x.SpuId) && warehouseIds.Contains(x.WarehouseId))
            .ToListAsync(cancellationToken);

        HashSet<string> keySet = [.. keys];
        List<StockDto> projected = await ProjectAsync(candidates.AsQueryable(), cancellationToken);
        return [.. projected.Where(x => keySet.Contains(x.SpuId + "|" + x.WarehouseId))];
    }

    /// <inheritdoc />
    public async Task<List<StockDto>> GetListByProductTypeAndSpuIdAndWarehouseIdAsync(string productType, long spuId, long warehouseId, CancellationToken cancellationToken = default)
    {
        IQueryable<Stock> queryable = await _stockRepository.GetQueryableAsync();
        return await ProjectAsync(
            queryable.Where(x => x.ProductType == productType && x.SpuId == spuId && x.WarehouseId == warehouseId),
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<StockDto>> GetPageAsync(GetPageStocksQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<Stock> queryable = await BuildFilteredQueryableAsync(query, cancellationToken);

        IQueryable<StockDto> projected = await BuildProjectionAsync(queryable);

        int totalCount = await projected.CountAsync(cancellationToken);
        // 对齐 Java StockQueryMapper: ORDER BY sp.Code, w.Code
        List<StockDto> items = await projected
            .OrderBy(x => x.SpuCode)
            .ThenBy(x => x.WarehouseCode)
            .PageBy(query)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<StockDto>(totalCount, items);
    }

    /// <inheritdoc />
    public async Task<List<EveryDayStockDto>> GetEveryDayStockAsync(string productType, CancellationToken cancellationToken = default)
    {
        List<EveryDayStockDto> list = [];

        foreach (SpuGroupEnum group in new[] { SpuGroupEnum.Common, SpuGroupEnum.Unusual, SpuGroupEnum.Dull, SpuGroupEnum.New })
        {
            string groupName = group.ToString();
            double qty = await SumQtyByGroupExcludeWarehouseAsync(productType, groupName, A008WarehouseId, cancellationToken);
            list.Add(new EveryDayStockDto
            {
                Name = group.GetEnumDescription(),
                Group = groupName,
                Value = qty,
            });
        }

        double a008Qty = await SumQtyByWarehouseIdAsync(productType, A008WarehouseId, cancellationToken);
        Warehouse? warehouse = await _warehouseRepository.FindAsync(A008WarehouseId, cancellationToken);
        list.Add(new EveryDayStockDto
        {
            Name = warehouse?.Name ?? string.Empty,
            WarehouseId = A008WarehouseId,
            Value = a008Qty,
        });

        return list;
    }

    private async Task<IQueryable<Stock>> BuildFilteredQueryableAsync(GetPageStocksQuery query, CancellationToken cancellationToken)
    {
        IQueryable<Stock> queryable = await BuildSkuAttributesQueryableAsync(query.SkuAttributes, cancellationToken);

        queryable = queryable.WhereIf(!string.IsNullOrWhiteSpace(query.ProductType), x => x.ProductType == query.ProductType!);
        queryable = queryable.WhereIf(query.SpuId is > 0, x => x.SpuId == query.SpuId!.Value);
        queryable = queryable.WhereIf(query.WarehouseId is > 0, x => x.WarehouseId == query.WarehouseId!.Value);
        queryable = queryable.WhereIf(query.IsGreaterThanZero == true, x => x.Qty > 0d);
        queryable = queryable.WhereIf(query.IsFreezeQtyGreaterThanZero == true, x => x.FreezeQty > 0d);

        if (query.SupplierId is > 0)
        {
            long supplierId = query.SupplierId.Value;
            IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
            queryable = queryable.Where(x => spuQueryable.Any(spu => spu.Id == x.SpuId && spu.SupplierId == supplierId));
        }

        return queryable;
    }

    /// <summary>
    /// 按 Sku 属性逐键过滤
    /// </summary>
    /// <remarks>
    /// <para>EF Core 的 SqlServerDbFunctionsExtensions 没有 JsonValue, 与 Java 的
    /// JSON_VALUE(st.SkuAttributes, CONCAT('$.', key)) = value 等价只能走原生 SQL。</para>
    /// <para>键名先过白名单正则, 值一律作为参数传入, 避免拼接注入。</para>
    /// </remarks>
    private async Task<IQueryable<Stock>> BuildSkuAttributesQueryableAsync(Dictionary<string, string?>? skuAttributes, CancellationToken cancellationToken)
    {
        if (skuAttributes == null || skuAttributes.Count == 0)
        {
            return await _stockRepository.GetQueryableAsync();
        }

        List<string> conditions = [];
        List<object> parameters = [];
        foreach (KeyValuePair<string, string?> pair in skuAttributes)
        {
            if (string.IsNullOrWhiteSpace(pair.Key) || !AttributeKeyPattern.IsMatch(pair.Key) || string.IsNullOrWhiteSpace(pair.Value))
            {
                continue;
            }

            conditions.Add("JSON_VALUE(SkuAttributes, '$." + pair.Key + "') = {" + parameters.Count + "}");
            parameters.Add(pair.Value);
        }

        if (conditions.Count == 0)
        {
            return await _stockRepository.GetQueryableAsync();
        }

        string sql = "SELECT * FROM Stock WHERE " + string.Join(" AND ", conditions);
        MXERPDbContext dbContext = DbContext;
        return dbContext.Set<Stock>().FromSqlRaw(sql, parameters.ToArray()).AsNoTracking();
    }

    private async Task<double> SumQtyByGroupExcludeWarehouseAsync(string productType, string groupName, long excludeWarehouseId, CancellationToken cancellationToken)
    {
        IQueryable<Stock> stockQueryable = await _stockRepository.GetQueryableAsync();
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();

        double? sum = await (from stock in stockQueryable
                             join spu in spuQueryable on stock.SpuId equals spu.Id
                             where stock.ProductType == productType && spu.Group == groupName && stock.WarehouseId != excludeWarehouseId
                             select (double?)stock.Qty).SumAsync(cancellationToken);
        return sum ?? 0d;
    }

    private async Task<double> SumQtyByWarehouseIdAsync(string productType, long warehouseId, CancellationToken cancellationToken)
    {
        IQueryable<Stock> stockQueryable = await _stockRepository.GetQueryableAsync();
        double? sum = await stockQueryable
            .Where(x => x.ProductType == productType && x.WarehouseId == warehouseId)
            .Select(x => (double?)x.Qty)
            .SumAsync(cancellationToken);
        return sum ?? 0d;
    }

    private async Task<List<StockDto>> ProjectAsync(IQueryable<Stock> source, CancellationToken cancellationToken)
    {
        IQueryable<StockDto> projectedAll = await BuildProjectionAsync(source);
        return await projectedAll.ToListAsync(cancellationToken);
    }

    private async Task<IQueryable<StockDto>> BuildProjectionAsync(IQueryable<Stock> source)
    {
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        IQueryable<Supplier> supplierQueryable = await _supplierRepository.GetQueryableAsync();
        IQueryable<Unit> unitQueryable = await _unitRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouseQueryable = await _warehouseRepository.GetQueryableAsync();

        IQueryable<StockDto> projected = from stock in source
                                         join spu in spuQueryable on stock.SpuId equals spu.Id into spuGroup
                                         from spu in spuGroup.DefaultIfEmpty()
                                         join supplier in supplierQueryable on (spu == null ? 0L : spu.SupplierId) equals supplier.Id into supplierGroup
                                         from supplier in supplierGroup.DefaultIfEmpty()
                                         join unit in unitQueryable on (spu == null ? 0L : spu.UnitId) equals unit.Id into unitGroup
                                         from unit in unitGroup.DefaultIfEmpty()
                                         join warehouse in warehouseQueryable on stock.WarehouseId equals warehouse.Id into warehouseGroup
                                         from warehouse in warehouseGroup.DefaultIfEmpty()
                                         select new StockDto
                                         {
                                             Id = stock.Id,
                                             ProductType = stock.ProductType,
                                             SpuId = stock.SpuId,
                                             SkuId = stock.SkuId,
                                             WarehouseId = stock.WarehouseId,
                                             Qty = stock.Qty,
                                             FreezeQty = stock.FreezeQty,
                                             UpperLimitQty = stock.UpperLimitQty,
                                             LowerLimitQty = stock.LowerLimitQty,
                                             SkuAttributes = stock.SkuAttributes,
                                             SpuCode = spu == null ? null : spu.Code,
                                             SpuName = spu == null ? null : spu.Name,
                                             SpuDescription = spu == null ? null : spu.Description,
                                             SpuAttributes = spu == null ? null : spu.Attributes,
                                             SupplierId = spu == null ? null : spu.SupplierId,
                                             SupplierCode = supplier == null ? null : supplier.Code,
                                             SupplierName = supplier == null ? null : supplier.Name,
                                             UnitCode = unit == null ? null : unit.Code,
                                             WarehouseCode = warehouse == null ? null : warehouse.Code,
                                             WarehouseName = warehouse == null ? null : warehouse.Name,
                                             CreatorId = stock.CreatorId ?? 0L,
                                             Creator = stock.Creator,
                                             CreationTime = stock.CreationTime,
                                             LastModifierId = stock.LastModifierId,
                                             LastModifier = stock.LastModifier,
                                             LastModificationTime = stock.LastModificationTime,
                                         };

        return projected;
    }
}
