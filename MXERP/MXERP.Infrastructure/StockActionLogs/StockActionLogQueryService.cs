using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.StockActionLogs.Queries;
using MXERP.Application.SpuStockActionLogs.Queries;
using MXERP.Domain.Companies;
using MXERP.Domain.Spus;
using MXERP.Domain.StockActionLogs;
using MXERP.Domain.Stores;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Warehouses;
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
/// 视图没有 Id 列, 不能当实体登记仓储, 所以直接拿 DbContext 用 Set&lt;StockActionLogView&gt;() 查,
/// 再左连接产品/供应商/仓库/门店/公司补齐代码与名称(对应 Java StockActionLogQueryMapper 的五个 LEFT JOIN)。
/// </remarks>
[ScopedService]
public sealed class StockActionLogQueryService : IStockActionLogQueryService
{
    /// <summary>
    /// Sku 属性键的合法字符, 用于拼接 JSON_VALUE 的路径, 防止注入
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
    private readonly IReadOnlyRepository<Spu> _spuRepository;
    private readonly IReadOnlyRepository<Supplier> _supplierRepository;
    private readonly IReadOnlyRepository<Warehouse> _warehouseRepository;
    private readonly IReadOnlyRepository<Store> _storeRepository;
    private readonly IReadOnlyRepository<Company> _companyRepository;

    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="supplierRepository">供应商仓储</param>
    /// <param name="warehouseRepository">仓库仓储</param>
    /// <param name="storeRepository">门店仓储</param>
    /// <param name="companyRepository">公司仓储</param>
    public StockActionLogQueryService(
        Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider,
        IReadOnlyRepository<Spu> spuRepository,
        IReadOnlyRepository<Supplier> supplierRepository,
        IReadOnlyRepository<Warehouse> warehouseRepository,
        IReadOnlyRepository<Store> storeRepository,
        IReadOnlyRepository<Company> companyRepository)
    {
                _unitOfWorkManager = unitOfWorkManager;
        _serviceProvider = serviceProvider;
        _spuRepository = spuRepository;
        _supplierRepository = supplierRepository;
        _warehouseRepository = warehouseRepository;
        _storeRepository = storeRepository;
        _companyRepository = companyRepository;
    }

