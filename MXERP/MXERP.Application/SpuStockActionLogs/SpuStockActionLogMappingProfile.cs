using Mapster;
using MXERP.Application.SpuStockActionLogs.Queries;
using MXERP.Application.Views;
using SpuStockActionLogView = MXERP.Application.Views.SpuStockActionLogView;

namespace MXERP.Application.SpuStockActionLogs;

/// <summary>
/// 产品出入库记录映射配置
/// </summary>
public sealed class SpuStockActionLogMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<SpuStockActionLogView, SpuStockActionLogDto>()
            .Map(dest => dest.ProductType, src => src.ProductType)
            .Map(dest => dest.StockActionOrderType, src => src.StockActionOrderType)
            .Map(dest => dest.StockActionOrderId, src => src.StockActionOrderId)
            .Map(dest => dest.StockActionOrderNumber, src => src.StockActionOrderNumber)
            .Map(dest => dest.RelationType, src => src.RelationType)
            .Map(dest => dest.BusinessType, src => src.BusinessType)
            .Map(dest => dest.StoreId, src => src.StoreId)
            .Map(dest => dest.StoreCode, src => src.Store == null ? string.Empty : src.Store.Code)
            .Map(dest => dest.StoreName, src => src.Store == null ? string.Empty : src.Store.Name)
            .Map(dest => dest.CompanyId, src => src.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.Company == null ? string.Empty : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? string.Empty : src.Company.Name)
            .Map(dest => dest.SpuId, src => (long?)src.SpuId)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? string.Empty : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? string.Empty : src.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.Spu == null ? null : src.Spu.Description)
            .Map(dest => dest.SupplierId, src => src.Spu == null ? (long?)null : src.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.Supplier == null ? string.Empty : src.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.Supplier == null ? string.Empty : src.Supplier.Name)
            .Map(dest => dest.WarehouseId, src => (long?)src.WarehouseId)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse == null ? string.Empty : src.Warehouse.Code)
            .Map(dest => dest.WarehouseName, src => src.Warehouse == null ? string.Empty : src.Warehouse.Name)
            .Map(dest => dest.Qty, src => src.Qty)
            .Map(dest => dest.Remark, src => src.Remark)
            .Map(dest => dest.FinisherId, src => src.FinishedBy)
            .Map(dest => dest.Finisher, src => src.FinishedByName)
            .Map(dest => dest.FinishedTime, src => src.FinishedOn)
            .Map(dest => dest.SpuAttributes, src => src.Spu == null ? null : src.Spu.Attributes);
    }
}