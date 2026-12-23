using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.EnterStockOrders.Queries;
using MXERP.Application.LeaveStockBatches.Queries;
using MXERP.Application.LeaveStockBatchItems.Queries;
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

namespace MXERP.Infrastructure.LeaveStockBatchItems;

/// <summary>
/// 出库批次项查询服务。
/// </summary>
[ScopedService]
public sealed class LeaveStockBatchItemQueryService(MXERPReadOnlyDbContext context)
    : ILeaveStockBatchItemQueryService
{
    private readonly MXERPReadOnlyDbContext _context = context;

    /// <summary>
    /// 分页和关联列表投影：不加载出库批次明细集合。
    /// </summary>
    private readonly TypeAdapterConfig _pageMapsterConfig = TypeAdapterConfig.GlobalSettings.Fork(
        fork =>
        {
            fork.ForType<LeaveStockBatchItemExpandedSummary, LeaveStockBatchItemExpandedDto>()
                .Ignore(dest => dest.SkuInfos);
        }
    );

    /// <inheritdoc />
    public async Task<PagedResultDto<LeaveStockBatchItemExpandedDto>> GetPageAsync(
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
        if (query.NoInputWorkStepId != null)
        {
            filtered = filtered.Where(x =>
                !x.LeaveStockBatchTrackingSummarys.Any(x =>
                    x.LeaveStockBatchTracking.WorkStepId == query.NoInputWorkStepId
                )
            );
        }
        if (query.InputWorkStepId != null)
        {
            filtered = filtered.Where(x =>
                x.LeaveStockBatchTrackingSummarys.Any(x =>
                    x.LeaveStockBatchTracking.WorkStepId == query.InputWorkStepId
                )
            );
        }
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
            x => x.SalesSpu != null && x.SalesSpu.Code == query.SalesSpuCode
        );
        filtered = filtered.WhereIf(
            !query.CustomerSpuCode.IsNullOrWhiteSpace(),
            x => x.CustomerSpu != null && x.CustomerSpu.Code.Contains(query.CustomerSpuCode!)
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
            !query.Status.IsNullOrWhiteSpace(),
            x => x.LeaveStockBatch.Status == query.Status
        );
        filtered = filtered.WhereIf(
            query.Status.IsNullOrWhiteSpace(),
            x => x.LeaveStockBatch.Status != nameof(LeaveStockBatchStatusEnum.Canceled)
        );
        filtered = filtered.WhereIf(
            query.OnlyBillable == true,
            x => x.LeaveStockQty - x.BillingQty > 0
        );
        if (query.NotInKeys is { Count: > 0 })
        {
            List<string> notInKeys = query.NotInKeys;
            filtered = filtered.Where(x =>
                !notInKeys.Contains(
                    x.LeaveStockBatchId.ToString()
                        + "|"
                        + (x.SalesSpuId ?? 0).ToString()
                        + "|"
                        + x.SpuId.ToString()
                        + "|"
                        + x.WarehouseId.ToString()
                )
            );
        }

        int totalCount = await filtered.CountAsync(cancellationToken);
        List<LeaveStockBatchItemExpandedDto> list = await filtered
            .OrderByDescending(x => x.LeaveStockBatch.CreationTime)
            .ThenBy(x => x.LeaveStockBatchId)
            .ThenBy(x => x.SalesSpuId)
            .ThenBy(x => x.CustomerSpuId)
            .ThenBy(x => x.SpuId)
            .ThenBy(x => x.WarehouseId)
            .PageBy(query)
            .ProjectToType<LeaveStockBatchItemExpandedDto>(_pageMapsterConfig)
            .ToListAsync(cancellationToken);
        return new PagedResultDto<LeaveStockBatchItemExpandedDto>(totalCount, list);
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockBatchItemExpandedDto>> GetListByUniqueKeysAsync(
        IReadOnlyCollection<string> uniqueKeys,
        CancellationToken cancellationToken = default
    )
    {
        List<string> keyList = uniqueKeys.Where(x => !x.IsNullOrWhiteSpace()).Distinct().ToList();
        if (keyList.Count == 0)
        {
            return [];
        }

        return await _context
            .LeaveStockBatchItemExpandedSummary.Where(x => keyList.Contains(x.UniqueKey))
            .OrderBy(x => x.LeaveStockBatch.RelationItemId)
            .ThenByDescending(x => x.LeaveStockBatch.CreationTime)
            .ThenBy(x => x.LeaveStockBatchId)
            .ThenBy(x => x.SalesSpuId)
            .ThenBy(x => x.CustomerSpuId)
            .ThenBy(x => x.SpuId)
            .ThenBy(x => x.WarehouseId)
            .ProjectToType<LeaveStockBatchItemExpandedDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockBatchItemExpandedDto>> GetByNumberAsync(
        string number,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<LeaveStockBatchItemExpandedSummary> billableQueryable =
            _context.LeaveStockBatchItemExpandedSummary.Where(x =>
                x.LeaveStockQty - x.BillingQty > 0
            );
        List<LeaveStockBatchItemExpandedDto> list = await billableQueryable
            .Where(x => x.LeaveStockBatch.Number == number)
            .OrderBy(x => x.LeaveStockBatch.RelationItemId)
            .ThenByDescending(x => x.LeaveStockBatch.CreationTime)
            .ThenBy(x => x.LeaveStockBatchId)
            .ThenBy(x => x.SalesSpuId)
            .ThenBy(x => x.CustomerSpuId)
            .ThenBy(x => x.SpuId)
            .ThenBy(x => x.WarehouseId)
            .ProjectToType<LeaveStockBatchItemExpandedDto>(_pageMapsterConfig)
            .ToListAsync(cancellationToken);
        if (list.Count == 0)
        {
            list = await billableQueryable
                .Where(x =>
                    x.LeaveStockBatch.RelationNumber == number
                    && x.LeaveStockBatch.RelationType == nameof(BusinessOrderTypeEnum.RetailOrder)
                )
                .OrderByDescending(x => x.LeaveStockBatch.CreationTime)
                .ThenBy(x => x.LeaveStockBatchId)
                .ThenBy(x => x.SalesSpuId)
                .ThenBy(x => x.CustomerSpuId)
                .ThenBy(x => x.SpuId)
                .ThenBy(x => x.WarehouseId)
                .ProjectToType<LeaveStockBatchItemExpandedDto>(_pageMapsterConfig)
                .ToListAsync(cancellationToken);
        }

        if (list.Count == 0)
        {
            throw new UserFriendlyException("出库批次不存在!");
        }

        return list;
    }
}
