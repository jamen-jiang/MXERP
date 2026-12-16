using Mapster;
using MXERP.Application.SpuStockActionLogs.Queries;
using MXERP.Application.Summarys;
using SpuStockActionLogSummary = MXERP.Application.Summarys.SpuStockActionLogSummary;

namespace MXERP.Application.SpuStockActionLogs;

/// <summary>
/// 产品出入库记录映射配置
/// </summary>
public sealed class SpuStockActionLogRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<SpuStockActionLogSummary, SpuStockActionLogDto>()
            .Map(dest => dest.ProductType, src => src.SpuStockActionLogView.ProductType)
            .Map(dest => dest.StockActionOrderType, src => src.SpuStockActionLogView.StockActionOrderType)
            .Map(dest => dest.StockActionOrderId, src => src.SpuStockActionLogView.StockActionOrderId)
            .Map(dest => dest.StockActionOrderNumber, src => src.SpuStockActionLogView.StockActionOrderNumber)
            .Map(dest => dest.RelationType, src => src.SpuStockActionLogView.RelationType)
            .Map(dest => dest.BusinessType, src => src.SpuStockActionLogView.BusinessType)
            .Map(dest => dest.StoreId, src => src.SpuStockActionLogView.StoreId)
            .Map(dest => dest.StoreCode, src => src.Store == null ? string.Empty : src.Store.Code)
            .Map(dest => dest.StoreName, src => src.Store == null ? string.Empty : src.Store.Name)
            .Map(dest => dest.CompanyId, src => src.SpuStockActionLogView.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.Company == null ? string.Empty : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? string.Empty : src.Company.Name)
            .Map(dest => dest.SpuId, src => src.SpuStockActionLogView.SpuId)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? string.Empty : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? string.Empty : src.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.Spu == null ? null : src.Spu.Description)
            .Map(dest => dest.SupplierId, src => src.Spu == null ? (long?)null : src.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.Supplier == null ? string.Empty : src.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.Supplier == null ? string.Empty : src.Supplier.Name)
            .Map(dest => dest.WarehouseId, src => src.SpuStockActionLogView.WarehouseId)
            .Map(dest => dest.WarehouseCode, src => src.Warehouse == null ? string.Empty : src.Warehouse.Code)
            .Map(dest => dest.WarehouseName, src => src.Warehouse == null ? string.Empty : src.Warehouse.Name)
            .Map(dest => dest.Qty, src => src.SpuStockActionLogView.Qty)
            .Map(dest => dest.Remark, src => src.SpuStockActionLogView.Remark)
            .Map(dest => dest.FinisherId, src => src.SpuStockActionLogView.FinisherId)
            .Map(dest => dest.Finisher, src => src.SpuStockActionLogView.Finisher)
            .Map(dest => dest.FinishedTime, src => src.SpuStockActionLogView.FinishedTime)
            .Map(dest => dest.SpuAttributes, src => src.Spu == null ? null : src.Spu.Attributes);
    }
}