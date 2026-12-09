using Mapster;
using MXERP.Application.EnterStockOrders.Queries;
using MXERP.Application.Views;
using MXERP.Domain.EnterStockOrders;

namespace MXERP.Application.EnterStockOrders;

/// <summary>
/// 入库单映射配置
/// </summary>
/// <remarks>
/// 入库单主体、产品项、审计日志和产品列表由 <see cref="EnterStockOrderView"/> 摊平;
/// 关联号(RelationNumber)由查询服务在内存中回填。
/// </remarks>
public sealed class EnterStockOrderMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<EnterStockOrder, EnterStockOrderDto>();

        config.ForType<EnterStockOrderView, EnterStockOrderDto>()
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
            .Map(dest => dest.SkuInfos, src => src.EnterStockOrderItemViews)
            .Map(dest => dest.AuditLogs, src => src.AuditLogs.OrderByDescending(x => x.CreationTime))
            .Map(dest => dest.CreatorId, src => src.EnterStockOrder.CreatorId)
            .Map(dest => dest.Creator, src => src.EnterStockOrder.Creator)
            .Map(dest => dest.CreationTime, src => src.EnterStockOrder.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.EnterStockOrder.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.EnterStockOrder.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.EnterStockOrder.LastModificationTime);

        config.ForType<EnterStockOrderItemView, EnterStockOrderItemDto>()
            .Map(dest => dest.Id, src => src.EnterStockOrderItem.Id)
            .Map(dest => dest.EnterStockOrderId, src => src.EnterStockOrderItem.EnterStockOrderId ?? 0)
            .Map(dest => dest.SpuId, src => src.EnterStockOrderItem.SpuId)
            .Map(dest => dest.SkuId, src => src.EnterStockOrderItem.SkuId)
            .Map(dest => dest.WarehouseId, src => src.EnterStockOrderItem.WarehouseId)
            .Map(dest => dest.Qty, src => src.EnterStockOrderItem.Qty)
            .Map(dest => dest.ReversalQty, src => src.EnterStockOrderItem.ReversalQty)
            .Map(dest => dest.Price, src => src.EnterStockOrderItem.Price)
            .Map(dest => dest.SkuAttributes, src => src.EnterStockOrderItem.SkuAttributes)
            .Map(dest => dest.OtherAttributes, src => src.EnterStockOrderItem.OtherAttributes)
            .Map(dest => dest.SpuCode, src => src.SkuView == null || src.SkuView.Spu == null ? null : src.SkuView.Spu.Code)
            .Map(dest => dest.SpuName, src => src.SkuView == null || src.SkuView.Spu == null ? null : src.SkuView.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.SkuView == null || src.SkuView.Spu == null ? null : src.SkuView.Spu.Description)
            .Map(dest => dest.SupplierId, src => src.SkuView == null || src.SkuView.Spu == null ? (long?)null : src.SkuView.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.SkuView == null || src.SkuView.Supplier == null ? null : src.SkuView.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.SkuView == null || src.SkuView.Supplier == null ? null : src.SkuView.Supplier.Name)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse == null ? null : src.Warehouse.Code)
            .Map(dest => dest.WarehouseName, src => src.Warehouse == null ? null : src.Warehouse.Name);
    }
}