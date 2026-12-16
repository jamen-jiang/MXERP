using Mapster;
using MXERP.Application.Common.Dtos;
using MXERP.Application.SalesSkus.Queries;
using MXERP.Application.Summarys;
using Snow.DependencyInjection;

namespace MXERP.Application.SalesSkus;

/// <summary>
/// 销售SKU映射配置
/// </summary>
public sealed class SalesSkuRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<SalesSkuSummary, SalesSkuDto>()
            .Map(dest => dest.Id, src => src.SalesSku.Id)
            .Map(dest => dest.ProductType, src => src.SalesSku.ProductType)
            .Map(dest => dest.CompanyId, src => src.SalesSku.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.CompanyCode ?? string.Empty)
            .Map(dest => dest.CompanyName, src => src.CompanyName ?? string.Empty)
            .Map(dest => dest.SalesSpuId, src => src.SalesSku.SalesSpuId)
            .Map(dest => dest.SalesSpuCode, src => src.SalesSpuCode ?? string.Empty)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpuName ?? string.Empty)
            .Map(dest => dest.SalesSpuDescription, src => src.SalesSpuDescription)
            .Map(dest => dest.Opc, src => src.SalesSku.Opc)
            .Map(dest => dest.SalesSpuAttributes, src => src.SalesSpuAttributes)
            .Map(dest => dest.SpecAttributes, src => SpecAttributesDto.From(src.SalesSku.SpecAttributes))
            .Map(dest => dest.OtherAttributes, src => src.SalesSku.OtherAttributes)
            .Map(dest => dest.CreatorId, src => src.SalesSku.CreatorId)
            .Map(dest => dest.Creator, src => src.SalesSku.Creator)
            .Map(dest => dest.CreationTime, src => src.SalesSku.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.SalesSku.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.SalesSku.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.SalesSku.LastModificationTime);
    }
}
