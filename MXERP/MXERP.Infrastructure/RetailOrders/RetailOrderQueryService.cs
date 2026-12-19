using System.Linq.Dynamic.Core;
using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.RetailOrders.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.RetailOrders;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Infrastructure.RetailOrders;

/// <summary>
/// 散镜订单查询服务实现: 对齐 Java 侧 RetailOrderQueryServiceImpl + RetailOrderQueryMapper.xml 的语义
/// </summary>
[ScopedService]
public sealed class RetailOrderQueryService : IRetailOrderQueryService
{
    /// <summary>
    /// 右眼标识
    /// </summary>
    private const string EyeTypeR = "R";

    /// <summary>
    /// 左眼标识
    /// </summary>
    private const string EyeTypeL = "L";

    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public RetailOrderQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<RetailOrderDto?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default
    )
    {
        RetailOrderDto? model = await _context
            .RetailOrderSummary.Where(x => x.RetailOrder.Id == id)
            .ProjectToType<RetailOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException("散镜订单不存在!");
        }

        return model;
    }

    /// <inheritdoc />
    public async Task<RetailOrderDto?> GetByNumberAsync(
        string number,
        CancellationToken cancellationToken = default
    )
    {
        RetailOrderDto? model = await _context
            .RetailOrderSummary.Where(x => x.RetailOrder.Number == number)
            .ProjectToType<RetailOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException($"散镜订单{number}不存在!");
        }

        return model;
    }

    /// <inheritdoc />
    public async Task<RetailOrderDto?> GetCanLeaveStockByNumberAsync(
        string number,
        CancellationToken cancellationToken = default
    )
    {
        RetailOrderDto? model = await _context
            .RetailOrderSummary.Where(x => x.RetailOrder.Number == number)
            .ProjectToType<RetailOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException($"散镜订单{number}不存在!");
        }

        if (model.Status != nameof(RetailOrderStatusEnum.Delivery))
        {
            throw new UserFriendlyException($"散镜订单{number}不是待出库状态!");
        }

        return model;
    }

    /// <inheritdoc />
    public async Task<List<RetailOrderDto>> GetListByIdsAsync(
        IEnumerable<long> ids,
        CancellationToken cancellationToken = default
    )
    {
        List<long> idList = ids.Distinct().ToList();
        if (idList.Count == 0)
        {
            return [];
        }

        List<RetailOrderDto> list = await _context
            .RetailOrderSummary.IgnoreAutoIncludes()
            .Where(x => idList.Contains(x.RetailOrder.Id))
            .OrderByDescending(x => x.RetailOrder.CreationTime)
            .ProjectToType<RetailOrderDto>()
            .ToListAsync(cancellationToken);
        return list;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<RetailOrderDto>> GetPageAsync(
        GetPageRetailOrdersQuery query,
        CancellationToken cancellationToken = default
    )
    {
        IQueryable<RetailOrderSummary> filtered = _context.RetailOrderSummary;
        filtered = filtered.WhereIf(!query.Number.IsNullOrWhiteSpace(), x =>
            x.RetailOrder.Number.Contains(query.Number!)
        );
        filtered = filtered.WhereIf(!query.Group.IsNullOrWhiteSpace(), x => false);

        filtered = filtered.WhereIf(!query.OutArea.IsNullOrWhiteSpace(), x =>
            x.RetailOrder.OutArea == query.OutArea
        );
        filtered = filtered.WhereIf(!query.CustomerOrderNumber.IsNullOrWhiteSpace(), x =>
            x.RetailOrder.CustomerOrderNumber.Contains(query.CustomerOrderNumber!)
        );
        filtered = filtered.WhereIf(!query.CustomerPONumber.IsNullOrWhiteSpace(), x =>
            x.RetailOrder.CustomerPONumber!.Contains(query.CustomerPONumber!)
        );
        filtered = filtered.WhereIf(!query.DocumentaryBarCode.IsNullOrWhiteSpace(), x =>
            x.RetailOrder.DocumentaryBarCode!.Contains(query.DocumentaryBarCode!)
        );
        filtered = filtered.WhereIf(query.StoreId is not null, x =>
            x.RetailOrder.StoreId == query.StoreId
        );
        filtered = filtered.WhereIf(!query.StoreCityCode.IsNullOrWhiteSpace(), x =>
            x.Store.CityCode == query.StoreCityCode
        );
        filtered = filtered.WhereIf(query.CustomerGroupId is not null, x =>
            x.RetailOrder.CustomerGroupId == query.CustomerGroupId
        );
        filtered = filtered.WhereIf(!query.SalesSpuCodeR.IsNullOrWhiteSpace(), x =>
            x.RetailOrderItemSummaryR.RetailOrderItem.SalesSpuCode == query.SalesSpuCodeR
        );

        filtered = filtered.WhereIf(!query.CustomerSpuCodeR.IsNullOrWhiteSpace(), x =>
            x.RetailOrderItemSummaryR.RetailOrderItem.CustomerSpuCode!.Contains(
                query.CustomerSpuCodeR!
            )
        );
        filtered = filtered.WhereIf(!query.CustomerSpuBagNumberR.IsNullOrWhiteSpace(), x =>
            x.RetailOrderItemSummaryR.CustomerSpu.BagNumber!.Contains(query.CustomerSpuBagNumberR!)
        );
        filtered = filtered.WhereIf(query.SpuIdR.HasValue, x =>
            x.RetailOrderItemSummaryR.RetailOrderItem.SpuId == query.SpuIdR
        );
        filtered = filtered.WhereIf(query.SupplierIdR.HasValue, x =>
            x.RetailOrderItemSummaryR.SpuSummary.Supplier.Id == query.SupplierIdR
        );
        filtered = filtered.WhereIf(query.WarehouseIdR.HasValue, x =>
            x.RetailOrderItemSummaryR.RetailOrderItem.WarehouseId == query.WarehouseIdR
        );
        filtered = filtered.WhereIf(!query.SalesSpuCodeL.IsNullOrWhiteSpace(), x =>
            x.RetailOrderItemSummaryL.RetailOrderItem.SalesSpuCode == query.SalesSpuCodeL
        );
        filtered = filtered.WhereIf(!query.CustomerSpuCodeL.IsNullOrWhiteSpace(), x =>
            x.RetailOrderItemSummaryL.RetailOrderItem.CustomerSpuCode!.Contains(
                query.CustomerSpuCodeL!
            )
        );
        filtered = filtered.WhereIf(!query.CustomerSpuBagNumberL.IsNullOrWhiteSpace(), x =>
            x.RetailOrderItemSummaryL.CustomerSpu.BagNumber!.Contains(query.CustomerSpuBagNumberL!)
        );
        filtered = filtered.WhereIf(query.SpuIdL.HasValue, x =>
            x.RetailOrderItemSummaryL.RetailOrderItem.SpuId == query.SpuIdL
        );
        filtered = filtered.WhereIf(query.SupplierIdL.HasValue, x =>
            x.RetailOrderItemSummaryL.SpuSummary.Supplier.Id == query.SupplierIdL
        );
        filtered = filtered.WhereIf(query.WarehouseIdL.HasValue, x =>
            x.RetailOrderItemSummaryL.RetailOrderItem.WarehouseId == query.WarehouseIdL
        );
        filtered = filtered.WhereIf(query.Reason != null, x =>
            x.RetailOrderTrackingSummarys.OrderByDescending(x => x.RetailOrderTracking.CreationTime)
                .Take(1)
                .Any(x => x.RetailOrderTracking.Reason == query.Reason)
        );

        filtered = filtered.WhereIf(!query.Coating.IsNullOrWhiteSpace(), x =>
            x.RetailOrder.Process.Coating == query.Coating
        );
        filtered = filtered.WhereIf(query.IsPrinted is not null, x =>
            x.RetailOrder.IsPrinted == query.IsPrinted
        );
        filtered = filtered.WhereIf(!query.Status.IsNullOrWhiteSpace(), x =>
            x.RetailOrder.Status == query.Status
        );
        filtered = filtered.WhereIf(query.Status.IsNullOrWhiteSpace(), x =>
            x.RetailOrder.Status != nameof(RetailOrderStatusEnum.Canceled)
        );
        filtered = filtered.WhereIf(!query.Creator.IsNullOrWhiteSpace(), x =>
            x.RetailOrder.Creator.Contains(query.Creator!)
        );
        filtered = filtered.WhereIf(query.CreationTimeStart is not null, x =>
            x.RetailOrder.CreationTime >= query.CreationTimeStart
        );
        filtered = filtered.WhereIf(query.CreationTimeEnd is not null, x =>
            x.RetailOrder.CreationTime <= query.CreationTimeEnd
        );
        filtered = filtered.WhereIf(query.FinishedTimeStart is not null, x =>
            x.RetailOrder.FinishedTime >= query.FinishedTimeStart
        );
        filtered = filtered.WhereIf(query.FinishedTimeEnd is not null, x =>
            x.RetailOrder.FinishedTime <= query.FinishedTimeEnd
        );
        filtered = filtered.WhereIf(query.NotInIds.Count > 0, x =>
            !query.NotInIds.Contains(x.RetailOrder.Id)
        );

        if (query.NoInputWorkStepId != null)
        {
            filtered = filtered.Where(x =>
                !x.RetailOrderTrackingSummarys.Any(x =>
                    x.RetailOrderTracking.WorkStepId == query.NoInputWorkStepId
                )
            );
        }
        if (query.InputWorkStepId != null)
        {
            filtered = filtered.Where(x =>
                x.RetailOrderTrackingSummarys.Any(x =>
                    x.RetailOrderTracking.WorkStepId == query.InputWorkStepId
                )
            );
        }
        if (query.IsBilling.HasValue)
        {
            if (query.IsBilling.Value)
            {
                filtered =
                    from RetailOrderView in filtered
                    where
                        (
                            from LeaveStockBatch in _context.LeaveStockBatch
                            where
                                LeaveStockBatch.RelationId == RetailOrderView.RetailOrder.Id
                                && LeaveStockBatch.RelationType
                                    == BusinessOrderTypeEnum.RetailOrder.ToString()
                                && LeaveStockBatch.Status
                                    == LeaveStockBatchStatusEnum.BillIssued.ToString()
                            select LeaveStockBatch.Id
                        ).Any()
                    select RetailOrderView;
            }
            else
            {
                filtered =
                    from RetailOrderView in filtered
                    where
                        (
                            from LeaveStockBatch in _context.LeaveStockBatch
                            where
                                LeaveStockBatch.RelationId == RetailOrderView.RetailOrder.Id
                                && LeaveStockBatch.RelationType
                                    == BusinessOrderTypeEnum.RetailOrder.ToString()
                                && (
                                    LeaveStockBatch.Status
                                        == LeaveStockBatchStatusEnum.Pending.ToString()
                                    || LeaveStockBatch.Status
                                        == LeaveStockBatchStatusEnum.Finished.ToString()
                                )
                            select LeaveStockBatch.Id
                        ).Any()
                    select RetailOrderView;
            }
        }

        int totalCount = await filtered.CountAsync(cancellationToken);
        var list = await filtered
            .OrderByDescending(x => x.RetailOrder.CreationTime)
            .PageBy(query)
            .ProjectToType<RetailOrderDto>()
            .ToListAsync(cancellationToken);
        return new PagedResultDto<RetailOrderDto>(totalCount, list);
    }

    /// <inheritdoc />
    public async Task<List<EveryDayOrderQtyDto>> GetEveryDayQtyAsync(
        CancellationToken cancellationToken = default
    )
    {
        DateTime start = DateTime.Today;
        DateTime end = start.AddDays(1);
        IQueryable<RetailOrder> orderQueryable = _context.RetailOrder.IgnoreAutoIncludes();

        double total = await orderQueryable
            .Where(x => x.CreationTime >= start && x.CreationTime <= end)
            .Select(x => (double?)x.Qty)
            .SumAsync(cancellationToken)
            ?? 0;

        return [new EveryDayOrderQtyDto { Name = "当日来单量", Value = total }];
    }

    /// <summary>
    /// 判断查询条件里是否有指定眼别的过滤项
    /// </summary>
    private static bool HasEyeFilter(GetPageRetailOrdersQuery query, string eyeType)
    {
        return eyeType == EyeTypeR
            ? !query.SalesSpuCodeR.IsNullOrWhiteSpace()
                || !query.CustomerSpuCodeR.IsNullOrWhiteSpace()
                || !query.CustomerSpuBagNumberR.IsNullOrWhiteSpace()
                || query.SpuIdR is not null
                || query.SupplierIdR is not null
                || query.WarehouseIdR is not null
            : !query.SalesSpuCodeL.IsNullOrWhiteSpace()
                || !query.CustomerSpuCodeL.IsNullOrWhiteSpace()
                || !query.CustomerSpuBagNumberL.IsNullOrWhiteSpace()
                || query.SpuIdL is not null
                || query.SupplierIdL is not null
                || query.WarehouseIdL is not null;
    }

    /// <summary>
    /// 按眼别组装明细过滤条件
    /// </summary>
    private static IQueryable<RetailOrderItemSummary> BuildEyeQueryable(
        IQueryable<RetailOrderItemSummary> itemQueryable,
        GetPageRetailOrdersQuery query,
        string eyeType
    )
    {
        IQueryable<RetailOrderItemSummary> eyeQueryable = itemQueryable.Where(x =>
            x.RetailOrderItem.EyeType == eyeType
        );
        if (eyeType == EyeTypeR)
        {
            eyeQueryable = eyeQueryable.WhereIf(!query.SalesSpuCodeR.IsNullOrWhiteSpace(), x =>
                x.SalesSpu != null && x.SalesSpu.Code == query.SalesSpuCodeR
            );
            eyeQueryable = eyeQueryable.WhereIf(!query.CustomerSpuCodeR.IsNullOrWhiteSpace(), x =>
                x.CustomerSpu != null && x.CustomerSpu.Code!.Contains(query.CustomerSpuCodeR!)
            );
            eyeQueryable = eyeQueryable.WhereIf(
                !query.CustomerSpuBagNumberR.IsNullOrWhiteSpace(),
                x =>
                    x.CustomerSpu != null
                    && x.CustomerSpu.BagNumber!.Contains(query.CustomerSpuBagNumberR!)
            );
            eyeQueryable = eyeQueryable.WhereIf(query.SpuIdR is not null, x =>
                x.RetailOrderItem.SpuId == query.SpuIdR
            );
            eyeQueryable = eyeQueryable.WhereIf(query.SupplierIdR is not null, x =>
                x.SpuSummary.Spu.SupplierId == query.SupplierIdR
            );
            eyeQueryable = eyeQueryable.WhereIf(query.WarehouseIdR is not null, x =>
                x.RetailOrderItem.WarehouseId == query.WarehouseIdR
            );
            return eyeQueryable;
        }

        eyeQueryable = eyeQueryable.WhereIf(!query.SalesSpuCodeL.IsNullOrWhiteSpace(), x =>
            x.SalesSpu != null && x.SalesSpu.Code == query.SalesSpuCodeL
        );
        eyeQueryable = eyeQueryable.WhereIf(!query.CustomerSpuCodeL.IsNullOrWhiteSpace(), x =>
            x.CustomerSpu != null && x.CustomerSpu.Code!.Contains(query.CustomerSpuCodeL!)
        );
        eyeQueryable = eyeQueryable.WhereIf(!query.CustomerSpuBagNumberL.IsNullOrWhiteSpace(), x =>
            x.CustomerSpu != null && x.CustomerSpu.BagNumber!.Contains(query.CustomerSpuBagNumberL!)
        );
        eyeQueryable = eyeQueryable.WhereIf(query.SpuIdL is not null, x =>
            x.RetailOrderItem.SpuId == query.SpuIdL
        );
        eyeQueryable = eyeQueryable.WhereIf(query.SupplierIdL is not null, x =>
            x.SpuSummary.Spu.SupplierId == query.SupplierIdL
        );
        eyeQueryable = eyeQueryable.WhereIf(query.WarehouseIdL is not null, x =>
            x.RetailOrderItem.WarehouseId == query.WarehouseIdL
        );
        return eyeQueryable;
    }

    /// <summary>
    /// 最新跟踪时间行
    /// </summary>
    private sealed class LatestTrackingRow
    {
        /// <summary>
        /// 散镜订单Id
        /// </summary>
        public long RetailOrderId { get; set; }

        /// <summary>
        /// 最新创建时间
        /// </summary>
        public DateTime CreationTime { get; set; }
    }
}
