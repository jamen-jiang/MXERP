using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.AuditLogs.Queries;
using MXERP.Application.Common.Contracts;
using MXERP.Application.PurchaseBatches.Queries;
using MXERP.Domain.Brands;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Companies;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.Departments;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.PurchaseBatches;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Spus;
using MXERP.Domain.Stores;
using MXERP.Domain.Suppliers;
using MXERP.Domain.Units;
using MXERP.Domain.Warehouses;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.PurchaseBatches;

/// <summary>
/// 采购批次查询服务: 对应 Java 侧 PurchaseBatchQueryServiceImpl
/// </summary>
/// <remarks>
/// 关联号(RelationNumber)、产品列表(SkuItems)、欠数(OweQty)、待出货数量(PendingLeaveStockQty)
/// 在 Java 侧由 mapper 的子查询拼装, 这里改为分步查询后回填。
/// </remarks>
[Dependency(ServiceLifetime.Scoped)]
public sealed class PurchaseBatchQueryService : IPurchaseBatchQueryService
{
    private readonly IReadOnlyRepository<PurchaseBatch> _purchaseBatchRepository;
    private readonly IReadOnlyRepository<PurchaseBatchItem> _purchaseBatchItemRepository;
    private readonly IReadOnlyRepository<LeaveStockBatch> _leaveStockBatchRepository;
    private readonly IReadOnlyRepository<LeaveStockBatchItem> _leaveStockBatchItemRepository;
    private readonly IReadOnlyRepository<Department> _departmentRepository;
    private readonly IReadOnlyRepository<Store> _storeRepository;
    private readonly IReadOnlyRepository<Company> _companyRepository;
    private readonly IReadOnlyRepository<SalesSpu> _salesSpuRepository;
    private readonly IReadOnlyRepository<CustomerSpu> _customerSpuRepository;
    private readonly IReadOnlyRepository<Brand> _brandRepository;
    private readonly IReadOnlyRepository<Spu> _spuRepository;
    private readonly IReadOnlyRepository<Supplier> _supplierRepository;
    private readonly IReadOnlyRepository<Warehouse> _warehouseRepository;
    private readonly IReadOnlyRepository<Unit> _unitRepository;
    private readonly IAuditLogQueryService _auditLogQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="purchaseBatchRepository">采购批次仓储</param>
    /// <param name="purchaseBatchItemRepository">采购批次项仓储</param>
    /// <param name="leaveStockBatchRepository">出库批次仓储</param>
    /// <param name="leaveStockBatchItemRepository">出库批次项仓储</param>
    /// <param name="departmentRepository">部门仓储</param>
    /// <param name="storeRepository">门店仓储</param>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="customerSpuRepository">客人镜种仓储</param>
    /// <param name="brandRepository">品牌仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="supplierRepository">供应商仓储</param>
    /// <param name="warehouseRepository">仓库仓储</param>
    /// <param name="unitRepository">单位仓储</param>
    /// <param name="auditLogQueryService">审计日志查询服务</param>
    public PurchaseBatchQueryService(
        IReadOnlyRepository<PurchaseBatch> purchaseBatchRepository,
        IReadOnlyRepository<PurchaseBatchItem> purchaseBatchItemRepository,
        IReadOnlyRepository<LeaveStockBatch> leaveStockBatchRepository,
        IReadOnlyRepository<LeaveStockBatchItem> leaveStockBatchItemRepository,
        IReadOnlyRepository<Department> departmentRepository,
        IReadOnlyRepository<Store> storeRepository,
        IReadOnlyRepository<Company> companyRepository,
        IReadOnlyRepository<SalesSpu> salesSpuRepository,
        IReadOnlyRepository<CustomerSpu> customerSpuRepository,
        IReadOnlyRepository<Brand> brandRepository,
        IReadOnlyRepository<Spu> spuRepository,
        IReadOnlyRepository<Supplier> supplierRepository,
        IReadOnlyRepository<Warehouse> warehouseRepository,
        IReadOnlyRepository<Unit> unitRepository,
        IAuditLogQueryService auditLogQueryService)
    {
        _purchaseBatchRepository = purchaseBatchRepository;
        _purchaseBatchItemRepository = purchaseBatchItemRepository;
        _leaveStockBatchRepository = leaveStockBatchRepository;
        _leaveStockBatchItemRepository = leaveStockBatchItemRepository;
        _departmentRepository = departmentRepository;
        _storeRepository = storeRepository;
        _companyRepository = companyRepository;
        _salesSpuRepository = salesSpuRepository;
        _customerSpuRepository = customerSpuRepository;
        _brandRepository = brandRepository;
        _spuRepository = spuRepository;
        _supplierRepository = supplierRepository;
        _warehouseRepository = warehouseRepository;
        _unitRepository = unitRepository;
        _auditLogQueryService = auditLogQueryService;
    }

