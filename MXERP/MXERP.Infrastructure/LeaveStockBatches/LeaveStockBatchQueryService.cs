using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.AuditLogs.Queries;
using MXERP.Application.Common.Contracts;
using MXERP.Application.LeaveStockBatches.Queries;
using MXERP.Domain.Brands;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Companies;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.Departments;
using MXERP.Domain.Employees;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Skus;
using MXERP.Domain.Spus;
using MXERP.Domain.Stores;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Warehouses;
using MXERP.Domain.WorkSteps;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.Exceptions;

namespace MXERP.Infrastructure.LeaveStockBatches;

/// <summary>
/// 出库批次查询服务实现: 对齐 Java 侧 LeaveStockBatchQueryServiceImpl + 三个 QueryMapper 的语义
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public sealed class LeaveStockBatchQueryService : ILeaveStockBatchQueryService
{
    private readonly IReadOnlyRepository<LeaveStockBatch> _leaveStockBatchRepository;
    private readonly IReadOnlyRepository<LeaveStockBatchItem> _leaveStockBatchItemRepository;
    private readonly IReadOnlyRepository<LeaveStockBatchWorkStep> _leaveStockBatchWorkStepRepository;
    private readonly IReadOnlyRepository<LeaveStockBatchTracking> _leaveStockBatchTrackingRepository;
    private readonly IReadOnlyRepository<Department> _departmentRepository;
    private readonly IReadOnlyRepository<Store> _storeRepository;
    private readonly IReadOnlyRepository<Company> _companyRepository;
    private readonly IReadOnlyRepository<SalesSpu> _salesSpuRepository;
    private readonly IReadOnlyRepository<CustomerSpu> _customerSpuRepository;
    private readonly IReadOnlyRepository<Brand> _brandRepository;
    private readonly IReadOnlyRepository<Spu> _spuRepository;
    private readonly IReadOnlyRepository<Supplier> _supplierRepository;
    private readonly IReadOnlyRepository<Warehouse> _warehouseRepository;
    private readonly IReadOnlyRepository<Sku> _skuRepository;
    private readonly IReadOnlyRepository<WorkStep> _workStepRepository;
    private readonly IReadOnlyRepository<Employee> _employeeRepository;
    private readonly IAuditLogQueryService _auditLogQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="leaveStockBatchRepository">出库批次仓储</param>
    /// <param name="leaveStockBatchItemRepository">出库批次项仓储</param>
    /// <param name="leaveStockBatchWorkStepRepository">出库批次工序仓储</param>
    /// <param name="leaveStockBatchTrackingRepository">出库批次跟踪仓储</param>
    /// <param name="departmentRepository">部门仓储</param>
    /// <param name="storeRepository">门店仓储</param>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="customerSpuRepository">客人产品仓储</param>
    /// <param name="brandRepository">品牌仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="supplierRepository">供应商仓储</param>
    /// <param name="warehouseRepository">仓库仓储</param>
    /// <param name="skuRepository">Sku仓储</param>
    /// <param name="workStepRepository">工序仓储</param>
    /// <param name="employeeRepository">员工仓储</param>
    /// <param name="auditLogQueryService">操作日志查询服务</param>
    public LeaveStockBatchQueryService(
        IReadOnlyRepository<LeaveStockBatch> leaveStockBatchRepository,
        IReadOnlyRepository<LeaveStockBatchItem> leaveStockBatchItemRepository,
        IReadOnlyRepository<LeaveStockBatchWorkStep> leaveStockBatchWorkStepRepository,
        IReadOnlyRepository<LeaveStockBatchTracking> leaveStockBatchTrackingRepository,
        IReadOnlyRepository<Department> departmentRepository,
        IReadOnlyRepository<Store> storeRepository,
        IReadOnlyRepository<Company> companyRepository,
        IReadOnlyRepository<SalesSpu> salesSpuRepository,
        IReadOnlyRepository<CustomerSpu> customerSpuRepository,
        IReadOnlyRepository<Brand> brandRepository,
        IReadOnlyRepository<Spu> spuRepository,
        IReadOnlyRepository<Supplier> supplierRepository,
        IReadOnlyRepository<Warehouse> warehouseRepository,
        IReadOnlyRepository<Sku> skuRepository,
        IReadOnlyRepository<WorkStep> workStepRepository,
        IReadOnlyRepository<Employee> employeeRepository,
        IAuditLogQueryService auditLogQueryService)
    {
        _leaveStockBatchRepository = leaveStockBatchRepository;
        _leaveStockBatchItemRepository = leaveStockBatchItemRepository;
        _leaveStockBatchWorkStepRepository = leaveStockBatchWorkStepRepository;
        _leaveStockBatchTrackingRepository = leaveStockBatchTrackingRepository;
        _departmentRepository = departmentRepository;
        _storeRepository = storeRepository;
        _companyRepository = companyRepository;
        _salesSpuRepository = salesSpuRepository;
        _customerSpuRepository = customerSpuRepository;
        _brandRepository = brandRepository;
        _spuRepository = spuRepository;
        _supplierRepository = supplierRepository;
        _warehouseRepository = warehouseRepository;
        _skuRepository = skuRepository;
        _workStepRepository = workStepRepository;
        _employeeRepository = employeeRepository;
        _auditLogQueryService = auditLogQueryService;
    }

    /// <inheritdoc />
    public async Task<LeaveStockBatchDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<LeaveStockBatchRow> rowQueryable = await BuildRowQueryableAsync(cancellationToken);
        LeaveStockBatchRow? row = await rowQueryable.FirstOrDefaultAsync(x => x.Batch.Id == id, cancellationToken);
        if (row is null)
        {
            throw new UserFriendlyException("出库批次不存在!");
        }

        LeaveStockBatchDto dto = ToDto(row);
        await FillDetailsAsync([dto], cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    public async Task<LeaveStockBatchDto> GetByNumberAsync(string number, CancellationToken cancellationToken = default)
    {
        IQueryable<LeaveStockBatchRow> rowQueryable = await BuildRowQueryableAsync(cancellationToken);
        LeaveStockBatchRow? row = await rowQueryable.FirstOrDefaultAsync(x => x.Batch.Number == number, cancellationToken);
        if (row is null)
        {
            throw new UserFriendlyException("出库批次不存在!");
        }

        LeaveStockBatchDto dto = ToDto(row);
        await FillDetailsAsync([dto], cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockBatchDto>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default)
    {
        List<long> idList = ids.Distinct().ToList();
        if (idList.Count == 0)
        {
            return [];
        }

        IQueryable<LeaveStockBatchRow> rowQueryable = await BuildRowQueryableAsync(cancellationToken);
        List<LeaveStockBatchRow> rows = await rowQueryable
            .Where(x => idList.Contains(x.Batch.Id))
            .OrderBy(x => x.Batch.RelationItemId)
            .ThenByDescending(x => x.Batch.CreationTime)
            .ToListAsync(cancellationToken);
        List<LeaveStockBatchDto> list = rows.Select(ToDto).ToList();
        await FillDetailsAsync(list, cancellationToken);
        return list;
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockBatchDto>> GetByNumberOrCustomerPONumberAsync(string number, CancellationToken cancellationToken = default)
    {
        IQueryable<LeaveStockBatchRow> rowQueryable = await BuildRowQueryableAsync(cancellationToken);
        LeaveStockBatchRow? row = await rowQueryable.FirstOrDefaultAsync(x => x.Batch.Number == number, cancellationToken);
        if (row is not null)
        {
            LeaveStockBatchDto model = ToDto(row);
            await FillDetailsAsync([model], cancellationToken);
            return [model];
        }

        List<LeaveStockBatchRow> rows = await rowQueryable
            .Where(x => x.Batch.RelationCustomerPONumber == number && x.Batch.Status != nameof(LeaveStockBatchStatusEnum.Canceled))
            .OrderByDescending(x => x.Batch.CreationTime)
            .ToListAsync(cancellationToken);
        List<LeaveStockBatchDto> list = rows.Select(ToDto).ToList();
        await FillDetailsAsync(list, cancellationToken);
        return list;
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockBatchItemDto>> GetItemListAsync(long leaveStockBatchId, CancellationToken cancellationToken = default)
    {
        IQueryable<LeaveStockBatchItemJoinShape> itemQueryable = await BuildItemQueryableAsync([leaveStockBatchId], cancellationToken);
        return await itemQueryable.ProjectToType<LeaveStockBatchItemDto>().ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockBatchDto>> GetListByRelationAsync(string relationType, long relationId, long? relationItemId, CancellationToken cancellationToken = default)
    {
        IQueryable<LeaveStockBatchRow> rowQueryable = await BuildRowQueryableAsync(cancellationToken);
        IQueryable<LeaveStockBatchRow> filtered = rowQueryable.Where(x => x.Batch.RelationType == relationType && x.Batch.RelationId == relationId);
        filtered = relationItemId == null
            ? filtered.Where(x => x.Batch.RelationItemId == null)
            : filtered.Where(x => x.Batch.RelationItemId == relationItemId);
        List<LeaveStockBatchRow> rows = await filtered
            .Where(x => x.Batch.Status != nameof(LeaveStockBatchStatusEnum.Canceled))
            .OrderByDescending(x => x.Batch.CreationTime)
            .ToListAsync(cancellationToken);
        List<LeaveStockBatchDto> list = rows.Select(ToDto).ToList();
        await FillWorkStepsAndTrackingsAsync(list, cancellationToken);
        return list;
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockBatchDto>> GetListByNumberAsync(string number, CancellationToken cancellationToken = default)
    {
        IQueryable<LeaveStockBatchRow> rowQueryable = await BuildRowQueryableAsync(cancellationToken);
        LeaveStockBatchRow? row = await rowQueryable.FirstOrDefaultAsync(x => x.Batch.Number == number && x.Batch.Status != nameof(LeaveStockBatchStatusEnum.Canceled), cancellationToken);
        List<LeaveStockBatchDto> list;
        if (row is not null)
        {
            list = [ToDto(row)];
        }
        else
        {
            List<LeaveStockBatchRow> rows = await rowQueryable
                .Where(x => x.Batch.RelationNumber == number
                    && x.Batch.RelationType == nameof(BusinessOrderTypeEnum.RetailOrder)
                    && x.Batch.Status != nameof(LeaveStockBatchStatusEnum.Canceled))
                .OrderByDescending(x => x.Batch.CreationTime)
                .ToListAsync(cancellationToken);
            list = rows.Select(ToDto).ToList();
        }

        if (list.Count == 0)
        {
            throw new UserFriendlyException("出库批次不存在!");
        }

        await FillDetailsAsync(list, cancellationToken);
        return list;
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockBatchBillDto>> GetBillsByNumberAsync(string number, CancellationToken cancellationToken = default)
    {
        IQueryable<LeaveStockBatchBillRow> billQueryable = await BuildBillRowQueryableAsync(cancellationToken);
        List<LeaveStockBatchBillRow> rows = await billQueryable
            .Where(x => x.Batch.Number == number)
            .ToListAsync(cancellationToken);
        if (rows.Count == 0)
        {
            rows = await billQueryable
                .Where(x => x.Batch.RelationNumber == number && x.Batch.RelationType == nameof(BusinessOrderTypeEnum.RetailOrder))
                .OrderByDescending(x => x.Batch.CreationTime)
                .ToListAsync(cancellationToken);
        }

        if (rows.Count == 0)
        {
            throw new UserFriendlyException("出库批次不存在!");
        }

        return rows.Select(ToBillDto).ToList();
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<LeaveStockBatchBillDto>> GetPageBillsAsync(GetPageLeaveStockBatchBillsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<LeaveStockBatchBillRow> billQueryable = await BuildBillRowQueryableAsync(cancellationToken);
        IQueryable<LeaveStockBatchBillRow> filtered = billQueryable
            .Where(x => x.Batch.Status == nameof(LeaveStockBatchStatusEnum.Finished));
        filtered = filtered.WhereIf(!query.ProductType.IsNullOrWhiteSpace(), x => x.Batch.ProductType == query.ProductType);
        filtered = filtered.WhereIf(!query.Number.IsNullOrWhiteSpace(), x => x.Batch.Number.Contains(query.Number!));
        filtered = filtered.WhereIf(!query.RelationType.IsNullOrWhiteSpace(), x => x.Batch.RelationType == query.RelationType);
        filtered = filtered.WhereIf(!query.RelationNumber.IsNullOrWhiteSpace(), x => x.Batch.RelationNumber.Contains(query.RelationNumber!));
        filtered = filtered.WhereIf(!query.RelationCustomerOrderNumber.IsNullOrWhiteSpace(), x => x.Batch.RelationCustomerOrderNumber!.Contains(query.RelationCustomerOrderNumber!));
        filtered = filtered.WhereIf(!query.RelationCustomerPONumber.IsNullOrWhiteSpace(), x => x.Batch.RelationCustomerPONumber!.Contains(query.RelationCustomerPONumber!));
        filtered = filtered.WhereIf(!query.RelationOrderRef.IsNullOrWhiteSpace(), x => x.Batch.RelationOrderRef!.Contains(query.RelationOrderRef!));
        filtered = filtered.WhereIf(query.StoreId is not null, x => x.Batch.StoreId == query.StoreId);
        filtered = filtered.WhereIf(query.CompanyId is not null, x => x.Batch.CompanyId == query.CompanyId);
        filtered = filtered.WhereIf(!query.SalesSpuCode.IsNullOrWhiteSpace(), x => x.SalesSpu != null && x.SalesSpu.Code == query.SalesSpuCode);
        filtered = filtered.WhereIf(!query.CustomerSpuCode.IsNullOrWhiteSpace(), x => x.CustomerSpu != null && x.CustomerSpu.Code.Contains(query.CustomerSpuCode!));
        filtered = filtered.WhereIf(query.SpuId is not null, x => x.Group.SpuId == query.SpuId);
        filtered = filtered.WhereIf(query.NotInKeys.Count > 0, x => !query.NotInKeys.Contains(x.Batch.Id + "|" + (x.Group.SalesSpuId ?? 0) + "|" + x.Group.SpuId));
        filtered = filtered.WhereIf(!query.CreatedByName.IsNullOrWhiteSpace(), x => x.Batch.Creator.Contains(query.CreatedByName!));
        filtered = filtered.WhereIf(query.CreatedOnStart is not null, x => x.Batch.CreationTime >= query.CreatedOnStart);
        filtered = filtered.WhereIf(query.CreatedOnEnd is not null, x => x.Batch.CreationTime <= query.CreatedOnEnd);
        filtered = filtered.WhereIf(query.FinishedTimeStart is not null, x => x.Batch.FinishedTime >= query.FinishedTimeStart);
        filtered = filtered.WhereIf(query.FinishedTimeEnd is not null, x => x.Batch.FinishedTime <= query.FinishedTimeEnd);

        int totalCount = await filtered.CountAsync(cancellationToken);
        List<LeaveStockBatchBillRow> rows = await filtered
            .OrderByDescending(x => x.Batch.RelationItemId)
            .ThenByDescending(x => x.Batch.CreationTime)
            .PageBy(query)
            .ToListAsync(cancellationToken);
        return new PagedResultDto<LeaveStockBatchBillDto>(totalCount, rows.Select(ToBillDto).ToList());
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<LeaveStockBatchDto>> GetPageAsync(GetPageLeaveStockBatchsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<LeaveStockBatchRow> rowQueryable = await BuildRowQueryableAsync(cancellationToken);
        IQueryable<LeaveStockBatchRow> filtered = rowQueryable;
        filtered = filtered.WhereIf(!query.ProductType.IsNullOrWhiteSpace(), x => x.Batch.ProductType == query.ProductType);
        filtered = filtered.WhereIf(!query.Number.IsNullOrWhiteSpace(), x => x.Batch.Number.Contains(query.Number!));
        filtered = filtered.WhereIf(!query.PurchaseBatchNumber.IsNullOrWhiteSpace(), x => x.Batch.PurchaseBatchNumber!.Contains(query.PurchaseBatchNumber!));
        filtered = filtered.WhereIf(!query.RelationType.IsNullOrWhiteSpace(), x => x.Batch.RelationType == query.RelationType);
        filtered = filtered.WhereIf(query.RelationItemId is not null, x => x.Batch.RelationItemId == query.RelationItemId);
        filtered = filtered.WhereIf(!query.RelationNumber.IsNullOrWhiteSpace(), x => x.Batch.RelationNumber.Contains(query.RelationNumber!));
        filtered = filtered.WhereIf(!query.RelationCustomerOrderNumber.IsNullOrWhiteSpace(), x => x.Batch.RelationCustomerOrderNumber!.Contains(query.RelationCustomerOrderNumber!));
        filtered = filtered.WhereIf(!query.RelationCustomerPONumber.IsNullOrWhiteSpace(), x => x.Batch.RelationCustomerPONumber!.Contains(query.RelationCustomerPONumber!));
        filtered = filtered.WhereIf(!query.RelationOrderRef.IsNullOrWhiteSpace(), x => x.Batch.RelationOrderRef!.Contains(query.RelationOrderRef!));
        filtered = filtered.WhereIf(!query.CreatedByName.IsNullOrWhiteSpace(), x => x.Batch.Creator.Contains(query.CreatedByName!));
        filtered = filtered.WhereIf(query.CreatedOnStart is not null, x => x.Batch.CreationTime >= query.CreatedOnStart);
        filtered = filtered.WhereIf(query.CreatedOnEnd is not null, x => x.Batch.CreationTime <= query.CreatedOnEnd);
        filtered = filtered.WhereIf(query.FinishedTimeStart is not null, x => x.Batch.FinishedTime >= query.FinishedTimeStart);
        filtered = filtered.WhereIf(query.FinishedTimeEnd is not null, x => x.Batch.FinishedTime <= query.FinishedTimeEnd);
        filtered = filtered.WhereIf(query.IsPrinted is not null, x => x.Batch.IsPrinted == query.IsPrinted);
        filtered = filtered.WhereIf(query.StoreId is not null, x => x.Batch.StoreId == query.StoreId);
        filtered = filtered.WhereIf(query.CompanyId is not null, x => x.Batch.CompanyId == query.CompanyId);
        filtered = filtered.WhereIf(!query.Status.IsNullOrWhiteSpace(), x => x.Batch.Status == query.Status);
        filtered = filtered.WhereIf(query.Status.IsNullOrWhiteSpace(), x => x.Batch.Status != nameof(LeaveStockBatchStatusEnum.Canceled));

        int totalCount = await filtered.CountAsync(cancellationToken);
        List<LeaveStockBatchRow> rows = await filtered
            .OrderByDescending(x => x.Batch.CreationTime)
            .ThenByDescending(x => x.Batch.Number)
            .PageBy(query)
            .ToListAsync(cancellationToken);
        List<LeaveStockBatchDto> list = rows.Select(ToDto).ToList();
        await FillWorkStepsAndTrackingsAsync(list, cancellationToken);
        return new PagedResultDto<LeaveStockBatchDto>(totalCount, list);
    }

    /// <summary>
    /// 出库批次主体查询(左连首条明细带出的销售产品/客人产品/产品/仓库, 以及部门/门店/公司)
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>查询</returns>
    private async Task<IQueryable<LeaveStockBatchRow>> BuildRowQueryableAsync(CancellationToken cancellationToken)
    {
        IQueryable<LeaveStockBatch> batchQueryable = await _leaveStockBatchRepository.GetQueryableAsync();
        IQueryable<LeaveStockBatchItem> itemQueryable = await _leaveStockBatchItemRepository.GetQueryableAsync();
        IQueryable<Department> departmentQueryable = await _departmentRepository.GetQueryableAsync();
        IQueryable<Store> storeQueryable = await _storeRepository.GetQueryableAsync();
        IQueryable<Company> companyQueryable = await _companyRepository.GetQueryableAsync();
        IQueryable<SalesSpu> salesSpuQueryable = await _salesSpuRepository.GetQueryableAsync();
        IQueryable<CustomerSpu> customerSpuQueryable = await _customerSpuRepository.GetQueryableAsync();
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouseQueryable = await _warehouseRepository.GetQueryableAsync();

        // Java 侧用 OUTER APPLY (SELECT TOP 1 ... ORDER BY lbi.Id) 取首条明细, 这里等价地取每组最小 Id
        IQueryable<FirstItemRow> firstItemQueryable = itemQueryable
            .Where(x => x.LeaveStockBatchId != null)
            .GroupBy(x => x.LeaveStockBatchId!.Value)
            .Select(g => new FirstItemRow { LeaveStockBatchId = g.Key, ItemId = g.Min(x => x.Id) });

        return from batch in batchQueryable
               join first in firstItemQueryable on batch.Id equals first.LeaveStockBatchId into firstGroup
               from first in firstGroup.DefaultIfEmpty()
               join item in itemQueryable on (first == null ? 0L : first.ItemId) equals item.Id into itemGroup
               from item in itemGroup.DefaultIfEmpty()
               join department in departmentQueryable on batch.DepartmentId equals department.Id into departmentGroup
               from department in departmentGroup.DefaultIfEmpty()
               join store in storeQueryable on batch.StoreId equals store.Id into storeGroup
               from store in storeGroup.DefaultIfEmpty()
               join company in companyQueryable on batch.CompanyId equals company.Id into companyGroup
               from company in companyGroup.DefaultIfEmpty()
               join salesSpu in salesSpuQueryable on (item == null ? 0L : item.SalesSpuId ?? 0L) equals salesSpu.Id into salesSpuGroup
               from salesSpu in salesSpuGroup.DefaultIfEmpty()
               join customerSpu in customerSpuQueryable on (item == null ? 0L : item.CustomerSpuId ?? 0L) equals customerSpu.Id into customerSpuGroup
               from customerSpu in customerSpuGroup.DefaultIfEmpty()
               join spu in spuQueryable on (item == null ? 0L : item.SpuId) equals spu.Id into spuGroup
               from spu in spuGroup.DefaultIfEmpty()
               join warehouse in warehouseQueryable on (item == null ? 0L : item.WarehouseId) equals warehouse.Id into warehouseGroup
               from warehouse in warehouseGroup.DefaultIfEmpty()
               select new LeaveStockBatchRow
               {
                   Batch = batch,
                   Department = department,
                   Store = store,
                   Company = company,
                   SalesSpu = salesSpu,
                   CustomerSpu = customerSpu,
                   Spu = spu,
                   Warehouse = warehouse,
               };
    }

    /// <summary>
    /// 可开单查询(明细按 出库批次/销售产品/客人产品/产品 分组求和 未开单数量)
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>查询</returns>
    private async Task<IQueryable<LeaveStockBatchBillRow>> BuildBillRowQueryableAsync(CancellationToken cancellationToken)
    {
        IQueryable<LeaveStockBatchItem> itemQueryable = await _leaveStockBatchItemRepository.GetQueryableAsync();
        IQueryable<LeaveStockBatch> batchQueryable = await _leaveStockBatchRepository.GetQueryableAsync();
        IQueryable<Department> departmentQueryable = await _departmentRepository.GetQueryableAsync();
        IQueryable<Store> storeQueryable = await _storeRepository.GetQueryableAsync();
        IQueryable<Company> companyQueryable = await _companyRepository.GetQueryableAsync();
        IQueryable<SalesSpu> salesSpuQueryable = await _salesSpuRepository.GetQueryableAsync();
        IQueryable<CustomerSpu> customerSpuQueryable = await _customerSpuRepository.GetQueryableAsync();
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();

        IQueryable<BillGroup> groupQueryable = itemQueryable
            .Where(x => x.LeaveStockBatchId != null)
            .GroupBy(x => new { x.LeaveStockBatchId, x.SalesSpuId, x.CustomerSpuId, x.SpuId })
            .Select(g => new BillGroup
            {
                LeaveStockBatchId = g.Key.LeaveStockBatchId!.Value,
                SalesSpuId = g.Key.SalesSpuId,
                CustomerSpuId = g.Key.CustomerSpuId,
                SpuId = g.Key.SpuId,
                Qty = g.Sum(x => x.LeaveStockQty - x.BillingQty),
            });

        return from groupRow in groupQueryable
               join batch in batchQueryable on groupRow.LeaveStockBatchId equals batch.Id
               join store in storeQueryable on batch.StoreId equals store.Id into storeGroup
               from store in storeGroup.DefaultIfEmpty()
               join company in companyQueryable on batch.CompanyId equals company.Id into companyGroup
               from company in companyGroup.DefaultIfEmpty()
               join department in departmentQueryable on batch.DepartmentId equals department.Id into departmentGroup
               from department in departmentGroup.DefaultIfEmpty()
               join salesSpu in salesSpuQueryable on (groupRow.SalesSpuId ?? 0L) equals salesSpu.Id into salesSpuGroup
               from salesSpu in salesSpuGroup.DefaultIfEmpty()
               join customerSpu in customerSpuQueryable on (groupRow.CustomerSpuId ?? 0L) equals customerSpu.Id into customerSpuGroup
               from customerSpu in customerSpuGroup.DefaultIfEmpty()
               join spu in spuQueryable on groupRow.SpuId equals spu.Id into spuGroup
               from spu in spuGroup.DefaultIfEmpty()
               select new LeaveStockBatchBillRow
               {
                   Batch = batch,
                   Group = groupRow,
                   Department = department,
                   Store = store,
                   Company = company,
                   SalesSpu = salesSpu,
                   CustomerSpu = customerSpu,
                   Spu = spu,
               };
    }

    /// <summary>
    /// 明细查询(左连销售产品/客人产品/品牌/产品/供应商/仓库/Sku)
    /// </summary>
    /// <param name="leaveStockBatchIds">出库批次Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>查询</returns>
    private async Task<IQueryable<LeaveStockBatchItemJoinShape>> BuildItemQueryableAsync(IReadOnlyCollection<long> leaveStockBatchIds, CancellationToken cancellationToken)
    {
        IQueryable<LeaveStockBatchItem> itemQueryable = await _leaveStockBatchItemRepository.GetQueryableAsync();
        IQueryable<SalesSpu> salesSpuQueryable = await _salesSpuRepository.GetQueryableAsync();
        IQueryable<CustomerSpu> customerSpuQueryable = await _customerSpuRepository.GetQueryableAsync();
        IQueryable<Brand> brandQueryable = await _brandRepository.GetQueryableAsync();
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        IQueryable<Supplier> supplierQueryable = await _supplierRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouseQueryable = await _warehouseRepository.GetQueryableAsync();
        IQueryable<Sku> skuQueryable = await _skuRepository.GetQueryableAsync();

        return from item in itemQueryable
               where item.LeaveStockBatchId != null && leaveStockBatchIds.Contains(item.LeaveStockBatchId.Value)
               join salesSpu in salesSpuQueryable on (item.SalesSpuId ?? 0L) equals salesSpu.Id into salesSpuGroup
               from salesSpu in salesSpuGroup.DefaultIfEmpty()
               join customerSpu in customerSpuQueryable on (item.CustomerSpuId ?? 0L) equals customerSpu.Id into customerSpuGroup
               from customerSpu in customerSpuGroup.DefaultIfEmpty()
               join brand in brandQueryable on (customerSpu == null ? 0L : customerSpu.BrandId) equals brand.Id into brandGroup
               from brand in brandGroup.DefaultIfEmpty()
               join spu in spuQueryable on item.SpuId equals spu.Id into spuGroup
               from spu in spuGroup.DefaultIfEmpty()
               join supplier in supplierQueryable on (spu == null ? 0L : spu.SupplierId) equals supplier.Id into supplierGroup
               from supplier in supplierGroup.DefaultIfEmpty()
               join warehouse in warehouseQueryable on item.WarehouseId equals warehouse.Id into warehouseGroup
               from warehouse in warehouseGroup.DefaultIfEmpty()
               join sku in skuQueryable on item.SkuId equals sku.Id into skuGroup
               from sku in skuGroup.DefaultIfEmpty()
               orderby item.Id
               select new LeaveStockBatchItemJoinShape
               {
                   Item = item,
                   SalesSpu = salesSpu,
                   CustomerSpu = customerSpu,
                   Brand = brand,
                   Spu = spu,
                   Supplier = supplier,
                   Warehouse = warehouse,
                   Sku = sku,
               };
    }

    /// <summary>
    /// 回填明细/工序/跟踪/操作日志
    /// </summary>
    /// <param name="list">出库批次列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    private async Task FillDetailsAsync(List<LeaveStockBatchDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> ids = list.Select(x => x.Id).ToList();
        IQueryable<LeaveStockBatchItemJoinShape> itemQueryable = await BuildItemQueryableAsync(ids, cancellationToken);
        List<LeaveStockBatchItemDto> itemList = await itemQueryable.ProjectToType<LeaveStockBatchItemDto>().ToListAsync(cancellationToken);
        ILookup<long, LeaveStockBatchItemDto> itemLookup = itemList.ToLookup(x => x.LeaveStockBatchId);

        await FillWorkStepsAndTrackingsAsync(list, cancellationToken);

        foreach (LeaveStockBatchDto dto in list)
        {
            dto.SkuInfos = itemLookup[dto.Id].ToList();
            dto.AuditLogs = await _auditLogQueryService.GetListByAggregateAsync(nameof(LeaveStockBatch), dto.Id, cancellationToken);
        }
    }

    /// <summary>
    /// 回填工序与跟踪
    /// </summary>
    /// <param name="list">出库批次列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    private async Task FillWorkStepsAndTrackingsAsync(List<LeaveStockBatchDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> ids = list.Select(x => x.Id).ToList();
        IQueryable<LeaveStockBatchWorkStep> workStepQueryable = await _leaveStockBatchWorkStepRepository.GetQueryableAsync();
        IQueryable<WorkStep> masterWorkStepQueryable = await _workStepRepository.GetQueryableAsync();
        List<LeaveStockBatchWorkStepDto> workSteps = await (from link in workStepQueryable
                                                           where link.LeaveStockBatchId != null && ids.Contains(link.LeaveStockBatchId.Value)
                                                           join master in masterWorkStepQueryable on link.WorkStepId equals master.Id into masterGroup
                                                           from master in masterGroup.DefaultIfEmpty()
                                                           orderby master == null ? 0 : master.Sequence
                                                           select new LeaveStockBatchWorkStepDto
                                                           {
                                                               Id = link.Id,
                                                               LeaveStockBatchId = link.LeaveStockBatchId ?? 0,
                                                               WorkStepId = link.WorkStepId,
                                                               Sequence = master == null ? 0 : master.Sequence,
                                                               WorkStepCode = master == null ? string.Empty : master.Code,
                                                               WorkStepName = master == null ? string.Empty : master.Name,
                                                           }).ToListAsync(cancellationToken);
        ILookup<long, LeaveStockBatchWorkStepDto> workStepLookup = workSteps.ToLookup(x => x.LeaveStockBatchId);

        IQueryable<LeaveStockBatchTracking> trackingQueryable = await _leaveStockBatchTrackingRepository.GetQueryableAsync();
        IQueryable<Department> departmentQueryable = await _departmentRepository.GetQueryableAsync();
        IQueryable<Employee> employeeQueryable = await _employeeRepository.GetQueryableAsync();
        List<LeaveStockBatchTrackingDto> trackings = await (from tracking in trackingQueryable
                                                            where tracking.LeaveStockBatchId != null && ids.Contains(tracking.LeaveStockBatchId.Value)
                                                            join outDepartment in departmentQueryable on tracking.OutDepartmentId equals outDepartment.Id into outGroup
                                                            from outDepartment in outGroup.DefaultIfEmpty()
                                                            join inDepartment in departmentQueryable on tracking.InDepartmentId equals inDepartment.Id into inGroup
                                                            from inDepartment in inGroup.DefaultIfEmpty()
                                                            join master in masterWorkStepQueryable on (tracking.WorkStepId ?? 0L) equals master.Id into masterGroup
                                                            from master in masterGroup.DefaultIfEmpty()
                                                            join employee in employeeQueryable on tracking.EmployeeId equals employee.Id into employeeGroup
                                                            from employee in employeeGroup.DefaultIfEmpty()
                                                            orderby tracking.CreationTime
                                                            select new LeaveStockBatchTrackingDto
                                                            {
                                                                Id = tracking.Id,
                                                                LeaveStockBatchId = tracking.LeaveStockBatchId ?? 0,
                                                                OutDepartmentId = tracking.OutDepartmentId,
                                                                OutDepartmentName = outDepartment == null ? string.Empty : outDepartment.Name,
                                                                InDepartmentId = tracking.InDepartmentId,
                                                                InDepartmentName = inDepartment == null ? string.Empty : inDepartment.Name,
                                                                WorkStepId = tracking.WorkStepId,
                                                                WorkStepName = master == null ? null : master.Name,
                                                                Reason = tracking.Reason,
                                                                EmployeeId = tracking.EmployeeId,
                                                                EmployeeName = employee == null ? string.Empty : employee.Name,
                                                                CreationTime = tracking.CreationTime,
                                                            }).ToListAsync(cancellationToken);
        ILookup<long, LeaveStockBatchTrackingDto> trackingLookup = trackings.ToLookup(x => x.LeaveStockBatchId);

        foreach (LeaveStockBatchDto dto in list)
        {
            dto.LeaveStockBatchWorkSteps = workStepLookup[dto.Id].ToList();
            dto.LeaveStockBatchTrackings = trackingLookup[dto.Id].ToList();
        }
    }

    /// <summary>
    /// 行 -> 出库批次
    /// </summary>
    /// <param name="row">联表行</param>
    /// <returns>出库批次</returns>
    private static LeaveStockBatchDto ToDto(LeaveStockBatchRow row)
    {
        LeaveStockBatch batch = row.Batch;
        return new LeaveStockBatchDto
        {
            Id = batch.Id,
            ProductType = batch.ProductType,
            LeaveStockPlanId = batch.LeaveStockPlanId,
            Number = batch.Number,
            PurchaseBatchId = batch.PurchaseBatchId,
            PurchaseBatchNumber = batch.PurchaseBatchNumber,
            RelationType = batch.RelationType,
            RelationId = batch.RelationId,
            RelationItemId = batch.RelationItemId,
            RelationNumber = batch.RelationNumber,
            RelationCustomerOrderNumber = batch.RelationCustomerOrderNumber,
            RelationCustomerPONumber = batch.RelationCustomerPONumber,
            RelationOrderRef = batch.RelationOrderRef,
            DepartmentId = batch.DepartmentId,
            DepartmentCode = row.Department?.Code,
            DepartmentName = row.Department?.Name,
            StoreId = batch.StoreId,
            StoreCode = row.Store?.Code,
            StoreName = row.Store?.Name,
            CompanyId = batch.CompanyId,
            CompanyCode = row.Company?.Code,
            CompanyName = row.Company?.Name,
            SalesSpuId = row.SalesSpu?.Id,
            SalesSpuCode = row.SalesSpu?.Code,
            SalesSpuName = row.SalesSpu?.Name,
            SalesSpuDescription = row.SalesSpu?.Description,
            SalesSpuPacketInfo = row.SalesSpu?.BulkOrderPacketInfo,
            CustomerSpuId = row.CustomerSpu?.Id,
            CustomerSpuCode = row.CustomerSpu?.Code,
            CustomerSpuBagNumber = row.CustomerSpu?.BagNumber,
            SpuCode = row.Spu?.Code,
            WarehouseCode = row.Warehouse?.Code,
            Qty = batch.Qty,
            LeaveStockQty = batch.LeaveStockQty,
            BillingQty = batch.BillingQty,
            Status = batch.Status,
            IsPrinted = batch.IsPrinted,
            Remark = batch.Remark,
            Finisher = batch.Finisher,
            FinishedTime = batch.FinishedTime,
            CreationTime = batch.CreationTime,
            Creator = batch.Creator,
            LastModificationTime = batch.LastModificationTime,
            LastModifier = batch.LastModifier,
        };
    }

    /// <summary>
    /// 行 -> 可开单
    /// </summary>
    /// <param name="row">联表行</param>
    /// <returns>可开单</returns>
    private static LeaveStockBatchBillDto ToBillDto(LeaveStockBatchBillRow row)
    {
        LeaveStockBatch batch = row.Batch;
        BillGroup group = row.Group;
        return new LeaveStockBatchBillDto
        {
            Id = batch.Id,
            Key = batch.Id + "|" + (group.SalesSpuId ?? 0) + "|" + group.SpuId,
            ProductType = batch.ProductType,
            Number = batch.Number,
            RelationType = batch.RelationType,
            RelationId = batch.RelationId,
            RelationNumber = batch.RelationNumber,
            RelationCustomerOrderNumber = batch.RelationCustomerOrderNumber,
            RelationCustomerPONumber = batch.RelationCustomerPONumber,
            RelationOrderRef = batch.RelationOrderRef,
            DepartmentId = batch.DepartmentId,
            DepartmentCode = row.Department?.Code,
            DepartmentName = row.Department?.Name,
            StoreId = batch.StoreId,
            StoreCode = row.Store?.Code,
            StoreName = row.Store?.Name,
            CompanyId = batch.CompanyId,
            CompanyCode = row.Company?.Code,
            CompanyName = row.Company?.Name,
            SalesSpuId = group.SalesSpuId,
            SalesSpuCode = row.SalesSpu?.Code,
            SalesSpuName = row.SalesSpu?.Name,
            CustomerSpuId = group.CustomerSpuId,
            CustomerSpuCode = row.CustomerSpu?.Code,
            CustomerSpuBagNumber = row.CustomerSpu?.BagNumber,
            SpuId = group.SpuId,
            SpuCode = row.Spu?.Code ?? string.Empty,
            SpuName = row.Spu?.Name ?? string.Empty,
            Qty = group.Qty,
            CreationTime = batch.CreationTime,
            Creator = batch.Creator,
            LastModificationTime = batch.LastModificationTime,
            LastModifier = batch.LastModifier,
        };
    }

    /// <summary>
    /// 出库批次联表行
    /// </summary>
    private sealed class LeaveStockBatchRow
    {
        /// <summary>
        /// 出库批次
        /// </summary>
        public LeaveStockBatch Batch { get; set; } = null!;
        /// <summary>
        /// 部门
        /// </summary>
        public Department? Department { get; set; }
        /// <summary>
        /// 门店
        /// </summary>
        public Store? Store { get; set; }
        /// <summary>
        /// 公司
        /// </summary>
        public Company? Company { get; set; }
        /// <summary>
        /// 销售产品
        /// </summary>
        public SalesSpu? SalesSpu { get; set; }
        /// <summary>
        /// 客人产品
        /// </summary>
        public CustomerSpu? CustomerSpu { get; set; }
        /// <summary>
        /// 产品
        /// </summary>
        public Spu? Spu { get; set; }
        /// <summary>
        /// 仓库
        /// </summary>
        public Warehouse? Warehouse { get; set; }
    }

    /// <summary>
    /// 可开单联表行
    /// </summary>
    private sealed class LeaveStockBatchBillRow
    {
        /// <summary>
        /// 出库批次
        /// </summary>
        public LeaveStockBatch Batch { get; set; } = null!;
        /// <summary>
        /// 分组
        /// </summary>
        public BillGroup Group { get; set; } = null!;
        /// <summary>
        /// 部门
        /// </summary>
        public Department? Department { get; set; }
        /// <summary>
        /// 门店
        /// </summary>
        public Store? Store { get; set; }
        /// <summary>
        /// 公司
        /// </summary>
        public Company? Company { get; set; }
        /// <summary>
        /// 销售产品
        /// </summary>
        public SalesSpu? SalesSpu { get; set; }
        /// <summary>
        /// 客人产品
        /// </summary>
        public CustomerSpu? CustomerSpu { get; set; }
        /// <summary>
        /// 产品
        /// </summary>
        public Spu? Spu { get; set; }
    }

    /// <summary>
    /// 可开单分组
    /// </summary>
    private sealed class BillGroup
    {
        /// <summary>
        /// 出库批次Id
        /// </summary>
        public long LeaveStockBatchId { get; set; }
        /// <summary>
        /// 销售产品Id
        /// </summary>
        public long? SalesSpuId { get; set; }
        /// <summary>
        /// 客人产品Id
        /// </summary>
        public long? CustomerSpuId { get; set; }
        /// <summary>
        /// 产品Id
        /// </summary>
        public long SpuId { get; set; }
        /// <summary>
        /// 未开单数量
        /// </summary>
        public double Qty { get; set; }
    }

    /// <summary>
    /// 首条明细行
    /// </summary>
    private sealed class FirstItemRow
    {
        /// <summary>
        /// 出库批次Id
        /// </summary>
        public long LeaveStockBatchId { get; set; }
        /// <summary>
        /// 明细Id
        /// </summary>
        public long ItemId { get; set; }
    }
}

