using Mapster;
using MXERP.Application.Common.Dtos;
using MXERP.Application.StockActionLogs.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.StockActionLogs;

/// <summary>
/// 出入库记录映射配置
/// </summary>
public sealed class StockActionLogRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<StockActionLogSummary, StockActionLogDto>()
            .Map(dest => dest.DegreesType, src => src.StockActionLogView.DegreesType)
            .Map(dest => dest.ProductType, src => src.StockActionLogView.ProductType)
            .Map(dest => dest.StockActionOrderType, src => src.StockActionLogView.StockActionOrderType)
            .Map(dest => dest.StockActionOrderId, src => src.StockActionLogView.StockActionOrderId)
            .Map(dest => dest.StockActionOrderNumber, src => src.StockActionLogView.StockActionOrderNumber)
            .Map(dest => dest.RelationType, src => src.StockActionLogView.RelationType)
            .Map(dest => dest.BusinessType, src => src.StockActionLogView.BusinessType)
            .Map(dest => dest.StoreId, src => src.StockActionLogView.StoreId)
            .Map(dest => dest.StoreCode, src => src.Store == null ? string.Empty : src.Store.Code)
            .Map(dest => dest.StoreName, src => src.Store == null ? string.Empty : src.Store.Name)
            .Map(dest => dest.CompanyId, src => src.StockActionLogView.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.Company == null ? string.Empty : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? string.Empty : src.Company.Name)
            .Map(dest => dest.SpuId, src => src.StockActionLogView.SpuId)
            .Map(dest => dest.SpuCode, src => src.SkuSummary == null || src.SkuSummary.Spu == null ? null : src.SkuSummary.Spu.Code)
            .Map(dest => dest.SpuName, src => src.SkuSummary == null || src.SkuSummary.Spu == null ? null : src.SkuSummary.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.SkuSummary == null || src.SkuSummary.Spu == null ? null : src.SkuSummary.Spu.Description)
            .Map(dest => dest.SupplierId, src => src.SkuSummary == null || src.SkuSummary.Spu == null ? (long?)null : src.SkuSummary.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.SkuSummary == null || src.SkuSummary.Supplier == null ? null : src.SkuSummary.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.SkuSummary == null || src.SkuSummary.Supplier == null ? null : src.SkuSummary.Supplier.Name)
            .Map(dest => dest.SkuId, src => src.StockActionLogView.SkuId)
            .Map(dest => dest.WarehouseId, src => src.StockActionLogView.WarehouseId)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse == null ? null : src.Warehouse.Code)
            .Map(dest => dest.WarehouseName, src => src.Warehouse == null ? null : src.Warehouse.Name)
            .Map(dest => dest.Qty, src => src.StockActionLogView.Qty)
            .Map(dest => dest.SpuAttributes, src => src.SkuSummary == null || src.SkuSummary.Spu == null ? null : src.SkuSummary.Spu.Attributes)
            .Map(dest => dest.SpecAttributes, src => src.SkuSummary == null || src.SkuSummary.Sku == null ? null : SpecAttributesDto.From(src.SkuSummary.Sku.SpecAttributes))
            .Map(dest => dest.OtherAttributes, src => src.SkuSummary == null || src.SkuSummary.Sku == null ? null : src.SkuSummary.Sku.OtherAttributes)
            .Map(dest => dest.Remark, src => src.StockActionLogView.Remark)
            .Map(dest => dest.FinisherId, src => src.StockActionLogView.FinisherId)
            .Map(dest => dest.Finisher, src => src.StockActionLogView.Finisher)
            .Map(dest => dest.FinishedTime, src => src.StockActionLogView.FinishedTime);
    }
}