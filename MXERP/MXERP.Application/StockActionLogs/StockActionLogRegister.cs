using Mapster;
using MXERP.Application.Common.Contracts;
using MXERP.Application.StockActionLogs.Queries;
using MXERP.Application.Views;
using StockActionLogView = MXERP.Application.Views.StockActionLogView;

namespace MXERP.Application.StockActionLogs;

/// <summary>
/// 出入库记录映射配置
/// </summary>
public sealed class StockActionLogRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<StockActionLogView, StockActionLogDto>()
            .Map(dest => dest.DegreesType, src => src.DegreesType)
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
            .Map(dest => dest.SpuCode, src => src.SkuView == null || src.SkuView.Spu == null ? null : src.SkuView.Spu.Code)
            .Map(dest => dest.SpuName, src => src.SkuView == null || src.SkuView.Spu == null ? null : src.SkuView.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.SkuView == null || src.SkuView.Spu == null ? null : src.SkuView.Spu.Description)
            .Map(dest => dest.SupplierId, src => src.SkuView == null || src.SkuView.Spu == null ? (long?)null : src.SkuView.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.SkuView == null || src.SkuView.Supplier == null ? null : src.SkuView.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.SkuView == null || src.SkuView.Supplier == null ? null : src.SkuView.Supplier.Name)
            .Map(dest => dest.SkuId, src => (long?)src.SkuId)
            .Map(dest => dest.WarehouseId, src => (long?)src.WarehouseId)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse == null ? null : src.Warehouse.Code)
            .Map(dest => dest.WarehouseName, src => src.Warehouse == null ? null : src.Warehouse.Name)
            .Map(dest => dest.Qty, src => src.Qty)
            .Map(dest => dest.SpuAttributes, src => src.SkuView == null || src.SkuView.Spu == null ? null : src.SkuView.Spu.Attributes)
            .Map(dest => dest.SpecAttributes, src => src.SkuView == null || src.SkuView.Sku == null ? null : SpecAttributesDto.From(src.SkuView.Sku.SpecAttributes))
            .Map(dest => dest.OtherAttributes, src => src.SkuView == null || src.SkuView.Sku == null ? null : src.SkuView.Sku.OtherAttributes)
            .Map(dest => dest.Remark, src => src.Remark)
            .Map(dest => dest.FinisherId, src => src.FinishedBy)
            .Map(dest => dest.Finisher, src => src.FinishedByName)
            .Map(dest => dest.FinishedTime, src => src.FinishedOn);
    }
}