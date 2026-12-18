using Mapster;
using MXERP.Application.BulkOrderItems.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.BulkOrderItems;

/// <summary>
/// 批量订单项查询视图映射。
/// </summary>
public sealed class BulkOrderItemRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<BulkOrderItemExpandedSummary, BulkOrderItemExpandedDto>()
            .Map(dto => dto, domain => domain)
            .Map(dto => dto, domain => domain.BulkOrderItem)
            .Map(
                dest => dest.SalesSpuCode,
                src => src.SalesSpu == null ? string.Empty : src.SalesSpu.Code
            )
            .Map(
                dest => dest.SalesSpuName,
                src => src.SalesSpu == null ? string.Empty : src.SalesSpu.Name
            )
            .Map(
                dest => dest.SalesSpuDescription,
                src => src.SalesSpu == null ? null : src.SalesSpu.Description
            )
            .Map(
                dest => dest.CustomerSpuCode,
                src => src.CustomerSpu == null ? null : src.CustomerSpu.Code
            )
            .Map(
                dest => dest.CustomerSpuBagNumber,
                src => src.CustomerSpu == null ? null : src.CustomerSpu.BagNumber
            )
            .Map(dest => dest.BrandId, src => src.Spu == null ? null : src.Spu.BrandId)
            .Map(dest => dest.BrandCode, src => src.Brand == null ? null : src.Brand.Code)
            .Map(dest => dest.BrandName, src => src.Brand == null ? null : src.Brand.Name)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? string.Empty : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? string.Empty : src.Spu.Name)
            .Map(dest => dest.SupplierId, src => src.Spu == null ? 0 : src.Spu.SupplierId)
            .Map(
                dest => dest.SupplierCode,
                src => src.Supplier == null ? string.Empty : src.Supplier.Code
            )
            .Map(
                dest => dest.WarehouseCode,
                src => src.Warehouse == null ? string.Empty : src.Warehouse.Code
            )
            .Map(
                dest => dest.PacketInfo,
                src =>
                    src.BulkOrderItem.PacketInfo.IsNullOrWhiteSpace()
                        ? src.SalesSpu == null
                            ? null
                            : src.SalesSpu.BulkOrderPacketInfo
                        : src.BulkOrderItem.PacketInfo
            )
            .Map(dest => dest.ProductType, src => src.BulkOrder.ProductType)
            .Map(dest => dest.Number, src => src.BulkOrder.Number)
            .Map(dest => dest.CustomerOrderNumber, src => src.BulkOrder.CustomerOrderNumber)
            .Map(dest => dest.CustomerPONumber, src => src.BulkOrder.CustomerPONumber)
            .Map(dest => dest.OrderRef, src => src.BulkOrder.OrderRef)
            .Map(dest => dest.CustomerSerialNumber, src => src.BulkOrder.CustomerSerialNumber)
            .Map(dest => dest.StoreId, src => src.BulkOrder.StoreId)
            .Map(dest => dest.StoreCode, src => src.Store == null ? string.Empty : src.Store.Code)
            .Map(dest => dest.StoreName, src => src.Store == null ? string.Empty : src.Store.Name)
            .Map(dest => dest.CustomerGroupId, src => src.BulkOrder.CustomerGroupId)
            .Map(
                dest => dest.CustomerGroupCode,
                src => src.CustomerGroup == null ? string.Empty : src.CustomerGroup.Code
            )
            .Map(
                dest => dest.CustomerGroupName,
                src => src.CustomerGroup == null ? string.Empty : src.CustomerGroup.Name
            )
            .Map(dest => dest.TransportWay, src => src.BulkOrder.TransportWay)
            .Map(dest => dest.DeliveryOn, src => src.BulkOrder.DeliveryOn)
            .Map(dest => dest.FinishedTime, src => src.BulkOrder.FinishedTime)
            .Map(dest => dest.Status, src => src.BulkOrder.Status)
            .Map(dest => dest.BulkOrderRemark, src => src.BulkOrder.Remark)
            .Map(dest => dest.SkuInfos, src => src.BulkOrderItemSkuSummarys);
    }
}
