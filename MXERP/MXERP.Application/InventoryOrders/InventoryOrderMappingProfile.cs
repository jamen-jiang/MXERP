using Mapster;
using MXERP.Application.InventoryOrders.Queries;
using MXERP.Application.Views;
using MXERP.Domain.InventoryOrders;

namespace MXERP.Application.InventoryOrders;

/// <summary>
/// 盘点单映射配置
/// </summary>
/// <remarks>
/// 盘点单主体、盘点单项、审计日志和产品列表(SkuItems)由 <see cref="InventoryOrderView"/> 摊平;
/// 产品项由 <see cref="InventoryOrderItemView"/> 摊平产品/供应商/仓库字段。
/// </remarks>
public sealed class InventoryOrderMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<InventoryOrder, InventoryOrderDto>();

        config.ForType<InventoryOrderView, InventoryOrderDto>()
            .Map(dest => dest.Id, src => src.InventoryOrder.Id)
            .Map(dest => dest.ProductType, src => src.InventoryOrder.ProductType)
            .Map(dest => dest.Number, src => src.InventoryOrder.Number)
            .Map(dest => dest.SkuItems, src => src.SkuItems)
            .Map(dest => dest.Qty, src => src.InventoryOrder.Qty)
            .Map(dest => dest.ProfitQty, src => src.InventoryOrder.ProfitQty)
            .Map(dest => dest.LossQty, src => src.InventoryOrder.LossQty)
            .Map(dest => dest.Status, src => src.InventoryOrder.Status)
            .Map(dest => dest.FinisherId, src => src.InventoryOrder.FinisherId)
            .Map(dest => dest.Finisher, src => src.InventoryOrder.Finisher)
            .Map(dest => dest.FinishedTime, src => src.InventoryOrder.FinishedTime)
            .Map(dest => dest.CancelerId, src => src.InventoryOrder.CancelerId)
            .Map(dest => dest.Canceler, src => src.InventoryOrder.Canceler)
            .Map(dest => dest.CanceledTime, src => src.InventoryOrder.CanceledTime)
            .Map(dest => dest.Remark, src => src.InventoryOrder.Remark)
            .Map(dest => dest.SkuInfos, src => src.InventoryOrderItemViews.OrderBy(x => x.InventoryOrderItem.Id))
            .Map(dest => dest.AuditLogs, src => src.AuditLogs.OrderByDescending(x => x.CreationTime))
            .Map(dest => dest.CreatorId, src => src.InventoryOrder.CreatorId)
            .Map(dest => dest.Creator, src => src.InventoryOrder.Creator)
            .Map(dest => dest.CreationTime, src => src.InventoryOrder.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.InventoryOrder.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.InventoryOrder.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.InventoryOrder.LastModificationTime);

        config.ForType<InventoryOrderItemView, InventoryOrderItemDto>()
            .Map(dest => dest.Id, src => src.InventoryOrderItem.Id)
            .Map(dest => dest.InventoryOrderId, src => src.InventoryOrderItem.InventoryOrderId ?? 0)
            .Map(dest => dest.SpuId, src => src.InventoryOrderItem.SpuId)
            .Map(dest => dest.SkuId, src => src.InventoryOrderItem.SkuId)
            .Map(dest => dest.WarehouseId, src => src.InventoryOrderItem.WarehouseId)
            .Map(dest => dest.Qty, src => src.InventoryOrderItem.Qty)
            .Map(dest => dest.ProfitQty, src => src.InventoryOrderItem.ProfitQty)
            .Map(dest => dest.LossQty, src => src.InventoryOrderItem.LossQty)
            .Map(dest => dest.SkuAttributes, src => src.InventoryOrderItem.SkuAttributes)
            .Map(dest => dest.OtherAttributes, src => src.InventoryOrderItem.OtherAttributes)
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
