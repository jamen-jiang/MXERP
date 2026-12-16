using Mapster;
using MXERP.Application.AuditLogs.Queries;
using MXERP.Application.BulkOrders.Queries;
using MXERP.Application.Common.Dtos;
using MXERP.Application.Summarys;

namespace MXERP.Application.BulkOrders;

/// <summary>
/// 批量订单查询视图映射。
/// </summary>
public sealed class BulkOrderRegister : IRegister
{
    private const double AssignEpsilon = 0.000000001;

    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<BulkOrderSummary, BulkOrderDto>()
            .Map(dest => dest.Id, src => src.BulkOrder.Id)
            .Map(dest => dest.ProductType, src => src.BulkOrder.ProductType)
            .Map(dest => dest.IsAssign, src => Math.Abs(src.BulkOrder.DeductQty + src.BulkOrder.CustomizedQty - src.BulkOrder.Qty) < AssignEpsilon)
            .Map(dest => dest.Number, src => src.BulkOrder.Number)
            .Map(dest => dest.CustomerOrderNumber, src => src.BulkOrder.CustomerOrderNumber)
            .Map(dest => dest.CustomerPONumber, src => src.BulkOrder.CustomerPONumber)
            .Map(dest => dest.OrderRef, src => src.BulkOrder.OrderRef)
            .Map(dest => dest.CustomerSerialNumber, src => src.BulkOrder.CustomerSerialNumber)
            .Map(dest => dest.StoreId, src => src.BulkOrder.StoreId)
            .Map(dest => dest.StoreCode, src => src.Store == null ? null : src.Store.Code)
            .Map(dest => dest.StoreName, src => src.Store == null ? null : src.Store.Name)
            .Map(dest => dest.CompanyId, src => src.BulkOrder.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.Company == null ? null : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? null : src.Company.Name)
            .Map(dest => dest.TransportWay, src => src.BulkOrder.TransportWay)
            .Map(dest => dest.DeliveryOn, src => src.BulkOrder.DeliveryOn)
            .Map(dest => dest.Qty, src => src.BulkOrder.Qty)
            .Map(dest => dest.DeductQty, src => src.BulkOrder.DeductQty)
            .Map(dest => dest.CustomizedQty, src => src.BulkOrder.CustomizedQty)
            .Map(dest => dest.LeaveStockQty, src => src.BulkOrder.LeaveStockQty)
            .Map(dest => dest.OweQty, src => src.BulkOrder.Qty - src.BulkOrder.LeaveStockQty)
            .Map(dest => dest.PendingLeaveStockQty, src => src.PendingLeaveStockQty)
            .Map(dest => dest.Status, src => src.BulkOrder.Status)
            .Map(dest => dest.PasserId, src => src.BulkOrder.PasserId)
            .Map(dest => dest.Passer, src => src.BulkOrder.Passer)
            .Map(dest => dest.PassedTime, src => src.BulkOrder.PassedTime)
            .Map(dest => dest.FinisherId, src => src.BulkOrder.FinisherId)
            .Map(dest => dest.Finisher, src => src.BulkOrder.Finisher)
            .Map(dest => dest.FinishedTime, src => src.BulkOrder.FinishedTime)
            .Map(dest => dest.CancelerId, src => src.BulkOrder.CancelerId)
            .Map(dest => dest.Canceler, src => src.BulkOrder.Canceler)
            .Map(dest => dest.CanceledTime, src => src.BulkOrder.CanceledTime)
            .Map(dest => dest.Remark, src => src.BulkOrder.Remark)
            .Map(dest => dest.CreatorId, src => src.BulkOrder.CreatorId)
            .Map(dest => dest.Creator, src => src.BulkOrder.Creator)
            .Map(dest => dest.CreationTime, src => src.BulkOrder.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.BulkOrder.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.BulkOrder.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.BulkOrder.LastModificationTime)
            .Map(dest => dest.BulkOrderItems, src => src.BulkOrderItemSummarys)
            .Map(dest => dest.AuditLogs, src => src.AuditLogs);

