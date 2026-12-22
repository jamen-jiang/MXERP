using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.EnterStockOrders.Queries;
using MXERP.Application.LeaveStockBatches.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Companies;
using MXERP.Domain.CustomerGroups;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.Departments;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Spus;
using MXERP.Domain.Stores;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using Snow.Exceptions;

namespace MXERP.Infrastructure.LeaveStockBatches;

/// <summary>
/// 出库批次查询服务。
/// </summary>
[ScopedService]
public sealed class LeaveStockBatchQueryService(MXERPReadOnlyDbContext context)
    : ILeaveStockBatchQueryService
{
    private readonly MXERPReadOnlyDbContext _context = context;

    /// <summary>
    /// 分页和关联列表投影：保留工序与跟踪，不加载明细集合和审计日志。
    /// </summary>
    private readonly TypeAdapterConfig _pageMapsterConfig = TypeAdapterConfig.GlobalSettings.Fork(
        fork =>
        {
            fork.ForType<LeaveStockBatchSummary, LeaveStockBatchDto>()
                .Ignore(dest => dest.SkuInfos)
                .Ignore(dest => dest.AuditLogs);
        }
    );

    /// <inheritdoc />
    public async Task<LeaveStockBatchDto?> GetByIdOrNumberAsync(
        long? id,
        string? number,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<LeaveStockBatchSummary> queryable = _context.LeaveStockBatchSummary;

        // 与 Java 的 choose 一致: 两个都传时命中任一即可, 都没传时返回空
        if (id is > 0 && !number.IsNullOrWhiteSpace())
        {
            queryable = queryable.Where(x =>
                x.LeaveStockBatch.Id == id!.Value || x.LeaveStockBatch.Number == number
            );
        }
        else if (id is > 0)
        {
            queryable = queryable.Where(x => x.LeaveStockBatch.Id == id!.Value);
        }
        else if (!number.IsNullOrWhiteSpace())
        {
            queryable = queryable.Where(x => x.LeaveStockBatch.Number == number);
        }
        else
        {
            return null;
        }

        LeaveStockBatchDto? dto = await _context
            .LeaveStockBatchSummary.Where(x => x.LeaveStockBatch.Id == id)
            .ProjectToType<LeaveStockBatchDto>()
            .FirstOrDefaultAsync(cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockBatchDto>> GetListByIdsAsync(
        IEnumerable<long> ids,
        CancellationToken cancellationToken = default
    )
    {
        List<long> idList = ids.Distinct().ToList();
        if (idList.Count == 0)
        {
            return [];
        }

        return await _context
            .LeaveStockBatchSummary.Where(x => idList.Contains(x.LeaveStockBatch.Id))
            .OrderBy(x => x.LeaveStockBatch.RelationItemId)
            .ThenByDescending(x => x.LeaveStockBatch.CreationTime)
            .ProjectToType<LeaveStockBatchDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockBatchDto>> GetByNumberOrCustomerPONumberAsync(
        string number,
        CancellationToken cancellationToken = default
    )
    {
        LeaveStockBatchDto? dto = await _context
            .LeaveStockBatchSummary.ProjectToType<LeaveStockBatchDto>()
            .FirstOrDefaultAsync(x => x.Number == number, cancellationToken);
        if (dto is not null)
        {
            return [dto];
        }

        return await _context
            .LeaveStockBatchSummary.Where(x => x.LeaveStockBatch.RelationCustomerPONumber == number)
            .Where(x => x.LeaveStockBatch.Status != nameof(LeaveStockBatchStatusEnum.Canceled))
            .OrderByDescending(x => x.LeaveStockBatch.CreationTime)
            .ProjectToType<LeaveStockBatchDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockBatchItemDto>> GetItemListAsync(
        long leaveStockBatchId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .LeaveStockBatchItemSummary.Where(x =>
                x.LeaveStockBatchItem.LeaveStockBatchId == leaveStockBatchId
            )
            .OrderBy(x => x.LeaveStockBatchItem.Id)
            .ProjectToType<LeaveStockBatchItemDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockBatchDto>> GetListByRelationAsync(
        string relationType,
        long relationId,
        long? relationItemId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .LeaveStockBatchSummary.Where(x => x.LeaveStockBatch.RelationType == relationType)
            .Where(x => x.LeaveStockBatch.RelationId == relationId)
            .Where(x => x.LeaveStockBatch.RelationItemId == relationItemId)
            .Where(x => x.LeaveStockBatch.Status != nameof(LeaveStockBatchStatusEnum.Canceled))
            .OrderByDescending(x => x.LeaveStockBatch.CreationTime)
            .ProjectToType<LeaveStockBatchDto>(_pageMapsterConfig)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockBatchDto>> GetListByNumberAsync(
        string number,
        CancellationToken cancellationToken = default
    )
    {
        LeaveStockBatchDto? dto = await _context
            .LeaveStockBatchSummary.ProjectToType<LeaveStockBatchDto>()
            .FirstOrDefaultAsync(
                x => x.Number == number && x.Status != nameof(LeaveStockBatchStatusEnum.Canceled),
                cancellationToken
            );
        if (dto is not null)
        {
            return [dto];
        }

        List<LeaveStockBatchDto> list = await _context
            .LeaveStockBatchSummary.Where(x => x.LeaveStockBatch.RelationNumber == number)
            .Where(x => x.LeaveStockBatch.RelationType == nameof(BusinessOrderTypeEnum.RetailOrder))
            .Where(x => x.LeaveStockBatch.Status != nameof(LeaveStockBatchStatusEnum.Canceled))
            .OrderByDescending(x => x.LeaveStockBatch.CreationTime)
            .ProjectToType<LeaveStockBatchDto>()
            .ToListAsync(cancellationToken);
        return list.Count > 0 ? list : throw new UserFriendlyException("出库批次不存在!");
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<LeaveStockBatchDto>> GetPageAsync(
        GetPageLeaveStockBatchsQuery query,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<LeaveStockBatchSummary> filtered = _context.LeaveStockBatchSummary;
        filtered = filtered.WhereIf(
            !query.ProductType.IsNullOrWhiteSpace(),
            x => x.LeaveStockBatch.ProductType == query.ProductType
        );
        filtered = filtered.WhereIf(
            !query.Number.IsNullOrWhiteSpace(),
            x => x.LeaveStockBatch.Number.Contains(query.Number!)
        );
        filtered = filtered.WhereIf(
            !query.PurchaseBatchNumber.IsNullOrWhiteSpace(),
            x => x.LeaveStockBatch.PurchaseBatchNumber!.Contains(query.PurchaseBatchNumber!)
        );
        filtered = filtered.WhereIf(
            !query.RelationType.IsNullOrWhiteSpace(),
            x => x.LeaveStockBatch.RelationType == query.RelationType
        );
        filtered = filtered.WhereIf(
            query.RelationItemId is not null,
            x => x.LeaveStockBatch.RelationItemId == query.RelationItemId
        );
        filtered = filtered.WhereIf(
            !query.RelationNumber.IsNullOrWhiteSpace(),
            x => x.LeaveStockBatch.RelationNumber.Contains(query.RelationNumber!)
        );
        filtered = filtered.WhereIf(
            !query.RelationCustomerOrderNumber.IsNullOrWhiteSpace(),
            x =>
                x.LeaveStockBatch.RelationCustomerOrderNumber!.Contains(
                    query.RelationCustomerOrderNumber!
                )
        );
        filtered = filtered.WhereIf(
            !query.RelationCustomerPONumber.IsNullOrWhiteSpace(),
            x =>
                x.LeaveStockBatch.RelationCustomerPONumber!.Contains(
                    query.RelationCustomerPONumber!
                )
        );
        filtered = filtered.WhereIf(
            !query.RelationOrderRef.IsNullOrWhiteSpace(),
            x => x.LeaveStockBatch.RelationOrderRef!.Contains(query.RelationOrderRef!)
        );
        filtered = filtered.WhereIf(
            !query.Creator.IsNullOrWhiteSpace(),
            x => x.LeaveStockBatch.Creator.Contains(query.Creator!)
        );
        filtered = filtered.WhereIf(
            query.CreationTimeStart is not null,
            x => x.LeaveStockBatch.CreationTime >= query.CreationTimeStart
        );
        filtered = filtered.WhereIf(
            query.CreationTimeEnd is not null,
            x => x.LeaveStockBatch.CreationTime <= query.CreationTimeEnd
        );
        filtered = filtered.WhereIf(
            query.FinishedTimeStart is not null,
            x => x.LeaveStockBatch.FinishedTime >= query.FinishedTimeStart
        );
        filtered = filtered.WhereIf(
            query.FinishedTimeEnd is not null,
            x => x.LeaveStockBatch.FinishedTime <= query.FinishedTimeEnd
        );
        filtered = filtered.WhereIf(
            query.IsPrinted is not null,
            x => x.LeaveStockBatch.IsPrinted == query.IsPrinted
        );
        filtered = filtered.WhereIf(
            query.StoreId is not null,
            x => x.LeaveStockBatch.StoreId == query.StoreId
        );
        filtered = filtered.WhereIf(
            query.CompanyId is not null,
            x => x.LeaveStockBatch.CompanyId == query.CompanyId
        );
        filtered = filtered.WhereIf(
            query.CustomerGroupId is not null,
            x => x.LeaveStockBatch.CustomerGroupId == query.CustomerGroupId
        );
        filtered = filtered.WhereIf(
            !query.Status.IsNullOrWhiteSpace(),
            x => x.LeaveStockBatch.Status == query.Status
        );
        filtered = filtered.WhereIf(
            query.Status.IsNullOrWhiteSpace(),
            x => x.LeaveStockBatch.Status != nameof(LeaveStockBatchStatusEnum.Canceled)
        );

        int totalCount = await filtered.CountAsync(cancellationToken);

        List<LeaveStockBatchDto> list = await filtered
            .OrderByDescending(x => x.LeaveStockBatch.CreationTime)
            .ThenByDescending(x => x.LeaveStockBatch.Number)
            .PageBy(query)
            .ProjectToType<LeaveStockBatchDto>(_pageMapsterConfig)
            .ToListAsync(cancellationToken);
        return new PagedResultDto<LeaveStockBatchDto>(totalCount, list);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<LeaveStockBatchItemExpandedDto>> GetPageItemsAsync(
        GetPageLeaveStockBatchItemsQuery query,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<LeaveStockBatchItemExpandedSummary> filtered =
            _context.LeaveStockBatchItemExpandedSummary;
        filtered = filtered.WhereIf(
            !query.ProductType.IsNullOrWhiteSpace(),
            x => x.LeaveStockBatch.ProductType == query.ProductType
        );
        filtered = filtered.WhereIf(
            !query.Number.IsNullOrWhiteSpace(),
            x => x.LeaveStockBatch.Number.Contains(query.Number!)
        );
        filtered = filtered.WhereIf(
            !query.PurchaseBatchNumber.IsNullOrWhiteSpace(),
            x =>
                x.LeaveStockBatch.PurchaseBatchNumber != null
                && x.LeaveStockBatch.PurchaseBatchNumber.Contains(query.PurchaseBatchNumber!)
        );
        filtered = filtered.WhereIf(
            !query.RelationType.IsNullOrWhiteSpace(),
            x => x.LeaveStockBatch.RelationType == query.RelationType
        );
        filtered = filtered.WhereIf(
            query.RelationId is not null,
            x => x.LeaveStockBatch.RelationId == query.RelationId
        );
        filtered = filtered.WhereIf(
            query.RelationItemId is not null,
            x => x.LeaveStockBatch.RelationItemId == query.RelationItemId
        );
        filtered = filtered.WhereIf(
            !query.RelationNumber.IsNullOrWhiteSpace(),
            x => x.LeaveStockBatch.RelationNumber.Contains(query.RelationNumber!)
        );
        filtered = filtered.WhereIf(
            !query.RelationCustomerOrderNumber.IsNullOrWhiteSpace(),
            x =>
                x.LeaveStockBatch.RelationCustomerOrderNumber != null
                && x.LeaveStockBatch.RelationCustomerOrderNumber.Contains(
                    query.RelationCustomerOrderNumber!
                )
        );
        filtered = filtered.WhereIf(
            !query.RelationCustomerPONumber.IsNullOrWhiteSpace(),
            x =>
                x.LeaveStockBatch.RelationCustomerPONumber != null
                && x.LeaveStockBatch.RelationCustomerPONumber.Contains(
                    query.RelationCustomerPONumber!
                )
        );
        filtered = filtered.WhereIf(
            !query.RelationOrderRef.IsNullOrWhiteSpace(),
            x =>
                x.LeaveStockBatch.RelationOrderRef != null
                && x.LeaveStockBatch.RelationOrderRef.Contains(query.RelationOrderRef!)
        );
        filtered = filtered.WhereIf(
            query.DepartmentId is not null,
            x => x.LeaveStockBatch.DepartmentId == query.DepartmentId
        );
        filtered = filtered.WhereIf(
            query.CompanyId is not null,
            x => x.LeaveStockBatch.CompanyId == query.CompanyId
        );
        filtered = filtered.WhereIf(
            query.StoreId is not null,
            x => x.LeaveStockBatch.StoreId == query.StoreId
        );
        filtered = filtered.WhereIf(
            query.CustomerGroupId is not null,
            x => x.LeaveStockBatch.CustomerGroupId == query.CustomerGroupId
        );
        filtered = filtered.WhereIf(
            !query.SalesSpuCode.IsNullOrWhiteSpace(),
            x =>
                x.SalesSpu != null
                && x.SalesSpu.Code == query.SalesSpuCode
        );
        filtered = filtered.WhereIf(
            !query.CustomerSpuCode.IsNullOrWhiteSpace(),
            x =>
                x.CustomerSpu != null
                && x.CustomerSpu.Code.Contains(query.CustomerSpuCode!)
        );
        filtered = filtered.WhereIf(
            !query.CustomerSpuBagNumber.IsNullOrWhiteSpace(),
            x =>
                x.CustomerSpu != null
                && x.CustomerSpu.BagNumber != null
                && x.CustomerSpu.BagNumber.Contains(query.CustomerSpuBagNumber!)
        );
        filtered = filtered.WhereIf(query.SpuId is not null, x => x.SpuId == query.SpuId);
        filtered = filtered.WhereIf(
            query.SupplierId is not null,
            x => x.Supplier != null && x.Supplier.Id == query.SupplierId
        );
        filtered = filtered.WhereIf(
            query.WarehouseId is not null,
            x => x.WarehouseId == query.WarehouseId
        );
        filtered = filtered.WhereIf(
            !query.Creator.IsNullOrWhiteSpace(),
            x => x.LeaveStockBatch.Creator.Contains(query.Creator!)
        );
        filtered = filtered.WhereIf(
            query.CreationTimeStart is not null,
            x => x.LeaveStockBatch.CreationTime >= query.CreationTimeStart
        );
        filtered = filtered.WhereIf(
            query.CreationTimeEnd is not null,
            x => x.LeaveStockBatch.CreationTime <= query.CreationTimeEnd
        );
        filtered = filtered.WhereIf(
            query.IsPrinted is not null,
            x => x.LeaveStockBatch.IsPrinted == query.IsPrinted
        );
        filtered = filtered.WhereIf(
            !query.Status.IsNullOrWhiteSpace(),
            x => x.LeaveStockBatch.Status == query.Status
        );
        filtered = filtered.WhereIf(
            query.Status.IsNullOrWhiteSpace(),
            x => x.LeaveStockBatch.Status != nameof(LeaveStockBatchStatusEnum.Canceled)
        );

        int totalCount = await filtered.CountAsync(cancellationToken);
        List<LeaveStockBatchItemExpandedDto> list = await filtered
            .OrderByDescending(x => x.LeaveStockBatch.CreationTime)
            .ThenBy(x => x.LeaveStockBatchId)
            .ThenBy(x => x.SalesSpuId)
            .ThenBy(x => x.CustomerSpuId)
            .ThenBy(x => x.SpuId)
            .ThenBy(x => x.WarehouseId)
            .PageBy(query)
            .ProjectToType<LeaveStockBatchItemExpandedDto>()
            .ToListAsync(cancellationToken);
        return new PagedResultDto<LeaveStockBatchItemExpandedDto>(totalCount, list);
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockBatchBillDto>> GetBillsByNumberAsync(
        string number,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<LeaveStockBatchBillRow> billQueryable = await BuildBillRowQueryableAsync(
            cancellationToken
        );
        List<LeaveStockBatchBillRow> rows = await billQueryable
            .Where(x => x.Batch.Number == number)
            .ToListAsync(cancellationToken);
        if (rows.Count == 0)
        {
            rows = await billQueryable
                .Where(x =>
                    x.Batch.RelationNumber == number
                    && x.Batch.RelationType == nameof(BusinessOrderTypeEnum.RetailOrder)
                )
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
    public async Task<PagedResultDto<LeaveStockBatchBillDto>> GetPageBillsAsync(
        GetPageLeaveStockBatchBillsQuery query,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<LeaveStockBatchBillRow> billQueryable = await BuildBillRowQueryableAsync(
            cancellationToken
        );
        IQueryable<LeaveStockBatchBillRow> filtered = billQueryable.Where(x =>
            x.Batch.Status == nameof(LeaveStockBatchStatusEnum.Finished)
        );
        filtered = filtered.WhereIf(
            !query.ProductType.IsNullOrWhiteSpace(),
            x => x.Batch.ProductType == query.ProductType
        );
        filtered = filtered.WhereIf(
            !query.Number.IsNullOrWhiteSpace(),
            x => x.Batch.Number.Contains(query.Number!)
        );
        filtered = filtered.WhereIf(
            !query.RelationType.IsNullOrWhiteSpace(),
            x => x.Batch.RelationType == query.RelationType
        );
        filtered = filtered.WhereIf(
            !query.RelationNumber.IsNullOrWhiteSpace(),
            x => x.Batch.RelationNumber.Contains(query.RelationNumber!)
        );
        filtered = filtered.WhereIf(
            !query.RelationCustomerOrderNumber.IsNullOrWhiteSpace(),
            x => x.Batch.RelationCustomerOrderNumber!.Contains(query.RelationCustomerOrderNumber!)
        );
        filtered = filtered.WhereIf(
            !query.RelationCustomerPONumber.IsNullOrWhiteSpace(),
            x => x.Batch.RelationCustomerPONumber!.Contains(query.RelationCustomerPONumber!)
        );
        filtered = filtered.WhereIf(
            !query.RelationOrderRef.IsNullOrWhiteSpace(),
            x => x.Batch.RelationOrderRef!.Contains(query.RelationOrderRef!)
        );
        filtered = filtered.WhereIf(
            query.StoreId is not null,
            x => x.Batch.StoreId == query.StoreId
        );
        filtered = filtered.WhereIf(
            query.CompanyId is not null,
            x => x.Batch.CompanyId == query.CompanyId
        );
        filtered = filtered.WhereIf(
            query.CustomerGroupId is not null,
            x => x.Batch.CustomerGroupId == query.CustomerGroupId
        );
        filtered = filtered.WhereIf(
            !query.SalesSpuCode.IsNullOrWhiteSpace(),
            x => x.SalesSpu != null && x.SalesSpu.Code == query.SalesSpuCode
        );
        filtered = filtered.WhereIf(
            !query.CustomerSpuCode.IsNullOrWhiteSpace(),
            x => x.CustomerSpu != null && x.CustomerSpu.Code.Contains(query.CustomerSpuCode!)
        );
        filtered = filtered.WhereIf(query.SpuId is not null, x => x.Group.SpuId == query.SpuId);
        filtered = filtered.WhereIf(
            query.NotInKeys.Count > 0,
            x =>
                !query.NotInKeys.Contains(
                    x.Batch.Id + "|" + (x.Group.SalesSpuId ?? 0) + "|" + x.Group.SpuId
                )
        );
        filtered = filtered.WhereIf(
            !query.Creator.IsNullOrWhiteSpace(),
            x => x.Batch.Creator.Contains(query.Creator!)
        );
        filtered = filtered.WhereIf(
            query.CreationTimeStart is not null,
            x => x.Batch.CreationTime >= query.CreationTimeStart
        );
        filtered = filtered.WhereIf(
            query.CreationTimeEnd is not null,
            x => x.Batch.CreationTime <= query.CreationTimeEnd
        );
        filtered = filtered.WhereIf(
            query.FinishedTimeStart is not null,
            x => x.Batch.FinishedTime >= query.FinishedTimeStart
        );
        filtered = filtered.WhereIf(
            query.FinishedTimeEnd is not null,
            x => x.Batch.FinishedTime <= query.FinishedTimeEnd
        );

        int totalCount = await filtered.CountAsync(cancellationToken);
        List<LeaveStockBatchBillRow> rows = await filtered
            .OrderByDescending(x => x.Batch.RelationItemId)
            .ThenByDescending(x => x.Batch.CreationTime)
            .PageBy(query)
            .ToListAsync(cancellationToken);
        return new PagedResultDto<LeaveStockBatchBillDto>(
            totalCount,
            rows.Select(ToBillDto).ToList()
        );
    }

    /// <summary>
    /// 可开单查询(明细按 出库批次/销售产品/客人产品/产品 分组求和 未开单数量)
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>查询</returns>
    private async Task<IQueryable<LeaveStockBatchBillRow>> BuildBillRowQueryableAsync(
        CancellationToken cancellationToken
    )
    {
        IQueryable<LeaveStockBatchItem> itemQueryable = _context.LeaveStockBatchItem;
        IQueryable<LeaveStockBatch> batchQueryable = _context.LeaveStockBatch;
        IQueryable<Department> departmentQueryable = _context.Department;
        IQueryable<Store> storeQueryable = _context.Store;
        IQueryable<Company> companyQueryable = _context.Company;
        IQueryable<CustomerGroup> customerGroupQueryable = _context.CustomerGroup;
        IQueryable<SalesSpu> salesSpuQueryable = _context.SalesSpu;
        IQueryable<CustomerSpu> customerSpuQueryable = _context.CustomerSpu;
        IQueryable<Spu> spuQueryable = _context.Spu;

        IQueryable<BillGroup> groupQueryable = itemQueryable
            .GroupBy(x => new
            {
                x.LeaveStockBatchId,
                x.SalesSpuId,
                x.CustomerSpuId,
                x.SpuId,
            })
            .Select(g => new BillGroup
            {
                LeaveStockBatchId = g.Key.LeaveStockBatchId,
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
            join customerGroup in customerGroupQueryable
                on batch.CustomerGroupId equals customerGroup.Id
                into customerGroupGroup
            from customerGroup in customerGroupGroup.DefaultIfEmpty()
            join department in departmentQueryable
                on batch.DepartmentId equals department.Id
                into departmentGroup
            from department in departmentGroup.DefaultIfEmpty()
            join salesSpu in salesSpuQueryable
                on (groupRow.SalesSpuId ?? 0) equals salesSpu.Id
                into salesSpuGroup
            from salesSpu in salesSpuGroup.DefaultIfEmpty()
            join customerSpu in customerSpuQueryable
                on (groupRow.CustomerSpuId ?? 0) equals customerSpu.Id
                into customerSpuGroup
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
                CustomerGroup = customerGroup,
                SalesSpu = salesSpu,
                CustomerSpu = customerSpu,
                Spu = spu,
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
            CustomerGroupId = batch.CustomerGroupId,
            CustomerGroupCode = row.CustomerGroup?.Code,
            CustomerGroupName = row.CustomerGroup?.Name,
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
        /// 客户组
        /// </summary>
        public CustomerGroup? CustomerGroup { get; set; }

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
}
