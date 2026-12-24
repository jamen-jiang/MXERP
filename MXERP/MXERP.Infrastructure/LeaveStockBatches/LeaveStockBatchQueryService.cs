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
using MXERP.Domain.Warehouses;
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
            !query.SalesSpuCode.IsNullOrWhiteSpace(),
            x =>
                x.LeaveStockBatchItemSummarys.Any(x1 =>
                    x1.LeaveStockBatchItem.SalesSpuCode!.Contains(query.SalesSpuCode!)
                )
        );
        filtered = filtered.WhereIf(
            !query.CustomerSpuCode.IsNullOrWhiteSpace(),
            x =>
                x.LeaveStockBatchItemSummarys.Any(x1 =>
                    x1.LeaveStockBatchItem.CustomerSpuCode!.Contains(query.CustomerSpuCode!)
                )
        );
        filtered = filtered.WhereIf(
            !query.CustomerSpuBagNumber.IsNullOrWhiteSpace(),
            x =>
                x.LeaveStockBatchItemSummarys.Any(x1 =>
                    x1.CustomerSpu.BagNumber!.Contains(query.CustomerSpuBagNumber!)
                )
        );
        filtered = filtered.WhereIf(
            query.SpuId.HasValue,
            x =>
                x.LeaveStockBatchItemSummarys.Any(x1 => x1.LeaveStockBatchItem.SpuId == query.SpuId)
        );
        filtered = filtered.WhereIf(
            query.SupplierId.HasValue,
            x =>
                x.LeaveStockBatchItemSummarys.Any(x1 =>
                    x1.SkuSummary.Spu.SupplierId == query.SupplierId
                )
        );
        filtered = filtered.WhereIf(
            query.WarehouseId.HasValue,
            x =>
                x.LeaveStockBatchItemSummarys.Any(x1 =>
                    x1.LeaveStockBatchItem.WarehouseId == query.WarehouseId
                )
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
}
