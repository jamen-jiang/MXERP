using Mapster;
using MXERP.Application.LeaveStockBatches.Queries;
using MXERP.Domain.LeaveStockBatches;
using Snow.DependencyInjection;

namespace MXERP.Application.LeaveStockBatches;

/// <summary>
/// 出库批次映射配置: 对齐 Java 侧 Mapper 的列到字段映射
/// </summary>
public sealed class LeaveStockBatchMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<LeaveStockBatchItemJoinShape, LeaveStockBatchItemDto>()
            .Map(dest => dest.Id, src => src.Item.Id)
            .Map(dest => dest.LeaveStockBatchId, src => src.Item.LeaveStockBatchId ?? 0)
            .Map(dest => dest.RelationItemId, src => src.Item.RelationItemId)
            .Map(dest => dest.SkuId, src => src.Item.SkuId)
            .Map(dest => dest.SpuId, src => src.Item.SpuId)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? null : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? null : src.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.Spu == null ? null : src.Spu.Description)
            .Map(dest => dest.SupplierId, src => src.Spu == null ? (long?)null : src.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.Supplier == null ? null : src.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.Supplier == null ? null : src.Supplier.Name)
            .Map(dest => dest.WarehouseId, src => src.Item.WarehouseId)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse == null ? null : src.Warehouse.Code)
            .Map(dest => dest.WarehouseName, src => src.Warehouse == null ? null : src.Warehouse.Name)
            .Map(dest => dest.Qty, src => src.Item.Qty)
            .Map(dest => dest.LeaveStockQty, src => src.Item.LeaveStockQty)
            .Map(dest => dest.SkuAttributes, src => src.Item.SkuAttributes)
            .Map(dest => dest.OtherAttributes, src => src.Item.OtherAttributes)
            .Map(dest => dest.SalesSpuId, src => src.Item.SalesSpuId)
            .Map(dest => dest.SalesSpuCode, src => src.Item.SalesSpuCode)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu == null ? null : src.SalesSpu.Name)
            .Map(dest => dest.SalesSpuDescription, src => src.SalesSpu == null ? null : src.SalesSpu.Description)
            .Map(dest => dest.CustomerSpuId, src => src.Item.CustomerSpuId)
            .Map(dest => dest.CustomerSpuCode, src => src.Item.CustomerSpuCode)
            .Map(dest => dest.CustomerSpuBagNumber, src => src.CustomerSpu == null ? null : src.CustomerSpu.BagNumber)
            .Map(dest => dest.BrandId, src => src.CustomerSpu == null ? (long?)null : src.CustomerSpu.BrandId)
            .Map(dest => dest.BrandCode, src => src.Brand == null ? null : src.Brand.Code)
            .Map(dest => dest.BrandName, src => src.Brand == null ? null : src.Brand.Name);
    }
}
