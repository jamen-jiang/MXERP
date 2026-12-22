using Mapster;
using MXERP.Application.SpuStockActionLogs;
using MXERP.Application.SpuStockActionLogs.Queries;
using MXERP.Application.Summarys;
using SpuStockActionLogSummary = MXERP.Application.Summarys.SpuStockActionLogSummary;

namespace MXERP.Application.Mapster;

/// <summary>
/// 产品出入库记录映射配置
/// </summary>
public sealed class SpuStockActionLogRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<SpuStockActionLogSummary, SpuStockActionLogDto>()
            .Map(dest => dest, src => src)
            .Map(dest => dest, src => src.SpuStockActionLogView)
            .Map(dest => dest.StoreCode, src => src.Store.Code)
            .Map(dest => dest.StoreName, src => src.Store.Name)
            .Map(dest => dest.CustomerGroupCode, src => src.CustomerGroup.Code)
            .Map(dest => dest.CustomerGroupName, src => src.CustomerGroup.Name)
            .Map(dest => dest.SpuCode, src => src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.Spu.Description)
            .Map(dest => dest.SupplierId, src => src.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.Supplier.Name)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse.Code)
            .Map(dest => dest.WarehouseName, src => src.Warehouse.Name)
            .Map(dest => dest.SpuAttributes, src => src.Spu.Attributes);
    }
}
