using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.PurchaseBatches.Queries;
using MXERP.Application.Views;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.PurchaseBatches;
using MXERP.Domain.Spus;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.PurchaseBatches;

/// <summary>
/// 采购批次查询服务。
/// </summary>
[ScopedService]
public sealed class PurchaseBatchQueryService : IPurchaseBatchQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    private readonly TypeAdapterConfig _pageMapsterConfig = TypeAdapterConfig.GlobalSettings.Fork(
        fork =>
        {
            fork.ForType<PurchaseBatchSummary, PurchaseBatchDto>()
                .Ignore(dest => dest.SkuInfos)
                .Ignore(dest => dest.AuditLogs);
        }
    );

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public PurchaseBatchQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<PurchaseBatchDto?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .PurchaseBatchSummary.AsSplitQuery()
            .Where(x => x.PurchaseBatch.Id == id)
            .ProjectToType<PurchaseBatchDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<PurchaseBatchDto>> GetListByRelationAsync(
        string relationType,
        long relationId,
        long? relationItemId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .PurchaseBatchSummary.Where(x =>
                x.PurchaseBatch.RelationType == relationType
                && x.PurchaseBatch.RelationId == relationId
            )
            .Where(x =>
                relationItemId == null
                    ? x.PurchaseBatch.RelationItemId == null
                    : x.PurchaseBatch.RelationItemId == relationItemId
            )
            .Where(x => x.PurchaseBatch.Status != nameof(PurchaseBatchStatusEnum.Canceled))
            .OrderByDescending(x => x.PurchaseBatch.CreationTime)
            .ProjectToType<PurchaseBatchDto>(_pageMapsterConfig)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<PurchaseBatchDto>> GetListByIdsAsync(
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
            .PurchaseBatchSummary.AsSplitQuery()
            .Where(x => idList.Contains(x.PurchaseBatch.Id))
            .OrderByDescending(x => x.PurchaseBatch.CreationTime)
            .ProjectToType<PurchaseBatchDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<PurchaseBatchItemDto>> GetItemListAsync(
        long purchaseBatchId,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .PurchaseBatchItemSummary.Where(x =>
                x.PurchaseBatchItem.PurchaseBatchId == purchaseBatchId
            )
            .OrderBy(x => x.PurchaseBatchItem.Id)
            .ProjectToType<PurchaseBatchItemDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<PurchaseBatchDto>> GetPageAsync(
        GetPagePurchaseBatchsQuery query,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<PurchaseBatchSummary> queryable = _context.PurchaseBatchSummary;

        // 关联出库批次时，关联项以出库批次上的关联项为准。
        IQueryable<long> leaveStockBatchIdQueryable = _context
            .LeaveStockBatch.Where(x =>
                query.RelationItemId != null && x.RelationItemId == query.RelationItemId
            )
            .Select(x => x.Id);

        IQueryable<PurchaseBatchItem> itemQueryable = _context.PurchaseBatchItem;

        IQueryable<long> spuMatchedIdQueryable = itemQueryable
            .Where(x => query.SpuId != null && x.SpuId == query.SpuId.Value)
            .Select(x => x.PurchaseBatchId);

        IQueryable<long> warehouseMatchedIdQueryable = itemQueryable
            .Where(x => query.WarehouseId != null && x.WarehouseId == query.WarehouseId.Value)
            .Select(x => x.PurchaseBatchId);

        IQueryable<long> salesSpuCodeMatchedIdQueryable = itemQueryable
            .Where(x => query.SalesSpuCode != null && x.SalesSpuCode == query.SalesSpuCode)
            .Select(x => x.PurchaseBatchId);

        IQueryable<Spu> spuQueryable = _context.Spu;
        IQueryable<long> supplierMatchedIdQueryable =
            from item in itemQueryable
            join spu in spuQueryable on item.SpuId equals spu.Id
            where query.SupplierId != null && spu.SupplierId == query.SupplierId.Value
            select item.PurchaseBatchId;

        queryable = queryable
            .WhereIf(
                !query.ProductType.IsNullOrWhiteSpace(),
                x => x.PurchaseBatch.ProductType == query.ProductType
            )
            .WhereIf(
                !query.Number.IsNullOrWhiteSpace(),
                x => x.PurchaseBatch.Number.Contains(query.Number!)
            )
            .WhereIf(
                !query.PurchaseOrderNumber.IsNullOrWhiteSpace(),
                x =>
                    x.PurchaseBatch.PurchaseOrderNumber != null
                    && x.PurchaseBatch.PurchaseOrderNumber.Contains(query.PurchaseOrderNumber!)
            )
            .WhereIf(
                !query.RelationType.IsNullOrWhiteSpace(),
                x => x.PurchaseBatch.RelationType == query.RelationType
            )
            .WhereIf(
                query.RelationItemId is not null,
                x =>
                    (
                        x.PurchaseBatch.RelationType
                            == nameof(BusinessOrderTypeEnum.LeaveStockBatch)
                        && leaveStockBatchIdQueryable.Contains(x.PurchaseBatch.RelationId!.Value)
                    )
                    || (
                        x.PurchaseBatch.RelationType
                            != nameof(BusinessOrderTypeEnum.LeaveStockBatch)
                        && x.PurchaseBatch.RelationItemId == query.RelationItemId
                    )
            )
            .WhereIf(
                !query.RelationNumber.IsNullOrWhiteSpace(),
                x =>
                    x.PurchaseBatch.RelationNumber != null
                    && x.PurchaseBatch.RelationNumber.Contains(query.RelationNumber!)
            )
            .WhereIf(
                !query.RelationCustomerOrderNumber.IsNullOrWhiteSpace(),
                x =>
                    x.PurchaseBatch.RelationCustomerOrderNumber != null
                    && x.PurchaseBatch.RelationCustomerOrderNumber.Contains(
                        query.RelationCustomerOrderNumber!
                    )
            )
            .WhereIf(
                !query.RelationCustomerPONumber.IsNullOrWhiteSpace(),
                x =>
                    x.PurchaseBatch.RelationCustomerPONumber != null
                    && x.PurchaseBatch.RelationCustomerPONumber.Contains(
                        query.RelationCustomerPONumber!
                    )
            )
            .WhereIf(
                !query.RelationOrderRef.IsNullOrWhiteSpace(),
                x =>
                    x.PurchaseBatch.RelationOrderRef != null
                    && x.PurchaseBatch.RelationOrderRef.Contains(query.RelationOrderRef!)
            )
            .WhereIf(query.StoreId is not null, x => x.PurchaseBatch.StoreId == query.StoreId)
            .WhereIf(query.CompanyId is not null, x => x.PurchaseBatch.CompanyId == query.CompanyId)
            .WhereIf(
                query.SalesSpuCode is not null,
                x => salesSpuCodeMatchedIdQueryable.Contains(x.PurchaseBatch.Id)
            )
            .WhereIf(
                query.SpuId is not null,
                x => spuMatchedIdQueryable.Contains(x.PurchaseBatch.Id)
            )
            .WhereIf(
                query.SupplierId is not null,
                x => supplierMatchedIdQueryable.Contains(x.PurchaseBatch.Id)
            )
            .WhereIf(
                query.WarehouseId is not null,
                x => warehouseMatchedIdQueryable.Contains(x.PurchaseBatch.Id)
            )
            .WhereIf(
                !query.Creator.IsNullOrWhiteSpace(),
                x => x.PurchaseBatch.Creator.Contains(query.Creator!)
            )
            .WhereIf(
                query.CreationTimeStart is not null,
                x => x.PurchaseBatch.CreationTime >= query.CreationTimeStart!.Value
            )
            .WhereIf(
                query.CreationTimeEnd is not null,
                x => x.PurchaseBatch.CreationTime <= query.CreationTimeEnd!.Value
            )
            .WhereIf(
                !query.Status.IsNullOrWhiteSpace(),
                x => x.PurchaseBatch.Status == query.Status
            )
            .WhereIf(
                query.Status.IsNullOrWhiteSpace(),
                x => x.PurchaseBatch.Status != nameof(PurchaseBatchStatusEnum.Canceled)
            );

        int totalCount = await queryable.CountAsync(cancellationToken);

        List<PurchaseBatchDto> list = await queryable
            .OrderByDescending(x => x.PurchaseBatch.CreationTime)
            .PageBy(query)
            .ProjectToType<PurchaseBatchDto>(_pageMapsterConfig)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<PurchaseBatchDto>(totalCount, list);
    }
}
