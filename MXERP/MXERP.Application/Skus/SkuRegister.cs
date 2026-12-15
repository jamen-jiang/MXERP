using Mapster;
using MXERP.Application.Common.Dtos;
using MXERP.Application.Skus.Queries;
using MXERP.Application.Views;
using MXERP.Domain.Common.ValueObjects;
using Snow.DependencyInjection;

namespace MXERP.Application.Skus;

/// <summary>
/// SKU 映射配置
/// </summary>
public sealed class SkuRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<SkuSummary, SkuDto>()
            .Map(dto => dto, domain => domain.Sku)
            .Map(dto => dto.SpuCode, domain => domain.Spu.Code)
            .Map(dto => dto.SpuName, domain => domain.Spu.Name)
            .Map(dto => dto.SpuDescription, domain => domain.Spu.Description)
            .Map(dto => dto.SupplierId, domain => domain.Supplier.Id)
            .Map(dto => dto.SupplierCode, domain => domain.Supplier.Code)
            .Map(dto => dto.SupplierName, domain => domain.Supplier.Name)
            .Map(dto => dto.BrandCode, domain => domain.SpuBrand.Code)
            .Map(dto => dto.BrandName, domain => domain.SpuBrand.Name)
            .Map(dto => dto.CurrencyCode, domain => domain.Currency.Code)
            .Map(dto => dto.CurrencyName, domain => domain.Currency.Name)
            .Map(dto => dto.UnitCode, domain => domain.Unit.Code)
            .Map(dto => dto.UnitName, domain => domain.Unit.Name)
            .Map(dto => dto.TaxRateCode, domain => domain.TaxRate.Code)
            .Map(dto => dto.TaxRateName, domain => domain.TaxRate.Name)
            .Map(
                dto => dto.PurchasePrice,
                domain => domain.Sku.PurchasePrice ?? domain.Spu.PurchasePrice
            )
            .Map(dto => dto.SpuAttributes, domain => domain.Spu.Attributes);

        config
            .ForType<SkuSummary, SkuRangeDto>()
            .Map(dest => dest.SkuId, src => src.Sku.Id)
            .Map(dest => dest.SpuId, src => src.Sku.SpuId)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? null : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? null : src.Spu.Name)
            .Map(dest => dest.SpecAttributes, src => src.Sku.SpecAttributes)
            .Map(dest => dest.OtherAttributes, src => src.Sku.OtherAttributes)
            .Map(dest => dest.SpuAttributes, src => src.Spu == null ? null : src.Spu.Attributes);

        config
            .ForType<SalesSpuSkuSummary, SkuRangeDto>()
            .Map(dest => dest.SalesSpuId, src => src.SalesSpu.Id)
            .Map(dest => dest.SalesSpuCode, src => src.SalesSpu.Code)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu.Name)
            .Map(dest => dest.SkuId, src => src.SkuSummary.Sku.Id)
            .Map(dest => dest.SpuId, src => src.SkuSummary.Sku.SpuId)
            .Map(
                dest => dest.SpuCode,
                src => src.SkuSummary.Spu == null ? null : src.SkuSummary.Spu.Code
            )
            .Map(
                dest => dest.SpuName,
                src => src.SkuSummary.Spu == null ? null : src.SkuSummary.Spu.Name
            )
            .Map(dest => dest.SpecAttributes, src => src.SkuSummary.Sku.SpecAttributes)
            .Map(dest => dest.OtherAttributes, src => src.SkuSummary.Sku.OtherAttributes)
            .Map(
                dest => dest.SpuAttributes,
                src => src.SkuSummary.Spu == null ? null : src.SkuSummary.Spu.Attributes
            );

        config
            .ForType<SkuInfoSummary, SkuInfoDto>()
            .Map(dto => dto.SpuCode, domain => domain.SkuSummary.Spu.Code)
            .Map(dto => dto.SpuName, domain => domain.SkuSummary.Spu.Name)
            .Map(dto => dto.SpuDescription, domain => domain.SkuSummary.Spu.Description)
            .Map(dto => dto.SupplierId, domain => domain.SkuSummary.Supplier.Id)
            .Map(dto => dto.SupplierCode, domain => domain.SkuSummary.Supplier.Code)
            .Map(dto => dto.SupplierName, domain => domain.SkuSummary.Supplier.Name)
            .Map(dto => dto.WarehouseId, domain => domain.Warehouse.Id)
            .Map(dto => dto.WarehouseCode, domain => domain.Warehouse.Code)
            .Map(dto => dto.WarehouseName, domain => domain.Warehouse.Name)
            //.Map(dto => dto.Unit, domain => domain.SkuSummary.Unit.Code)
            .Map(
                dto => dto.Price,
                domain => domain.SkuSummary.Sku.PurchasePrice ?? domain.SkuSummary.Spu.PurchasePrice
            )
            //.Map(dto => dto.TaxRate, domain => domain.SkuSummary.TaxRate.Rate)
            .Map(dto => dto.SpuAttributes, domain => domain.SkuSummary.Spu.Attributes)
            .Map(dto => dto.SpecAttributes, domain => domain.SkuSummary.Sku.SpecAttributes);

        config.ForType<SpecAttributeVO, SpecAttributesDto>();
    }
}
