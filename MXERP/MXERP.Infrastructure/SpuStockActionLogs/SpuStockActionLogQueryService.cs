using Microsoft.EntityFrameworkCore;
using MXERP.Application.SpuStockActionLogs.Queries;
using MXERP.Domain.Companies;
using MXERP.Domain.Spus;
using MXERP.Domain.SpuStockActionLogs;
using MXERP.Domain.Stores;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Warehouses;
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
/// 视图按产品+仓库汇总, 没有 Id 列, 不能当实体登记仓储, 所以直接拿 DbContext 用 Set&lt;SpuStockActionLogView&gt;() 查。
/// </remarks>
[ScopedService]
public sealed class SpuStockActionLogQueryService : ISpuStockActionLogQueryService
{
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
    public SpuStockActionLogQueryService(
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
    public async Task<PagedResultDto<SpuStockActionLogDto>> GetPageAsync(GetPageSpuStockActionLogsQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        MXERPDbContext dbContext = DbContext;

        IQueryable<SpuStockActionLogView> logQueryable = dbContext.Set<SpuStockActionLogView>().AsNoTracking();

        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        IQueryable<Supplier> supplierQueryable = await _supplierRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouseQueryable = await _warehouseRepository.GetQueryableAsync();
        IQueryable<Store> storeQueryable = await _storeRepository.GetQueryableAsync();
        IQueryable<Company> companyQueryable = await _companyRepository.GetQueryableAsync();

        string? stockActionOrderNumber = query.StockActionOrderNumber;
        string? createdByName = query.CreatedByName;

        IQueryable<SpuStockActionLogDto> projected =
            from log in logQueryable
                .WhereIf(!string.IsNullOrWhiteSpace(query.ProductType), x => x.ProductType == query.ProductType)
                .WhereIf(!string.IsNullOrWhiteSpace(query.StockActionOrderType), x => x.StockActionOrderType == query.StockActionOrderType)
                .WhereIf(!string.IsNullOrWhiteSpace(stockActionOrderNumber), x => x.StockActionOrderNumber.Contains(stockActionOrderNumber!))
                .WhereIf(!string.IsNullOrWhiteSpace(query.RelationType), x => x.RelationType == query.RelationType)
                .WhereIf(!string.IsNullOrWhiteSpace(query.BusinessType), x => x.BusinessType == query.BusinessType)
                .WhereIf(query.StoreId.HasValue, x => x.StoreId == query.StoreId)
                .WhereIf(query.CompanyId.HasValue, x => x.CompanyId == query.CompanyId)
                .WhereIf(query.SpuId.HasValue, x => x.SpuId == query.SpuId)
                .WhereIf(query.WarehouseId.HasValue, x => x.WarehouseId == query.WarehouseId)
                .WhereIf(!string.IsNullOrWhiteSpace(createdByName), x => x.Finisher != null && x.Finisher.Contains(createdByName!))
                .WhereIf(query.CreatedOnStart.HasValue, x => x.FinishedTime >= query.CreatedOnStart)
                .WhereIf(query.CreatedOnEnd.HasValue, x => x.FinishedTime <= query.CreatedOnEnd)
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
            where !query.SupplierId.HasValue || (spu != null && spu.SupplierId == query.SupplierId)
            select new SpuStockActionLogDto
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
                SpuCode = spu == null ? string.Empty : spu.Code,
                SpuName = spu == null ? string.Empty : spu.Name,
                SpuDescription = spu == null ? null : spu.Description,
                SupplierId = spu == null ? null : spu.SupplierId,
                SupplierCode = supplier == null ? string.Empty : supplier.Code,
                SupplierName = supplier == null ? string.Empty : supplier.Name,
                WarehouseId = log.WarehouseId,
                WarehouseCode = warehouse == null ? string.Empty : warehouse.Code,
                WarehouseName = warehouse == null ? string.Empty : warehouse.Name,
                Qty = log.Qty,
                Remark = log.Remark,
                FinisherId = log.FinisherId,
                Finisher = log.Finisher,
                FinishedTime = log.FinishedTime,
                SpuAttributes = spu == null ? null : spu.Attributes,
            };

        int totalCount = await projected.CountAsync(cancellationToken);

        List<SpuStockActionLogDto> items = await projected
            .OrderByDescending(x => x.FinishedTime)
            .PageBy(query)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<SpuStockActionLogDto>(totalCount, items);
    }
}
