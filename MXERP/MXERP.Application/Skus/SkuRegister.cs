using Mapster;
using MXERP.Application.Common.Dtos;
using MXERP.Application.Skus.Queries;
using MXERP.Application.Views;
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
        config.ForType<SkuSummary, SkuDto>()
            .Map(dest => dest.Id, src => src.Sku.Id)
            .Map(dest => dest.ProductType, src => src.Sku.ProductType)
            .Map(dest => dest.SupplierId, src => src.Spu == null ? 0L : src.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.Supplier == null ? string.Empty : src.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.Supplier == null ? string.Empty : src.Supplier.Name)
            .Map(dest => dest.BrandId, src => src.Spu == null ? (long?)null : src.Spu.BrandId)
            .Map(dest => dest.BrandCode, src => src.SpuBrand == null ? null : src.SpuBrand.Code)
            .Map(dest => dest.BrandName, src => src.SpuBrand == null ? null : src.SpuBrand.Name)
            .Map(dest => dest.SpuId, src => src.Sku.SpuId)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? string.Empty : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? string.Empty : src.Spu.Name)
            .Map(dest => dest.SpuDescription, src => src.Spu == null ? null : src.Spu.Description)
            .Map(dest => dest.Opc, src => src.Sku.Opc)
            .Map(dest => dest.PurchasePrice, src => src.Sku.PurchasePrice ?? (src.Spu == null ? (decimal?)null : src.Spu.PurchasePrice))
            .Map(dest => dest.CurrencyId, src => src.Sku.CurrencyId ?? (src.Spu == null ? (long?)null : src.Spu.CurrencyId))
            .Map(dest => dest.CurrencyCode, src => src.Currency == null ? null : src.Currency.Code)
            .Map(dest => dest.CurrencyName, src => src.Currency == null ? null : src.Currency.Name)
            .Map(dest => dest.UnitId, src => src.Sku.UnitId ?? (src.Spu == null ? (long?)null : src.Spu.UnitId))
            .Map(dest => dest.UnitCode, src => src.Unit == null ? null : src.Unit.Code)
            .Map(dest => dest.UnitName, src => src.Unit == null ? null : src.Unit.Name)
            .Map(dest => dest.TaxRateId, src => src.Sku.TaxRateId ?? (src.Spu == null ? (long?)null : src.Spu.TaxRateId))
            .Map(dest => dest.TaxRateCode, src => src.TaxRate == null ? null : src.TaxRate.Code)
            .Map(dest => dest.TaxRateName, src => src.TaxRate == null ? null : src.TaxRate.Name)
            .Map(dest => dest.Moq, src => src.Sku.Moq)
            .Map(dest => dest.IsDisabled, src => src.Sku.IsDisabled)
            .Map(dest => dest.SpuAttributes, src => src.Spu == null ? null : src.Spu.Attributes)
            .Map(dest => dest.SpecAttributes, src => SpecAttributesDto.From(src.Sku.SpecAttributes))
            .Map(dest => dest.OtherAttributes, src => src.Sku.OtherAttributes)
            .Map(dest => dest.CreatorId, src => src.Sku.CreatorId)
            .Map(dest => dest.Creator, src => src.Sku.Creator)
            .Map(dest => dest.CreationTime, src => src.Sku.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.Sku.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.Sku.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.Sku.LastModificationTime);

        config.ForType<SkuSummary, SkuRangeDto>()
            .Map(dest => dest.SkuId, src => src.Sku.Id)
            .Map(dest => dest.SpuId, src => src.Sku.SpuId)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? null : src.Spu.Code)
            .Map(dest => dest.SpuName, src => src.Spu == null ? null : src.Spu.Name)
            .Map(dest => dest.SpecAttributes, src => SpecAttributesDto.From(src.Sku.SpecAttributes))
            .Map(dest => dest.OtherAttributes, src => src.Sku.OtherAttributes)
            .Map(dest => dest.SpuAttributes, src => src.Spu == null ? null : src.Spu.Attributes);

        config.ForType<SalesSkuSummary, SkuRangeDto>()
            .Map(dest => dest.SalesSkuId, src => src.SalesSku.Id)
            .Map(dest => dest.SalesSpuId, src => src.SalesSku.SalesSpuId)
            .Map(dest => dest.SalesSpuCode, src => src.SalesSpuCode)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpuName)
            .Map(dest => dest.SpecAttributes, src => SpecAttributesDto.From(src.SalesSku.SpecAttributes))
            .Map(dest => dest.OtherAttributes, src => src.SalesSku.OtherAttributes)
            .Map(dest => dest.SpuAttributes, src => src.SalesSpuAttributes);
    }
}
