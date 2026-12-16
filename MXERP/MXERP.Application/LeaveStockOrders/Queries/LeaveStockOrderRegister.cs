using Mapster;
using MXERP.Application.LeaveStockOrders.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.LeaveStockOrders;

namespace MXERP.Application.LeaveStockOrders.Queries;

/// <summary>
/// 出库单映射配置
/// </summary>
/// <remarks>
/// 出库单主体、产品项、审计日志和产品列表由 <see cref="LeaveStockOrderSummary"/> 摊平;
/// 关联号(RelationNumber)由查询服务在内存中回填。
/// </remarks>
public sealed class LeaveStockOrderRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<LeaveStockOrder, LeaveStockOrderDto>();

        config
            .ForType<LeaveStockOrderSummary, LeaveStockOrderDto>()
            .Map(dest => dest.Id, src => src.LeaveStockOrder.Id)
            .Map(dest => dest.ProductType, src => src.LeaveStockOrder.ProductType)
            .Map(dest => dest.Number, src => src.LeaveStockOrder.Number)
            .Map(dest => dest.RelationType, src => src.LeaveStockOrder.RelationType)
            .Map(dest => dest.BusinessType, src => src.LeaveStockOrder.BusinessType)
            .Map(dest => dest.SkuItems, src => src.SkuItems)
            .Map(dest => dest.Qty, src => src.LeaveStockOrder.Qty)
            .Map(dest => dest.ReversalQty, src => src.LeaveStockOrder.ReversalQty)
            .Map(dest => dest.Status, src => src.LeaveStockOrder.Status)
            .Map(dest => dest.FinisherId, src => src.LeaveStockOrder.FinisherId)
            .Map(dest => dest.Finisher, src => src.LeaveStockOrder.Finisher)
            .Map(dest => dest.FinishedTime, src => src.LeaveStockOrder.FinishedTime)
            .Map(dest => dest.CancelerId, src => src.LeaveStockOrder.CancelerId)
            .Map(dest => dest.Canceler, src => src.LeaveStockOrder.Canceler)
            .Map(dest => dest.CanceledTime, src => src.LeaveStockOrder.CanceledTime)
            .Map(dest => dest.Remark, src => src.LeaveStockOrder.Remark)
            .Map(dest => dest.SkuInfos, src => src.LeaveStockOrderItemSummarys)
            .Map(
                dest => dest.AuditLogs,
                src => src.AuditLogs.OrderByDescending(x => x.CreationTime)
            )
            .Map(dest => dest.CreatorId, src => src.LeaveStockOrder.CreatorId)
            .Map(dest => dest.Creator, src => src.LeaveStockOrder.Creator)
            .Map(dest => dest.CreationTime, src => src.LeaveStockOrder.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.LeaveStockOrder.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.LeaveStockOrder.LastModifier)
            .Map(
                dest => dest.LastModificationTime,
                src => src.LeaveStockOrder.LastModificationTime
            );

        config
            .ForType<LeaveStockOrderItemSummary, LeaveStockOrderItemDto>()
            .Map(dest => dest.Id, src => src.LeaveStockOrderItem.Id)
            .Map(dest => dest.LeaveStockOrderId, src => src.LeaveStockOrderItem.LeaveStockOrderId)
            .Map(dest => dest.SpuId, src => src.LeaveStockOrderItem.SpuId)
            .Map(dest => dest.SkuId, src => src.LeaveStockOrderItem.SkuId)
            .Map(dest => dest.WarehouseId, src => src.LeaveStockOrderItem.WarehouseId)
            .Map(dest => dest.Qty, src => src.LeaveStockOrderItem.Qty)
            .Map(dest => dest.Price, src => src.LeaveStockOrderItem.Price)
            .Map(dest => dest.SpecAttributes, src => src.LeaveStockOrderItem.SpecAttributes)
            .Map(dest => dest.OtherAttributes, src => src.LeaveStockOrderItem.OtherAttributes)
            .Map(
                dest => dest.SpuCode,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Spu == null
                        ? null
                        : src.SkuSummary.Spu.Code
            )
            .Map(
                dest => dest.SpuName,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Spu == null
                        ? null
                        : src.SkuSummary.Spu.Name
            )
            .Map(
                dest => dest.SpuDescription,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Spu == null
                        ? null
                        : src.SkuSummary.Spu.Description
            )
            .Map(
                dest => dest.SupplierId,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Spu == null
                        ? (long?)null
                        : src.SkuSummary.Spu.SupplierId
            )
            .Map(
                dest => dest.SupplierCode,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Supplier == null
                        ? null
                        : src.SkuSummary.Supplier.Code
            )
            .Map(
                dest => dest.SupplierName,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Supplier == null
                        ? null
                        : src.SkuSummary.Supplier.Name
            )
            .Map(
                dest => dest.WarehouseCode,
                src => src.Warehouse == null ? null : src.Warehouse.Code
            )
            .Map(
                dest => dest.WarehouseName,
                src => src.Warehouse == null ? null : src.Warehouse.Name
            );
    }
}
