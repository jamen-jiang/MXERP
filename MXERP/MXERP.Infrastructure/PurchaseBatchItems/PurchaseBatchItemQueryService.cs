using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.PurchaseBatchItems.Queries;
using MXERP.Application.PurchaseBatches.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.PurchaseBatches;
using MXERP.Domain.Spus;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.PurchaseBatchItems;

/// <summary>
/// 采购批次项查询服务。
/// </summary>
[ScopedService]
public sealed class PurchaseBatchItemQueryService(MXERPReadOnlyDbContext context)
    : IPurchaseBatchItemQueryService
{
    private readonly MXERPReadOnlyDbContext _context = context;

    /// <summary>
    /// 分页和关联列表投影：不加载采购批次项明细集合。
    /// </summary>
    private readonly TypeAdapterConfig _pageMapsterConfig = TypeAdapterConfig.GlobalSettings.Fork(
        fork =>
        {
            fork.ForType<PurchaseBatchItemExpandedSummary, PurchaseBatchItemExpandedDto>()
                .Ignore(dest => dest.SkuInfos);
        }
    );

    /// <inheritdoc />
    public async Task<PagedResultDto<PurchaseBatchItemExpandedDto>> GetPageAsync(
        GetPagePurchaseBatchItemsQuery query,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<PurchaseBatchItemExpandedSummary> filtered =
            _context.PurchaseBatchItemExpandedSummary;
        filtered = filtered.WhereIf(
            !query.ProductType.IsNullOrWhiteSpace(),
            x => x.PurchaseBatch.ProductType == query.ProductType
        );
        filtered = filtered.WhereIf(
            !query.Number.IsNullOrWhiteSpace(),
            x => x.PurchaseBatch.Number.Contains(query.Number!)
        );
        filtered = filtered.WhereIf(
            !query.PurchaseOrderNumber.IsNullOrWhiteSpace(),
            x =>
                x.PurchaseBatch.PurchaseOrderNumber != null
                && x.PurchaseBatch.PurchaseOrderNumber.Contains(query.PurchaseOrderNumber!)
        );
        filtered = filtered.WhereIf(
            !query.RelationType.IsNullOrWhiteSpace(),
            x => x.PurchaseBatch.RelationType == query.RelationType
        );
        filtered = filtered.WhereIf(
            query.RelationId is not null,
            x => x.RelationId == query.RelationId
        );
        filtered = filtered.WhereIf(
            query.RelationItemId is not null,
            x => x.RelationItemId == query.RelationItemId
        );
        filtered = filtered.WhereIf(
            !query.RelationNumber.IsNullOrWhiteSpace(),
            x => x.PurchaseBatch.RelationNumber != null
                && x.PurchaseBatch.RelationNumber.Contains(query.RelationNumber!)
        );
        filtered = filtered.WhereIf(
            !query.RelationCustomerOrderNumber.IsNullOrWhiteSpace(),
            x =>
                x.PurchaseBatch.RelationCustomerOrderNumber != null
                && x.PurchaseBatch.RelationCustomerOrderNumber.Contains(
                    query.RelationCustomerOrderNumber!
                )
        );
        filtered = filtered.WhereIf(
            !query.RelationCustomerPONumber.IsNullOrWhiteSpace(),
            x =>
                x.PurchaseBatch.RelationCustomerPONumber != null
                && x.PurchaseBatch.RelationCustomerPONumber.Contains(
                    query.RelationCustomerPONumber!
                )
        );
        filtered = filtered.WhereIf(
            !query.RelationOrderRef.IsNullOrWhiteSpace(),
            x =>
                x.PurchaseBatch.RelationOrderRef != null
                && x.PurchaseBatch.RelationOrderRef.Contains(query.RelationOrderRef!)
        );
        filtered = filtered.WhereIf(
            query.DepartmentId is not null,
            x => x.PurchaseBatch.DepartmentId == query.DepartmentId
        );
        filtered = filtered.WhereIf(
            query.CompanyId is not null,
            x => x.PurchaseBatch.CompanyId == query.CompanyId
        );
        filtered = filtered.WhereIf(
            query.StoreId is not null,
            x => x.PurchaseBatch.StoreId == query.StoreId
        );
        filtered = filtered.WhereIf(
            query.CustomerGroupId is not null,
            x => x.PurchaseBatch.CustomerGroupId == query.CustomerGroupId
        );
        filtered = filtered.WhereIf(
            !query.SalesSpuCode.IsNullOrWhiteSpace(),
            x => x.SalesSpu != null && x.SalesSpu.Code == query.SalesSpuCode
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
            x => x.PurchaseBatch.Creator.Contains(query.Creator!)
        );
        filtered = filtered.WhereIf(
            query.CreationTimeStart is not null,
            x => x.PurchaseBatch.CreationTime >= query.CreationTimeStart
        );
        filtered = filtered.WhereIf(
            query.CreationTimeEnd is not null,
            x => x.PurchaseBatch.CreationTime <= query.CreationTimeEnd
        );
        filtered = filtered.WhereIf(
            !query.Status.IsNullOrWhiteSpace(),
            x => x.PurchaseBatch.Status == query.Status
        );
        filtered = filtered.WhereIf(
            query.Status.IsNullOrWhiteSpace(),
            x => x.PurchaseBatch.Status != nameof(PurchaseBatchStatusEnum.Canceled)
        );

        int totalCount = await filtered.CountAsync(cancellationToken);
        List<PurchaseBatchItemExpandedDto> list = await filtered
            .OrderByDescending(x => x.PurchaseBatch.CreationTime)
            .ThenBy(x => x.PurchaseBatchId)
            .ThenBy(x => x.SalesSpuId)
            .ThenBy(x => x.CustomerSpuId)
            .ThenBy(x => x.SpuId)
            .ThenBy(x => x.WarehouseId)
            .PageBy(query)
            .ProjectToType<PurchaseBatchItemExpandedDto>(_pageMapsterConfig)
            .ToListAsync(cancellationToken);
        return new PagedResultDto<PurchaseBatchItemExpandedDto>(totalCount, list);
    }

    /// <inheritdoc />
    public async Task<List<PurchaseBatchItemExpandedDto>> GetListByUniqueKeysAsync(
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
            .PurchaseBatchItemExpandedSummary.Where(x => keyList.Contains(x.UniqueKey))
            .OrderBy(x => x.PurchaseBatch.RelationItemId)
            .ThenByDescending(x => x.PurchaseBatch.CreationTime)
            .ThenBy(x => x.PurchaseBatchId)
            .ThenBy(x => x.SalesSpuId)
            .ThenBy(x => x.CustomerSpuId)
            .ThenBy(x => x.SpuId)
            .ThenBy(x => x.WarehouseId)
            .ProjectToType<PurchaseBatchItemExpandedDto>()
            .ToListAsync(cancellationToken);
    }
}
