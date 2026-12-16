using Mapster;
using MXERP.Application.InventoryOrders.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.InventoryOrders;

namespace MXERP.Application.InventoryOrders;

/// <summary>
/// 盘点单映射配置
/// </summary>
/// <remarks>
/// 盘点单主体、盘点单项、审计日志和产品列表(SkuItems)由 <see cref="InventoryOrderSummary"/> 摊平;
/// 产品项由 <see cref="InventoryOrderItemSummary"/> 摊平产品/供应商/仓库字段。
/// </remarks>
public sealed class InventoryOrderRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<InventoryOrder, InventoryOrderDto>();

        config
            .ForType<InventoryOrderSummary, InventoryOrderDto>()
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
            .Map(
                dest => dest.SkuInfos,
                src => src.InventoryOrderItemSummarys.OrderBy(x => x.InventoryOrderItem.Id)
            )
            .Map(
                dest => dest.AuditLogs,
                src => src.AuditLogs.OrderByDescending(x => x.CreationTime)
            )
            .Map(dest => dest.CreatorId, src => src.InventoryOrder.CreatorId)
            .Map(dest => dest.Creator, src => src.InventoryOrder.Creator)
            .Map(dest => dest.CreationTime, src => src.InventoryOrder.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.InventoryOrder.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.InventoryOrder.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.InventoryOrder.LastModificationTime);

        config
            .ForType<InventoryOrderItemSummary, InventoryOrderItemDto>()
            .Map(dest => dest.Id, src => src.InventoryOrderItem.Id)
            .Map(dest => dest.InventoryOrderId, src => src.InventoryOrderItem.InventoryOrderId)
            .Map(dest => dest.SpuId, src => src.InventoryOrderItem.SpuId)
            .Map(dest => dest.SkuId, src => src.InventoryOrderItem.SkuId)
            .Map(dest => dest.WarehouseId, src => src.InventoryOrderItem.WarehouseId)
            .Map(dest => dest.Qty, src => src.InventoryOrderItem.Qty)
            .Map(dest => dest.ProfitQty, src => src.InventoryOrderItem.ProfitQty)
            .Map(dest => dest.LossQty, src => src.InventoryOrderItem.LossQty)
            .Map(dest => dest.SpecAttributes, src => src.InventoryOrderItem.SpecAttributes)
            .Map(dest => dest.OtherAttributes, src => src.InventoryOrderItem.OtherAttributes)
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
