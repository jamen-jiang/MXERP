using Mapster;
using MXERP.Application.Stocks;
using MXERP.Application.Stocks.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.Mapster;

/// <summary>
/// 库存映射配置
/// </summary>
public sealed class StockRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<StockSummary, StockDto>()
            .Map(dest => dest, src => src.Stock)
            .Map(dest => dest.SpuCode, src => src.SkuSummary.Spu.Code)
            .Map(dest => dest.SpuName, src => src.SkuSummary.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.SkuSummary.Spu.Description)
            .Map(dest => dest.SpuAttributes, src => src.SkuSummary.Spu.Attributes)
            .Map(dest => dest.SupplierId, src => src.SkuSummary.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.SkuSummary.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.SkuSummary.Supplier.Name)
            .Map(dest => dest.UnitCode, src => src.SkuSummary.Unit.Code)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse.Code)
            .Map(dest => dest.WarehouseName, src => src.Warehouse.Name);
    }
}