    /// <inheritdoc />
    public async Task<PurchaseBatchDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<PurchaseBatch> queryable = await _purchaseBatchRepository.GetQueryableAsync();

        PurchaseBatchDto? dto = await queryable
            .Where(x => x.Id == id)
            .ProjectToType<PurchaseBatchDto>()
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
        {
            return null;
        }

        await FillDetailsAsync([dto], cancellationToken);

        return dto;
    }

    /// <inheritdoc />
    public async Task<List<PurchaseBatchDto>> GetListByRelationAsync(string relationType, long relationId, long? relationItemId, CancellationToken cancellationToken = default)
    {
        IQueryable<PurchaseBatch> queryable = await _purchaseBatchRepository.GetQueryableAsync();

        List<PurchaseBatchDto> list = await queryable
            .Where(x => x.RelationType == relationType && x.RelationId == relationId)
            .Where(x => relationItemId == null ? x.RelationItemId == null : x.RelationItemId == relationItemId)
            .Where(x => x.Status != nameof(PurchaseBatchStatusEnum.Canceled))
            .OrderByDescending(x => x.CreationTime)
            .ProjectToType<PurchaseBatchDto>()
            .ToListAsync(cancellationToken);

        await FillSummariesAsync(list, cancellationToken);

        return list;
    }

    /// <inheritdoc />
    public async Task<List<PurchaseBatchDto>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default)
    {
        List<long> idList = ids.Distinct().ToList();
        if (idList.Count == 0)
        {
            return [];
        }

        IQueryable<PurchaseBatch> queryable = await _purchaseBatchRepository.GetQueryableAsync();

        List<PurchaseBatchDto> list = await queryable
            .Where(x => idList.Contains(x.Id))
            .OrderByDescending(x => x.CreationTime)
            .ProjectToType<PurchaseBatchDto>()
            .ToListAsync(cancellationToken);

        await FillDetailsAsync(list, cancellationToken);

        return list;
    }

    /// <inheritdoc />
    public async Task<List<PurchaseBatchItemDto>> GetItemListAsync(long purchaseBatchId, CancellationToken cancellationToken = default)
    {
        IQueryable<PurchaseBatchItemJoinShape> queryable = await BuildItemQueryableAsync([purchaseBatchId], cancellationToken);
        List<PurchaseBatchItemDto> list = await queryable.ProjectToType<PurchaseBatchItemDto>().ToListAsync(cancellationToken);

        await FillItemQuantitiesAsync(list, cancellationToken);

        return list;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<PurchaseBatchDto>> GetPageAsync(GetPagePurchaseBatchsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<PurchaseBatch> queryable = await _purchaseBatchRepository.GetQueryableAsync();

        // 关联出库批次时, 关联Id/关联项Id 以出库批次上的为准(对齐 Java mapper 的 CASE WHEN lsb.Id IS NOT NULL)
        IQueryable<LeaveStockBatch> leaveStockBatchQueryable = await _leaveStockBatchRepository.GetQueryableAsync();
        IQueryable<long> leaveStockBatchIdQueryable = leaveStockBatchQueryable
            .Where(x => query.RelationItemId != null && x.RelationItemId == query.RelationItemId)
            .Select(x => x.Id);

        // 产品/供应商/仓库过滤走采购批次项子查询
        IQueryable<PurchaseBatchItem> itemQueryable = await _purchaseBatchItemRepository.GetQueryableAsync();

        IQueryable<long> spuMatchedIdQueryable = itemQueryable
            .Where(x => query.SpuId != null && x.SpuId == query.SpuId!.Value)
            .Select(x => x.PurchaseBatchId!.Value);

        IQueryable<long> warehouseMatchedIdQueryable = itemQueryable
            .Where(x => query.WarehouseId != null && x.WarehouseId == query.WarehouseId!.Value)
            .Select(x => x.PurchaseBatchId!.Value);

        IQueryable<long> salesSpuCodeMatchedIdQueryable = itemQueryable
            .Where(x => query.SalesSpuCode != null && x.SalesSpuCode == query.SalesSpuCode)
            .Select(x => x.PurchaseBatchId!.Value);

        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        IQueryable<long> supplierMatchedIdQueryable =
            from item in itemQueryable
            join spu in spuQueryable on item.SpuId equals spu.Id
            where query.SupplierId != null && spu.SupplierId == query.SupplierId!.Value
            select item.PurchaseBatchId!.Value;

        queryable = queryable
            .WhereIf(!query.ProductType.IsNullOrWhiteSpace(), x => x.ProductType == query.ProductType)
            .WhereIf(!query.Number.IsNullOrWhiteSpace(), x => x.Number.Contains(query.Number!))
            .WhereIf(!query.PurchaseOrderNumber.IsNullOrWhiteSpace(), x => x.PurchaseOrderNumber != null && x.PurchaseOrderNumber.Contains(query.PurchaseOrderNumber!))
            .WhereIf(!query.RelationType.IsNullOrWhiteSpace(), x => x.RelationType == query.RelationType)
            .WhereIf(query.RelationItemId is not null, x =>
                (x.RelationType == nameof(BusinessOrderTypeEnum.LeaveStockBatch) && leaveStockBatchIdQueryable.Contains(x.RelationId!.Value))
                || (x.RelationType != nameof(BusinessOrderTypeEnum.LeaveStockBatch) && x.RelationItemId == query.RelationItemId))
            .WhereIf(!query.RelationNumber.IsNullOrWhiteSpace(), x => x.RelationNumber != null && x.RelationNumber.Contains(query.RelationNumber!))
            .WhereIf(!query.RelationCustomerOrderNumber.IsNullOrWhiteSpace(), x => x.RelationCustomerOrderNumber != null && x.RelationCustomerOrderNumber.Contains(query.RelationCustomerOrderNumber!))
            .WhereIf(!query.RelationCustomerPONumber.IsNullOrWhiteSpace(), x => x.RelationCustomerPONumber != null && x.RelationCustomerPONumber.Contains(query.RelationCustomerPONumber!))
            .WhereIf(!query.RelationOrderRef.IsNullOrWhiteSpace(), x => x.RelationOrderRef != null && x.RelationOrderRef.Contains(query.RelationOrderRef!))
            .WhereIf(query.StoreId is not null, x => x.StoreId == query.StoreId)
            .WhereIf(query.CompanyId is not null, x => x.CompanyId == query.CompanyId)
            .WhereIf(query.SalesSpuCode is not null, x => salesSpuCodeMatchedIdQueryable.Contains(x.Id))
            .WhereIf(query.SpuId is not null, x => spuMatchedIdQueryable.Contains(x.Id))
            .WhereIf(query.SupplierId is not null, x => supplierMatchedIdQueryable.Contains(x.Id))
            .WhereIf(query.WarehouseId is not null, x => warehouseMatchedIdQueryable.Contains(x.Id))
            .WhereIf(!query.CreatedByName.IsNullOrWhiteSpace(), x => x.Creator.Contains(query.CreatedByName!))
            .WhereIf(query.CreatedOnStart is not null, x => x.CreationTime >= query.CreatedOnStart!.Value)
            .WhereIf(query.CreatedOnEnd is not null, x => x.CreationTime <= query.CreatedOnEnd!.Value)
            .WhereIf(!query.Status.IsNullOrWhiteSpace(), x => x.Status == query.Status)
            .WhereIf(query.Status.IsNullOrWhiteSpace(), x => x.Status != nameof(PurchaseBatchStatusEnum.Canceled));

        int totalCount = await queryable.CountAsync(cancellationToken);

        List<PurchaseBatchDto> list = await queryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ProjectToType<PurchaseBatchDto>()
            .ToListAsync(cancellationToken);

        await FillSummariesAsync(list, cancellationToken);

        return new PagedResultDto<PurchaseBatchDto>(totalCount, list);
    }

    /// <summary>
    /// 回填列表级汇总字段: 关联Id / 关联项Id / 部门 / 门店 / 公司 / 销售产品 / 产品列表 / 欠数 / 待出货数量
    /// </summary>
    /// <param name="list">采购批次列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillSummariesAsync(List<PurchaseBatchDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> batchIds = list.Select(x => x.Id).ToList();

        await FillRelationsAsync(list, cancellationToken);
        await FillDepartmentsAsync(list, cancellationToken);
        await FillStoresAsync(list, cancellationToken);
        await FillCompaniesAsync(list, cancellationToken);
        await FillSalesSpuAsync(list, cancellationToken);
        await FillSkuItemsAsync(list, cancellationToken);
        await FillPendingLeaveStockQtyAsync(list, cancellationToken);

        _ = batchIds;
    }

    /// <summary>
    /// 回填详情字段: 列表级汇总 + 产品明细 + 审计日志
    /// </summary>
    /// <param name="list">采购批次列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillDetailsAsync(List<PurchaseBatchDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        await FillSummariesAsync(list, cancellationToken);

        List<long> batchIds = list.Select(x => x.Id).ToList();
        IQueryable<PurchaseBatchItemJoinShape> itemQueryable = await BuildItemQueryableAsync(batchIds, cancellationToken);
        List<PurchaseBatchItemDto> itemList = await itemQueryable.ProjectToType<PurchaseBatchItemDto>().ToListAsync(cancellationToken);
        await FillItemQuantitiesAsync(itemList, cancellationToken);
        ILookup<long, PurchaseBatchItemDto> itemLookup = itemList.ToLookup(x => x.PurchaseBatchId);

        foreach (PurchaseBatchDto dto in list)
        {
            dto.SkuInfos = itemLookup[dto.Id].ToList();
            dto.AuditLogs = await _auditLogQueryService.GetListByAggregateAsync(nameof(PurchaseBatch), dto.Id, cancellationToken);
        }
    }

    /// <summary>
    /// 回填关联Id / 关联项Id: 关联出库批次时取批次上的关联Id与关联项Id
    /// </summary>
    /// <param name="list">采购批次列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillRelationsAsync(List<PurchaseBatchDto> list, CancellationToken cancellationToken)
    {
        List<long> relationIds = list
            .Where(x => x.RelationType == nameof(BusinessOrderTypeEnum.LeaveStockBatch) && x.RelationId is not null)
            .Select(x => x.RelationId!.Value)
            .Distinct()
            .ToList();

        if (relationIds.Count == 0)
        {
            return;
        }

        IQueryable<LeaveStockBatch> queryable = await _leaveStockBatchRepository.GetQueryableAsync();
        List<LeaveStockBatchRelationRow> rows = await queryable
            .Where(x => relationIds.Contains(x.Id))
            .Select(x => new LeaveStockBatchRelationRow
            {
                Id = x.Id,
                RelationId = x.RelationId,
                RelationItemId = x.RelationItemId,
            })
            .ToListAsync(cancellationToken);

        ILookup<long, LeaveStockBatchRelationRow> lookup = rows.ToLookup(x => x.Id);

        foreach (PurchaseBatchDto dto in list)
        {
            if (dto.RelationType != nameof(BusinessOrderTypeEnum.LeaveStockBatch) || dto.RelationId is null)
            {
                continue;
            }

            LeaveStockBatchRelationRow? row = lookup[dto.RelationId.Value].FirstOrDefault();
            if (row is null)
            {
                continue;
            }

            dto.RelationId = row.RelationId;
            dto.RelationItemId = row.RelationItemId;
        }
    }

    /// <summary>
    /// 回填部门代码与名称
    /// </summary>
    /// <param name="list">采购批次列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillDepartmentsAsync(List<PurchaseBatchDto> list, CancellationToken cancellationToken)
    {
        List<long> ids = list.Where(x => x.DepartmentId is not null).Select(x => x.DepartmentId!.Value).Distinct().ToList();
        if (ids.Count == 0)
        {
            return;
        }

        IQueryable<Department> queryable = await _departmentRepository.GetQueryableAsync();
        ILookup<long, DepartmentRow> lookup = (await queryable
            .Where(x => ids.Contains(x.Id))
            .Select(x => new DepartmentRow { Id = x.Id, Code = x.Code, Name = x.Name })
            .ToListAsync(cancellationToken))
            .ToLookup(x => x.Id);

        foreach (PurchaseBatchDto dto in list)
        {
            DepartmentRow? row = dto.DepartmentId is null ? null : lookup[dto.DepartmentId.Value].FirstOrDefault();
            dto.DepartmentCode = row?.Code;
            dto.DepartmentName = row?.Name;
        }
    }

    /// <summary>
    /// 回填门店代码与名称
    /// </summary>
    /// <param name="list">采购批次列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillStoresAsync(List<PurchaseBatchDto> list, CancellationToken cancellationToken)
    {
        IQueryable<PurchaseBatch> batchQueryable = await _purchaseBatchRepository.GetQueryableAsync();
        List<long> batchIds = list.Select(x => x.Id).ToList();

        List<StoreIdRow> rows = await batchQueryable
            .Where(x => batchIds.Contains(x.Id) && x.StoreId != null)
            .Select(x => new StoreIdRow { PurchaseBatchId = x.Id, StoreId = x.StoreId!.Value })
            .ToListAsync(cancellationToken);

        List<long> storeIds = rows.Select(x => x.StoreId).Distinct().ToList();
        if (storeIds.Count == 0)
        {
            return;
        }

        IQueryable<Store> queryable = await _storeRepository.GetQueryableAsync();
        ILookup<long, StoreRow> lookup = (await queryable
            .Where(x => storeIds.Contains(x.Id))
            .Select(x => new StoreRow { Id = x.Id, Code = x.Code, Name = x.Name })
            .ToListAsync(cancellationToken))
            .ToLookup(x => x.Id);

        Dictionary<long, long> storeIdByBatchId = rows.ToDictionary(x => x.PurchaseBatchId, x => x.StoreId);

        foreach (PurchaseBatchDto dto in list)
        {
            if (!storeIdByBatchId.TryGetValue(dto.Id, out long storeId))
            {
                continue;
            }

            StoreRow? row = lookup[storeId].FirstOrDefault();
            dto.StoreCode = row?.Code;
            dto.StoreName = row?.Name;
        }
    }

    /// <summary>
    /// 回填公司代码与名称
    /// </summary>
    /// <param name="list">采购批次列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillCompaniesAsync(List<PurchaseBatchDto> list, CancellationToken cancellationToken)
    {
        List<long> ids = list.Select(x => x.CompanyId).Distinct().ToList();
        if (ids.Count == 0)
        {
            return;
        }

        IQueryable<Company> queryable = await _companyRepository.GetQueryableAsync();
        ILookup<long, CompanyRow> lookup = (await queryable
            .Where(x => ids.Contains(x.Id))
            .Select(x => new CompanyRow { Id = x.Id, Code = x.Code, Name = x.Name })
            .ToListAsync(cancellationToken))
            .ToLookup(x => x.Id);

        foreach (PurchaseBatchDto dto in list)
        {
            CompanyRow? row = lookup[dto.CompanyId].FirstOrDefault();
            dto.CompanyCode = row?.Code;
            dto.CompanyName = row?.Name;
        }
    }

    /// <summary>
    /// 回填销售产品: 取批次首个采购批次项的销售产品
    /// </summary>
    /// <param name="list">采购批次列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillSalesSpuAsync(List<PurchaseBatchDto> list, CancellationToken cancellationToken)
    {
        List<long> batchIds = list.Select(x => x.Id).ToList();
        IQueryable<PurchaseBatchItem> itemQueryable = await _purchaseBatchItemRepository.GetQueryableAsync();

        List<FirstItemRow> rows = await itemQueryable
            .Where(x => x.PurchaseBatchId != null && batchIds.Contains(x.PurchaseBatchId.Value) && x.SalesSpuId != null)
            .Select(x => new FirstItemRow { PurchaseBatchId = x.PurchaseBatchId!.Value, SalesSpuId = x.SalesSpuId!.Value, ItemId = x.Id })
            .ToListAsync(cancellationToken);

        Dictionary<long, long> salesSpuIdByBatchId = rows
            .GroupBy(x => x.PurchaseBatchId)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.ItemId).First().SalesSpuId);

        if (salesSpuIdByBatchId.Count == 0)
        {
            return;
        }

        List<long> salesSpuIds = salesSpuIdByBatchId.Values.Distinct().ToList();
        IQueryable<SalesSpu> salesSpuQueryable = await _salesSpuRepository.GetQueryableAsync();
        ILookup<long, SalesSpuRow> lookup = (await salesSpuQueryable
            .Where(x => salesSpuIds.Contains(x.Id))
            .Select(x => new SalesSpuRow { Id = x.Id, Code = x.Code, Name = x.Name, Description = x.Description })
            .ToListAsync(cancellationToken))
            .ToLookup(x => x.Id);

        foreach (PurchaseBatchDto dto in list)
        {
            if (!salesSpuIdByBatchId.TryGetValue(dto.Id, out long salesSpuId))
            {
                continue;
            }

            SalesSpuRow? row = lookup[salesSpuId].FirstOrDefault();
            if (row is null)
            {
                continue;
            }

            dto.SalesSpuId = row.Id;
            dto.SalesSpuCode = row.Code;
            dto.SalesSpuName = row.Name;
            dto.SalesSpuDescription = row.Description;
        }
    }

    /// <summary>
    /// 回填产品列表拼接串(产品代码|产品名称|仓库代码)与欠数
    /// </summary>
    /// <param name="list">采购批次列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillSkuItemsAsync(List<PurchaseBatchDto> list, CancellationToken cancellationToken)
    {
        List<long> batchIds = list.Select(x => x.Id).ToList();
        IQueryable<PurchaseBatchItem> itemQueryable = await _purchaseBatchItemRepository.GetQueryableAsync();

        List<SkuItemRow> rows = await itemQueryable
            .Where(x => x.PurchaseBatchId != null && batchIds.Contains(x.PurchaseBatchId.Value))
            .Select(x => new SkuItemRow { PurchaseBatchId = x.PurchaseBatchId!.Value, SpuId = x.SpuId, WarehouseId = x.WarehouseId })
            .Distinct()
            .ToListAsync(cancellationToken);

        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        ILookup<long, string> spuCodeLookup = (await spuQueryable
            .Where(x => rows.Select(r => r.SpuId).Contains(x.Id))
            .Select(x => new SpuRow { Id = x.Id, Code = x.Code, Name = x.Name })
            .ToListAsync(cancellationToken))
            .ToLookup(x => x.Id, x => x.Code ?? string.Empty);

        IQueryable<Warehouse> warehouseQueryable = await _warehouseRepository.GetQueryableAsync();
        ILookup<long, string> warehouseCodeLookup = (await warehouseQueryable
            .Where(x => rows.Select(r => r.WarehouseId).Contains(x.Id))
            .Select(x => new WarehouseRow { Id = x.Id, Code = x.Code })
            .ToListAsync(cancellationToken))
            .ToLookup(x => x.Id, x => x.Code ?? string.Empty);

        ILookup<long, SkuItemRow> lookup = rows.ToLookup(x => x.PurchaseBatchId);

        foreach (PurchaseBatchDto dto in list)
        {
            List<string> items = lookup[dto.Id]
                .Select(x => new
                {
                    SpuCode = spuCodeLookup[x.SpuId].FirstOrDefault(),
                    WarehouseCode = warehouseCodeLookup[x.WarehouseId].FirstOrDefault(),
                })
                .Where(x => !string.IsNullOrEmpty(x.SpuCode) && !string.IsNullOrEmpty(x.WarehouseCode))
                .Select(x => x.SpuCode + "|" + x.WarehouseCode)
                .Distinct()
                .ToList();

            dto.SkuItems = string.Join(" , ", items);
            dto.OweQty = dto.Qty - dto.LeaveStockQty;
        }
    }

    /// <summary>
    /// 回填待出货数量: 状态为 Pending 的出库批次数量合计
    /// </summary>
    /// <param name="list">采购批次列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillPendingLeaveStockQtyAsync(List<PurchaseBatchDto> list, CancellationToken cancellationToken)
    {
        List<long> batchIds = list.Select(x => x.Id).ToList();
        IQueryable<LeaveStockBatch> queryable = await _leaveStockBatchRepository.GetQueryableAsync();

        List<PendingRow> rows = await queryable
            .Where(x => x.PurchaseBatchId != null && batchIds.Contains(x.PurchaseBatchId.Value) && x.Status == nameof(LeaveStockBatchStatusEnum.Pending))
            .GroupBy(x => x.PurchaseBatchId!.Value)
            .Select(g => new PendingRow { PurchaseBatchId = g.Key, Qty = g.Sum(x => x.Qty) })
            .ToListAsync(cancellationToken);

        Dictionary<long, double> qtyByBatchId = rows.ToDictionary(x => x.PurchaseBatchId, x => x.Qty);

        foreach (PurchaseBatchDto dto in list)
        {
            dto.PendingLeaveStockQty = qtyByBatchId.TryGetValue(dto.Id, out double qty) ? qty : 0d;
        }
    }

    /// <summary>
    /// 回填采购批次项的待出货数量与可出货数量
    /// </summary>
    /// <remarks>
    /// 对齐 Java 侧 mapper 的相关子查询: 待出货数量 = 状态为 Pending 的出库批次项数量合计;
    /// 可出货数量 = 欠数 - 待出货数量(Java 侧是 PurchaseBatchItemResponse 的计算属性)。
    /// </remarks>
    /// <param name="list">采购批次项列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillItemQuantitiesAsync(List<PurchaseBatchItemDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> itemIds = list.Select(x => x.Id).ToList();
        IQueryable<LeaveStockBatch> batchQueryable = await _leaveStockBatchRepository.GetQueryableAsync();
        IQueryable<LeaveStockBatchItem> batchItemQueryable = await _leaveStockBatchItemRepository.GetQueryableAsync();

        List<PendingLeaveStockItemRow> rows = await (
                from batch in batchQueryable
                join batchItem in batchItemQueryable on (long?)batch.Id equals batchItem.LeaveStockBatchId
                where batch.Status == nameof(LeaveStockBatchStatusEnum.Pending)
                    && batchItem.PurchaseBatchItemId != null
                    && itemIds.Contains(batchItem.PurchaseBatchItemId.Value)
                group batchItem by batchItem.PurchaseBatchItemId!.Value
                into g
                select new PendingLeaveStockItemRow { PurchaseBatchItemId = g.Key, Qty = g.Sum(x => x.Qty) })
            .ToListAsync(cancellationToken);

        Dictionary<long, double> qtyByItemId = rows.ToDictionary(x => x.PurchaseBatchItemId, x => x.Qty);

        foreach (PurchaseBatchItemDto dto in list)
        {
            double pendingQty = qtyByItemId.TryGetValue(dto.Id, out double qty) ? qty : 0d;
            dto.PendingLeaveStockQty = pendingQty;
            dto.CanLeaveStockQty = (dto.OweQty ?? 0d) - pendingQty;
        }
    }

    /// <summary>
    /// 采购批次项待出货数量行
    /// </summary>
    private sealed class PendingLeaveStockItemRow
    {
        /// <summary>
        /// 采购批次项Id
        /// </summary>
        public long PurchaseBatchItemId { get; set; }

        /// <summary>
        /// 待出货数量
        /// </summary>
        public double Qty { get; set; }
    }

    /// <summary>
    /// 构造采购批次项连表查询(采购批次项 + 销售产品 + 客人镜种 + 品牌 + 产品 + 供应商 + 仓库 + 单位)
    /// </summary>
    /// <param name="purchaseBatchIds">采购批次Id列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>连表查询</returns>
    private async Task<IQueryable<PurchaseBatchItemJoinShape>> BuildItemQueryableAsync(List<long> purchaseBatchIds, CancellationToken cancellationToken)
    {
        IQueryable<PurchaseBatchItem> itemQueryable = await _purchaseBatchItemRepository.GetQueryableAsync();
        IQueryable<SalesSpu> salesSpuQueryable = await _salesSpuRepository.GetQueryableAsync();
        IQueryable<CustomerSpu> customerSpuQueryable = await _customerSpuRepository.GetQueryableAsync();
        IQueryable<Brand> brandQueryable = await _brandRepository.GetQueryableAsync();
        IQueryable<Spu> spuQueryable = await _spuRepository.GetQueryableAsync();
        IQueryable<Supplier> supplierQueryable = await _supplierRepository.GetQueryableAsync();
        IQueryable<Warehouse> warehouseQueryable = await _warehouseRepository.GetQueryableAsync();
        IQueryable<Unit> unitQueryable = await _unitRepository.GetQueryableAsync();

        _ = cancellationToken;

        return
            from item in itemQueryable
            where item.PurchaseBatchId != null && purchaseBatchIds.Contains(item.PurchaseBatchId.Value)
            join salesSpu in salesSpuQueryable on item.SalesSpuId equals salesSpu.Id into salesSpuGroup
            from salesSpu in salesSpuGroup.DefaultIfEmpty()
            join customerSpu in customerSpuQueryable on item.CustomerSpuId equals customerSpu.Id into customerSpuGroup
            from customerSpu in customerSpuGroup.DefaultIfEmpty()
            join brand in brandQueryable on (customerSpu == null ? (long?)null : customerSpu.BrandId) equals brand.Id into brandGroup
            from brand in brandGroup.DefaultIfEmpty()
            join spu in spuQueryable on item.SpuId equals spu.Id into spuGroup
            from spu in spuGroup.DefaultIfEmpty()
            join supplier in supplierQueryable on (spu == null ? 0L : spu.SupplierId) equals supplier.Id into supplierGroup
            from supplier in supplierGroup.DefaultIfEmpty()
            join warehouse in warehouseQueryable on item.WarehouseId equals warehouse.Id into warehouseGroup
            from warehouse in warehouseGroup.DefaultIfEmpty()
            join unit in unitQueryable on (spu == null ? 0L : spu.UnitId) equals unit.Id into unitGroup
            from unit in unitGroup.DefaultIfEmpty()
            orderby item.Id
            select new PurchaseBatchItemJoinShape
            {
                Item = item,
                SalesSpu = salesSpu,
                CustomerSpu = customerSpu,
                Brand = brand,
                Spu = spu,
                Supplier = supplier,
                Warehouse = warehouse,
                Unit = unit,
            };
    }

    /// <summary>
    /// 出库批次关联行
    /// </summary>
    private sealed class LeaveStockBatchRelationRow
    {
        /// <summary>
        /// 出库批次Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 关联Id
        /// </summary>
        public long RelationId { get; set; }

        /// <summary>
        /// 关联项Id(可空)
        /// </summary>
        public long? RelationItemId { get; set; }
    }

    /// <summary>
    /// 部门行
    /// </summary>
    private sealed class DepartmentRow
    {
        /// <summary>
        /// 部门Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 部门代码
        /// </summary>
        public string? Code { get; set; }

        /// <summary>
        /// 部门名称
        /// </summary>
        public string? Name { get; set; }
    }

    /// <summary>
    /// 门店行
    /// </summary>
    private sealed class StoreRow
    {
        /// <summary>
        /// 门店Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 门店代码
        /// </summary>
        public string? Code { get; set; }

        /// <summary>
        /// 门店名称
        /// </summary>
        public string? Name { get; set; }
    }

    /// <summary>
    /// 采购批次 → 门店Id
    /// </summary>
    private sealed class StoreIdRow
    {
        /// <summary>
        /// 采购批次Id
        /// </summary>
        public long PurchaseBatchId { get; set; }

        /// <summary>
        /// 门店Id
        /// </summary>
        public long StoreId { get; set; }
    }

    /// <summary>
    /// 公司行
    /// </summary>
    private sealed class CompanyRow
    {
        /// <summary>
        /// 公司Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 公司代码
        /// </summary>
        public string? Code { get; set; }

        /// <summary>
        /// 公司名称
        /// </summary>
        public string? Name { get; set; }
    }

    /// <summary>
    /// 采购批次首个销售产品行
    /// </summary>
    private sealed class FirstItemRow
    {
        /// <summary>
        /// 采购批次Id
        /// </summary>
        public long PurchaseBatchId { get; set; }

        /// <summary>
        /// 销售产品Id
        /// </summary>
        public long SalesSpuId { get; set; }

        /// <summary>
        /// 采购批次项Id
        /// </summary>
        public long ItemId { get; set; }
    }

    /// <summary>
    /// 销售产品行
    /// </summary>
    private sealed class SalesSpuRow
    {
        /// <summary>
        /// 销售产品Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 销售产品代码
        /// </summary>
        public string? Code { get; set; }

        /// <summary>
        /// 销售产品名称
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// 销售产品描述
        /// </summary>
        public string? Description { get; set; }
    }

    /// <summary>
    /// 产品行
    /// </summary>
    private sealed class SpuRow
    {
        /// <summary>
        /// 产品Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 产品代码
        /// </summary>
        public string? Code { get; set; }

        /// <summary>
        /// 产品名称
        /// </summary>
        public string? Name { get; set; }
    }

    /// <summary>
    /// 仓库行
    /// </summary>
    private sealed class WarehouseRow
    {
        /// <summary>
        /// 仓库Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 仓库代码
        /// </summary>
        public string? Code { get; set; }
    }

    /// <summary>
    /// 产品+仓库去重行
    /// </summary>
    private sealed class SkuItemRow
    {
        /// <summary>
        /// 采购批次Id
        /// </summary>
        public long PurchaseBatchId { get; set; }

        /// <summary>
        /// 产品Id
        /// </summary>
        public long SpuId { get; set; }

        /// <summary>
        /// 仓库Id
        /// </summary>
        public long WarehouseId { get; set; }
    }

    /// <summary>
    /// 待出货数量行
    /// </summary>
    private sealed class PendingRow
    {
        /// <summary>
        /// 采购批次Id
        /// </summary>
        public long PurchaseBatchId { get; set; }

        /// <summary>
        /// 数量合计
        /// </summary>
        public double Qty { get; set; }
    }
}