    /// <inheritdoc />
    public async Task<List<StockActionLogDto>> GetListAsync(GetSpuStockActionLogSkuInfosQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        MXERPDbContext dbContext = DbContext;

        IQueryable<StockActionLogView> logQueryable = dbContext.Set<StockActionLogView>().AsNoTracking();

        IQueryable<StockActionLogDto> projected = await ProjectAsync(
            logQueryable.Where(x => x.ProductType == query.ProductType
                && x.StockActionOrderType == query.StockActionOrderType
                && x.StockActionOrderId == query.StockActionOrderId
                && x.SpuId == query.SpuId
                && x.WarehouseId == query.WarehouseId
                && x.RelationType == query.RelationType
                && x.StoreId == query.StoreId
                && x.CompanyId == query.CompanyId),
            cancellationToken);

        return await projected
            .OrderByDescending(x => x.FinishedTime)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<StockActionLogDto>> GetPageAsync(GetPageStockActionLogsQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        MXERPDbContext dbContext = DbContext;

        IQueryable<StockActionLogView> logQueryable = BuildSkuAttributesQueryable(dbContext, query.SkuAttributes);

        string? stockActionOrderNumber = query.StockActionOrderNumber;
        string? createdByName = query.CreatedByName;

        IQueryable<StockActionLogDto> projected = await ProjectAsync(
            logQueryable
                .WhereIf(!string.IsNullOrWhiteSpace(query.ProductType), x => x.ProductType == query.ProductType)
                .WhereIf(!string.IsNullOrWhiteSpace(query.StockActionOrderType), x => x.StockActionOrderType == query.StockActionOrderType)
                .WhereIf(!string.IsNullOrWhiteSpace(stockActionOrderNumber), x => x.StockActionOrderNumber.Contains(stockActionOrderNumber!))
                .WhereIf(!string.IsNullOrWhiteSpace(query.RelationType), x => x.RelationType == query.RelationType)
                .WhereIf(!string.IsNullOrWhiteSpace(query.BusinessType), x => x.BusinessType == query.BusinessType)
                .WhereIf(query.SpuId.HasValue, x => x.SpuId == query.SpuId)
                .WhereIf(query.WarehouseId.HasValue, x => x.WarehouseId == query.WarehouseId)
                .WhereIf(!string.IsNullOrWhiteSpace(createdByName), x => x.Finisher != null && x.Finisher.Contains(createdByName!))
                .WhereIf(query.CreatedOnStart.HasValue, x => x.FinishedTime >= query.CreatedOnStart)
                .WhereIf(query.CreatedOnEnd.HasValue, x => x.FinishedTime <= query.CreatedOnEnd),
            cancellationToken);

        if (query.SupplierId.HasValue)
        {
            IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
            projected = projected.Where(x => spuQueryable.Any(spu => spu.Id == x.SpuId && spu.SupplierId == query.SupplierId));
        }

        int totalCount = await projected.CountAsync(cancellationToken);

        List<StockActionLogDto> items = await projected
            .OrderByDescending(x => x.FinishedTime)
            .PageBy(query)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<StockActionLogDto>(totalCount, items);
    }

    /// <summary>
    /// 构造视图查询; 带 Sku 属性过滤时走原生 SQL, 用 JSON_VALUE 逐键精确匹配
    /// </summary>
    /// <param name="dbContext">数据库上下文</param>
    /// <param name="skuAttributes">Sku 属性过滤条件</param>
    /// <returns>视图查询</returns>
    private static IQueryable<StockActionLogView> BuildSkuAttributesQueryable(MXERPDbContext dbContext, Dictionary<string, string?>? skuAttributes)
    {
        IQueryable<StockActionLogView> queryable = dbContext.Set<StockActionLogView>().AsNoTracking();

        if (skuAttributes is null || skuAttributes.Count == 0)
        {
            return queryable;
        }

        List<object> parameters = new();
        List<string> conditions = new();

        foreach (KeyValuePair<string, string?> pair in skuAttributes)
        {
            if (!AttributeKeyPattern.IsMatch(pair.Key))
            {
                continue;
            }

            parameters.Add(pair.Value ?? string.Empty);
            conditions.Add("JSON_VALUE(SkuAttributes, '$." + pair.Key + "') = {" + (parameters.Count - 1) + "}");
        }

        if (conditions.Count == 0)
        {
            return queryable;
        }

        string sql = "SELECT * FROM StockActionLogView WHERE " + string.Join(" AND ", conditions);

        return dbContext.Set<StockActionLogView>()
            .FromSqlRaw(sql, parameters.ToArray())
            .AsNoTracking();
    }

    /// <summary>
    /// 把视图左连接产品/供应商/仓库/门店/公司后投影成 DTO
    /// </summary>
    /// <param name="logQueryable">视图查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>投影后的查询</returns>
    private async Task<IQueryable<StockActionLogDto>> ProjectAsync(IQueryable<StockActionLogView> logQueryable, CancellationToken cancellationToken)
    {
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        IQueryable<Supplier> supplierQueryable = await _supplierRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouseQueryable = await _warehouseRepository.GetQueryableAsync();
        IQueryable<Store> storeQueryable = await _storeRepository.GetQueryableAsync();
        IQueryable<Company> companyQueryable = await _companyRepository.GetQueryableAsync();

        cancellationToken.ThrowIfCancellationRequested();

        return from log in logQueryable
               join spu in spuQueryable on log.SpuId equals (long?)spu.Id into spuJoin
               from spu in spuJoin.DefaultIfEmpty()
               join supplier in supplierQueryable on (spu == null ? 0L : spu.SupplierId) equals supplier.Id into supplierJoin
               from supplier in supplierJoin.DefaultIfEmpty()
               join warehouse in warehouseQueryable on log.WarehouseId equals (long?)warehouse.Id into warehouseJoin
               from warehouse in warehouseJoin.DefaultIfEmpty()
               join store in storeQueryable on log.StoreId equals (long?)store.Id into storeJoin
               from store in storeJoin.DefaultIfEmpty()
               join company in companyQueryable on log.CompanyId equals (long?)company.Id into companyJoin
               from company in companyJoin.DefaultIfEmpty()
               select new StockActionLogDto
               {
                   ProductType = log.ProductType,
                   StockActionOrderType = log.StockActionOrderType,
                   StockActionOrderId = log.StockActionOrderId,
                   StockActionOrderNumber = log.StockActionOrderNumber,
                   RelationType = log.RelationType,
                   BusinessType = log.BusinessType,
                   StoreId = log.StoreId,
                   StoreCode = store == null ? string.Empty : store.Code,
                   StoreName = store == null ? string.Empty : store.Name,
                   CompanyId = log.CompanyId,
                   CompanyCode = company == null ? string.Empty : company.Code,
                   CompanyName = company == null ? string.Empty : company.Name,
                   SpuId = log.SpuId,
                   SpuCode = spu == null ? null : spu.Code,
                   SpuName = spu == null ? null : spu.Name,
                   SpuDescription = spu == null ? null : spu.Description,
                   SupplierId = spu == null ? null : spu.SupplierId,
                   SupplierCode = supplier == null ? null : supplier.Code,
                   SupplierName = supplier == null ? null : supplier.Name,
                   SkuId = log.SkuId,
                   WarehouseId = log.WarehouseId,
                   WarehouseCode = warehouse == null ? null : warehouse.Code,
                   WarehouseName = warehouse == null ? null : warehouse.Name,
                   Qty = log.Qty ?? 0d,
                   SkuAttributes = log.SkuAttributes,
                   SpuAttributes = spu == null ? null : spu.Attributes,
                   Remark = log.Remark,
                   FinisherId = log.FinisherId,
                   Finisher = log.Finisher,
                   FinishedTime = log.FinishedTime,
                   DegreesType = log.DegreesType,
               };
    }
}
