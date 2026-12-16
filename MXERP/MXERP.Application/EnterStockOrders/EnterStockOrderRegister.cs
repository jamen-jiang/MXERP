using Mapster;
using MXERP.Application.EnterStockOrders.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.EnterStockOrders;

namespace MXERP.Application.EnterStockOrders;

/// <summary>
/// 入库单映射配置
/// </summary>
/// <remarks>
/// 入库单主体、产品项、审计日志和产品列表由 <see cref="EnterStockOrderSummary"/> 摊平;
/// 关联号(RelationNumber)由查询服务在内存中回填。
/// </remarks>
public sealed class EnterStockOrderRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<EnterStockOrder, EnterStockOrderDto>();

        config
            .ForType<EnterStockOrderSummary, EnterStockOrderDto>()
            .Map(dest => dest.Id, src => src.EnterStockOrder.Id)
            .Map(dest => dest.ProductType, src => src.EnterStockOrder.ProductType)
            .Map(dest => dest.Number, src => src.EnterStockOrder.Number)
            .Map(dest => dest.BusinessType, src => src.EnterStockOrder.BusinessType)
            .Map(dest => dest.RelationType, src => src.EnterStockOrder.RelationType)
            .Map(dest => dest.SkuItems, src => src.SkuItems)
            .Map(dest => dest.Qty, src => src.EnterStockOrder.Qty)
            .Map(dest => dest.ReversalQty, src => src.EnterStockOrder.ReversalQty)
            .Map(dest => dest.Status, src => src.EnterStockOrder.Status)
            .Map(dest => dest.FinisherId, src => src.EnterStockOrder.FinisherId)
            .Map(dest => dest.Finisher, src => src.EnterStockOrder.Finisher)
            .Map(dest => dest.FinishedTime, src => src.EnterStockOrder.FinishedTime)
            .Map(dest => dest.CancelerId, src => src.EnterStockOrder.CancelerId)
            .Map(dest => dest.Canceler, src => src.EnterStockOrder.Canceler)
            .Map(dest => dest.CanceledTime, src => src.EnterStockOrder.CanceledTime)
            .Map(dest => dest.Remark, src => src.EnterStockOrder.Remark)
            .Map(dest => dest.SkuInfos, src => src.EnterStockOrderItemSummarys)
            .Map(
                dest => dest.AuditLogs,
                src => src.AuditLogs.OrderByDescending(x => x.CreationTime)
            )
            .Map(dest => dest.CreatorId, src => src.EnterStockOrder.CreatorId)
            .Map(dest => dest.Creator, src => src.EnterStockOrder.Creator)
            .Map(dest => dest.CreationTime, src => src.EnterStockOrder.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.EnterStockOrder.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.EnterStockOrder.LastModifier)
            .Map(
                dest => dest.LastModificationTime,
                src => src.EnterStockOrder.LastModificationTime
            );

        config
            .ForType<EnterStockOrderItemSummary, EnterStockOrderItemDto>()
            .Map(dest => dest.Id, src => src.EnterStockOrderItem.Id)
            .Map(dest => dest.EnterStockOrderId, src => src.EnterStockOrderItem.EnterStockOrderId)
            .Map(dest => dest.SpuId, src => src.EnterStockOrderItem.SpuId)
            .Map(dest => dest.SkuId, src => src.EnterStockOrderItem.SkuId)
            .Map(dest => dest.WarehouseId, src => src.EnterStockOrderItem.WarehouseId)
            .Map(dest => dest.Qty, src => src.EnterStockOrderItem.Qty)
            .Map(dest => dest.ReversalQty, src => src.EnterStockOrderItem.ReversalQty)
            .Map(dest => dest.Price, src => src.EnterStockOrderItem.Price)
            .Map(dest => dest.SpecAttributes, src => src.EnterStockOrderItem.SpecAttributes)
            .Map(dest => dest.OtherAttributes, src => src.EnterStockOrderItem.OtherAttributes)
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
