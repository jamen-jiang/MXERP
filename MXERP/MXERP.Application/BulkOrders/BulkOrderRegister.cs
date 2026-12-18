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
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<BulkOrderSummary, BulkOrderDto>()
            .Map(dest => dest, src => src)
            .Map(dto => dto, src => src.BulkOrder)
            .Map(dest => dest.StoreCode, src => src.Store == null ? null : src.Store.Code)
            .Map(dest => dest.StoreName, src => src.Store == null ? null : src.Store.Name)
            .Map(dest => dest.CustomerGroupCode, src => src.CustomerGroup == null ? null : src.CustomerGroup.Code)
            .Map(dest => dest.CustomerGroupName, src => src.CustomerGroup == null ? null : src.CustomerGroup.Name)
            .Map(dest => dest.BulkOrderItems, src => src.BulkOrderItemSummarys)
            .Map(dest => dest.AuditLogs, src => src.AuditLogs);

        config
            .ForType<BulkOrderItemSummary, BulkOrderItemDto>()
            .Map(dest => dest, src => src)
            .Map(dest => dest, src => src.BulkOrderItem)
            .Map(dest => dest.SalesSpuCode, src => src.SalesSpu == null ? null : src.SalesSpu.Code)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu == null ? null : src.SalesSpu.Name)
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
            .Map(dest => dest.SpuCode, src => src.Spu == null ? null : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? null : src.Spu.Name)
            .Map(dest => dest.SupplierId, src => src.Spu == null ? (long?)null : src.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.Supplier == null ? null : src.Supplier.Code)
            .Map(
                dest => dest.WarehouseCode,
                src => src.Warehouse == null ? null : src.Warehouse.Code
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
            .Map(dest => dest.SkuInfos, src => src.BulkOrderItemSkuSummarys);

        config
            .ForType<BulkOrderItemSkuSummary, BulkOrderItemSalesSkuInfoDto>()
            .Map(dto => dto, domain => domain)
            .Map(dto => dto, domain => domain.BulkOrderItemSku)
            .Map(dest => dest.SalesSpuCode, src => src.SalesSpu == null ? null : src.SalesSpu.Code)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu == null ? null : src.SalesSpu.Name)
            .Map(
                dest => dest.SalesSpuDescription,
                src => src.SalesSpu == null ? null : src.SalesSpu.Description
            );
    }
}
