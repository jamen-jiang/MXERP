using Mapster;
using MXERP.Application.Common.Dtos;
using MXERP.Application.StockActionLogs;
using MXERP.Application.StockActionLogs.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.Mapster;

/// <summary>
/// 出入库记录映射配置
/// </summary>
public sealed class StockActionLogRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<StockActionLogSummary, StockActionLogDto>()
            .Map(dest => dest, src => src.StockActionLogView)
            .Map(dest => dest.StoreCode, src => src.Store.Code)
            .Map(dest => dest.StoreName, src => src.Store.Name)
            .Map(dest => dest.CustomerGroupCode, src => src.CustomerGroup.Code)
            .Map(dest => dest.CustomerGroupName, src => src.CustomerGroup.Name)
            .Map(dest => dest.SpuCode, src => src.SkuSummary.Spu.Code)
            .Map(dest => dest.SpuName, src => src.SkuSummary.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.SkuSummary.Spu.Description)
            .Map(dest => dest.SupplierId, src => src.SkuSummary.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.SkuSummary.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.SkuSummary.Supplier.Name)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse.Code)
            .Map(dest => dest.WarehouseName, src => src.Warehouse.Name)
            .Map(dest => dest.SpuAttributes, src => src.SkuSummary.Spu.Attributes)
            .Map(dest => dest.OtherAttributes, src => src.SkuSummary.Sku.OtherAttributes);
    }
}
