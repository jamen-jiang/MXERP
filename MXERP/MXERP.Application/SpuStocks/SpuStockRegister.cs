using Mapster;
using MXERP.Application.SpuStocks.Queries;
using MXERP.Application.Summarys;
using Snow.DependencyInjection;

namespace MXERP.Application.SpuStocks;

/// <summary>
/// 产品库存映射配置
/// </summary>
public sealed class SpuStockRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<SpuStockSummary, SpuStockDto>()
            .Map(dest => dest, src => src.SpuStockView)
            .Map(
                dest => dest.SpuCode,
                src =>
                    src.SpuSummary == null || src.SpuSummary.Spu == null
                        ? string.Empty
                        : src.SpuSummary.Spu.Code
            )
            .Map(
                dest => dest.SpuName,
                src =>
                    src.SpuSummary == null || src.SpuSummary.Spu == null
                        ? string.Empty
                        : src.SpuSummary.Spu.Name
            )
            .Map(
                dest => dest.SpuDescription,
                src =>
                    src.SpuSummary == null || src.SpuSummary.Spu == null
                        ? null
                        : src.SpuSummary.Spu.Description
            )
            .Map(
                dest => dest.SupplierId,
                src =>
                    src.SpuSummary == null || src.SpuSummary.Spu == null
                        ? 0
                        : src.SpuSummary.Spu.SupplierId
            )
            .Map(
                dest => dest.SupplierCode,
                src =>
                    src.SpuSummary == null || src.SpuSummary.Supplier == null
                        ? string.Empty
                        : src.SpuSummary.Supplier.Code
            )
            .Map(
                dest => dest.SupplierName,
                src =>
                    src.SpuSummary == null || src.SpuSummary.Supplier == null
                        ? string.Empty
                        : src.SpuSummary.Supplier.Name
            )
            .Map(
                dest => dest.UnitCode,
                src =>
                    src.SpuSummary == null || src.SpuSummary.Unit == null
                        ? string.Empty
                        : src.SpuSummary.Unit.Code
            )
            .Map(
                dest => dest.WarehouseCode,
                src => src.Warehouse == null ? string.Empty : src.Warehouse.Code
            )
            .Map(
                dest => dest.WarehouseName,
                src => src.Warehouse == null ? string.Empty : src.Warehouse.Name
            )
            .Map(
                dest => dest.SpuAttributes,
                src =>
                    src.SpuSummary == null || src.SpuSummary.Spu == null
                        ? null
                        : src.SpuSummary.Spu.Attributes
            );
    }
}
