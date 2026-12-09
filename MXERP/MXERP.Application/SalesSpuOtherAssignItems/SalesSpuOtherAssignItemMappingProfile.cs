using Mapster;
using MXERP.Application.SalesSpuOtherAssignItems.Queries;
using MXERP.Application.Views;
using Snow.DependencyInjection;

namespace MXERP.Application.SalesSpuOtherAssignItems;

/// <summary>
/// 销售产品其他分配项映射配置
/// </summary>
public sealed class SalesSpuOtherAssignItemMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<SalesSpuOtherAssignItemView, SalesSpuOtherAssignItemDto>()
            .Map(dest => dest.Id, src => src.SalesSpuOtherAssignItem.Id)
            .Map(dest => dest.CompanyId, src => src.Company == null ? 0L : src.Company.Id)
            .Map(dest => dest.CompanyCode, src => src.Company == null ? string.Empty : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? string.Empty : src.Company.Name)
            .Map(dest => dest.SalesSpuId, src => src.SalesSpuOtherAssignItem.SalesSpuId)
            .Map(dest => dest.SalesSpuCode, src => src.SalesSpu == null ? string.Empty : src.SalesSpu.Code)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu == null ? string.Empty : src.SalesSpu.Name)
            .Map(dest => dest.SalesSpuDescription, src => src.SalesSpu == null ? null : src.SalesSpu.Description)
            .Map(dest => dest.Coating, src => src.SalesSpuOtherAssignItem.Coating)
            .Map(dest => dest.SpuId, src => src.SalesSpuOtherAssignItem.SpuId)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? string.Empty : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? string.Empty : src.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.Spu == null ? null : src.Spu.Description)
            .Map(dest => dest.SupplierId, src => src.Spu == null ? (long?)null : src.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.Supplier == null ? string.Empty : src.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.Supplier == null ? string.Empty : src.Supplier.Name)
            .Map(dest => dest.SupplierNumber, src => src.Supplier == null ? null : src.Supplier.Number)
            .Map(dest => dest.WarehouseId, src => src.SalesSpuOtherAssignItem.WarehouseId)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse == null ? string.Empty : src.Warehouse.Code)
            .Map(dest => dest.WarehouseName, src => src.Warehouse == null ? string.Empty : src.Warehouse.Name)
            .Map(dest => dest.CreatorId, src => src.SalesSpuOtherAssignItem.CreatorId)
            .Map(dest => dest.Creator, src => src.SalesSpuOtherAssignItem.Creator)
            .Map(dest => dest.CreationTime, src => src.SalesSpuOtherAssignItem.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.SalesSpuOtherAssignItem.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.SalesSpuOtherAssignItem.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.SalesSpuOtherAssignItem.LastModificationTime);
    }
}