        config.ForType<BulkOrderItemSummary, BulkOrderItemDto>()
            .Map(dest => dest.Id, src => src.BulkOrderItem.Id)
            .Map(dest => dest.IsAssign, src => Math.Abs(src.BulkOrderItem.DeductQty + src.BulkOrderItem.CustomizedQty - src.BulkOrderItem.Qty) < AssignEpsilon)
            .Map(dest => dest.IsConfirm, src => src.BulkOrderItem.IsConfirm)
            .Map(dest => dest.BulkOrderId, src => src.BulkOrderItem.BulkOrderId)
            .Map(dest => dest.SalesSpuId, src => src.BulkOrderItem.SalesSpuId)
            .Map(dest => dest.SalesSpuCode, src => src.BulkOrderItem.SalesSpuCode)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu == null ? null : src.SalesSpu.Name)
            .Map(dest => dest.SalesSpuDescription, src => src.SalesSpu == null ? null : src.SalesSpu.Description)
            .Map(dest => dest.CustomerSpuId, src => src.BulkOrderItem.CustomerSpuId)
            .Map(dest => dest.CustomerSpuCode, src => src.BulkOrderItem.CustomerSpuCode)
            .Map(dest => dest.CustomerSpuBagNumber, src => src.CustomerSpu == null ? null : src.CustomerSpu.BagNumber)
            .Map(dest => dest.BrandId, src => src.Spu == null ? null : src.Spu.BrandId)
            .Map(dest => dest.BrandCode, src => src.Brand == null ? null : src.Brand.Code)
            .Map(dest => dest.BrandName, src => src.Brand == null ? null : src.Brand.Name)
            .Map(dest => dest.SpuId, src => src.BulkOrderItem.SpuId)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? null : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? null : src.Spu.Name)
            .Map(dest => dest.SupplierId, src => src.Spu == null ? (long?)null : src.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.Supplier == null ? null : src.Supplier.Code)
            .Map(dest => dest.WarehouseId, src => src.BulkOrderItem.WarehouseId)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse == null ? null : src.Warehouse.Code)
            .Map(dest => dest.Qty, src => src.BulkOrderItem.Qty)
            .Map(dest => dest.DeductQty, src => src.BulkOrderItem.DeductQty)
            .Map(dest => dest.CustomizedQty, src => src.BulkOrderItem.CustomizedQty)
            .Map(dest => dest.LeaveStockQty, src => src.BulkOrderItem.LeaveStockQty)
            .Map(dest => dest.OweQty, src => src.BulkOrderItem.Qty - src.BulkOrderItem.LeaveStockQty)
            .Map(dest => dest.PendingLeaveStockQty, src => src.PendingLeaveStockQty)
            .Map(dest => dest.PacketInfo, src => string.IsNullOrWhiteSpace(src.BulkOrderItem.PacketInfo)
                ? src.SalesSpu == null ? null : src.SalesSpu.BulkOrderPacketInfo
                : src.BulkOrderItem.PacketInfo)
            .Map(dest => dest.Remark, src => src.BulkOrderItem.Remark)
            .Map(dest => dest.SkuInfos, src => src.BulkOrderItemSkuSummarys)
            .Map(dest => dest.AttachmentIds, src => src.AttachmentIds == null ? new List<long>() : src.AttachmentIds.ToList());

        config.ForType<BulkOrderItemSkuSummary, BulkOrderItemSalesSkuInfoDto>()
            .Map(dest => dest.Id, src => src.BulkOrderItemSku.Id)
            .Map(dest => dest.BulkOrderId, src => src.BulkOrderId)
            .Map(dest => dest.BulkOrderItemId, src => src.BulkOrderItemSku.BulkOrderItemId)
            .Map(dest => dest.SalesSpuId, src => src.BulkOrderItemSku.SalesSpuId)
            .Map(dest => dest.SalesSpuCode, src => src.SalesSpu == null ? null : src.SalesSpu.Code)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu == null ? null : src.SalesSpu.Name)
            .Map(dest => dest.SalesSpuDescription, src => src.SalesSpu == null ? null : src.SalesSpu.Description)
            .Map(dest => dest.Qty, src => src.BulkOrderItemSku.Qty)
            .Map(dest => dest.DeductQty, src => src.BulkOrderItemSku.DeductQty)
            .Map(dest => dest.CustomizedQty, src => src.BulkOrderItemSku.CustomizedQty)
            .Map(dest => dest.LeaveStockQty, src => src.BulkOrderItemSku.LeaveStockQty)
            .Map(dest => dest.OweQty, src => src.BulkOrderItemSku.Qty - src.BulkOrderItemSku.LeaveStockQty)
            .Map(dest => dest.PendingLeaveStockQty, src => src.PendingLeaveStockQty)
            .Map(dest => dest.SpecAttributes, src => SpecAttributesDto.From(src.BulkOrderItemSku.SpecAttributes))
            .Map(dest => dest.OtherAttributes, src => src.BulkOrderItemSku.OtherAttributes);
    }
}
