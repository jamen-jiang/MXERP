using Mapster;
using MXERP.Application.SpuStocks.Queries;
using SpuStockView = MXERP.Application.Views.SpuStockView;
using Snow.DependencyInjection;

namespace MXERP.Application.SpuStocks;

/// <summary>
/// 产品库存映射配置
/// </summary>
public sealed class SpuStockMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<SpuStockView, SpuStockDto>()
            .Map(dest => dest.ProductType, src => src.ProductType)
            .Map(dest => dest.SpuId, src => src.SpuId)
            .Map(dest => dest.SpuCode, src => src.SpuView == null || src.SpuView.Spu == null ? string.Empty : src.SpuView.Spu.Code)
            .Map(dest => dest.SpuName, src => src.SpuView == null || src.SpuView.Spu == null ? string.Empty : src.SpuView.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.SpuView == null || src.SpuView.Spu == null ? null : src.SpuView.Spu.Description)
            .Map(dest => dest.SupplierId, src => src.SpuView == null || src.SpuView.Spu == null ? 0L : src.SpuView.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.SpuView == null || src.SpuView.Supplier == null ? string.Empty : src.SpuView.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.SpuView == null || src.SpuView.Supplier == null ? string.Empty : src.SpuView.Supplier.Name)
            .Map(dest => dest.UnitCode, src => src.SpuView == null || src.SpuView.Unit == null ? string.Empty : src.SpuView.Unit.Code)
            .Map(dest => dest.WarehouseId, src => src.WarehouseId)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse == null ? string.Empty : src.Warehouse.Code)
            .Map(dest => dest.WarehouseName, src => src.Warehouse == null ? string.Empty : src.Warehouse.Name)
            .Map(dest => dest.Qty, src => src.Qty)
            .Map(dest => dest.FreezeQty, src => src.FreezeQty)
            .Map(dest => dest.UpperLimitQty, src => src.UpperLimitQty)
            .Map(dest => dest.LowerLimitQty, src => src.LowerLimitQty)
            .Map(dest => dest.SpuAttributes, src => src.SpuView == null || src.SpuView.Spu == null ? null : src.SpuView.Spu.Attributes)
            .Ignore(dest => dest.ActualQty);
    }
}
