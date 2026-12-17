using Mapster;
using MXERP.Application.Stocks.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.Stocks;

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
            .Map(dest => dest.Id, src => src.Stock.Id)
            .Map(dest => dest.ProductType, src => src.Stock.ProductType)
            .Map(dest => dest.SkuId, src => src.Stock.SkuId)
            .Map(dest => dest.SpuId, src => src.Stock.SpuId)
            .Map(dest => dest.WarehouseId, src => src.Stock.WarehouseId)
            .Map(dest => dest.Qty, src => src.Stock.Qty)
            .Map(dest => dest.FreezeQty, src => src.Stock.FreezeQty)
            .Map(dest => dest.UpperLimitQty, src => src.Stock.UpperLimitQty)
            .Map(dest => dest.LowerLimitQty, src => src.Stock.LowerLimitQty)
            .Map(dest => dest.SpecAttributes, src => src.Stock.SpecAttributes)
            .Map(dest => dest.SpuCode, src => src.SpuCode)
            .Map(
                dest => dest.SpuName,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Spu == null
                        ? null
                        : src.SkuSummary.Spu.Name
            )
            .Map(
                dest => dest.SpuDescription,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Spu == null
                        ? null
                        : src.SkuSummary.Spu.Description
            )
            .Map(
                dest => dest.SpuAttributes,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Spu == null
                        ? null
                        : src.SkuSummary.Spu.Attributes
            )
            .Map(
                dest => dest.SupplierId,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Spu == null
                        ? (long?)null
                        : src.SkuSummary.Spu.SupplierId
            )
            .Map(
                dest => dest.SupplierCode,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Supplier == null
                        ? null
                        : src.SkuSummary.Supplier.Code
            )
            .Map(
                dest => dest.SupplierName,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Supplier == null
                        ? null
                        : src.SkuSummary.Supplier.Name
            )
            .Map(
                dest => dest.UnitCode,
                src =>
                    src.SkuSummary == null || src.SkuSummary.Unit == null
                        ? null
                        : src.SkuSummary.Unit.Code
            )
            .Map(dest => dest.WarehouseCode, src => src.WarehouseCode)
            .Map(
                dest => dest.WarehouseName,
                src => src.Warehouse == null ? null : src.Warehouse.Name
            )
            .Map(dest => dest.CreatorId, src => src.Stock.CreatorId ?? 0)
            .Map(dest => dest.Creator, src => src.Stock.Creator)
            .Map(dest => dest.CreationTime, src => src.Stock.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.Stock.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.Stock.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.Stock.LastModificationTime)
            .Ignore(dest => dest.ActualQty);
    }
}
