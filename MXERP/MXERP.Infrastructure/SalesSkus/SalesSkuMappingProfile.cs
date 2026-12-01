using Mapster;
using MXERP.Application.SalesSkus.Queries;
using Snow.DependencyInjection;

namespace MXERP.Infrastructure.SalesSkus;

/// <summary>
/// 销售SKU映射配置
/// </summary>
public sealed class SalesSkuMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<SalesSkuJoinShape, SalesSkuDto>()
            .Map(dest => dest.Id, src => src.SalesSku.Id)
            .Map(dest => dest.ProductType, src => src.SalesSku.ProductType)
            .Map(dest => dest.CompanyId, src => src.SalesSku.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.Company == null ? string.Empty : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? string.Empty : src.Company.Name)
            .Map(dest => dest.SalesSpuId, src => src.SalesSku.SalesSpuId)
            .Map(dest => dest.SalesSpuCode, src => src.SalesSpu == null ? string.Empty : src.SalesSpu.Code)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu == null ? string.Empty : src.SalesSpu.Name)
            .Map(dest => dest.SalesSpuDescription, src => src.SalesSpu == null ? null : src.SalesSpu.Description)
            .Map(dest => dest.Opc, src => src.SalesSku.Opc)
            .Map(dest => dest.SalesSpuAttributes, src => src.SalesSpu == null ? null : src.SalesSpu.Attributes)
            .Map(dest => dest.KeyAttributes, src => src.SalesSku.KeyAttributes)
            .Map(dest => dest.OtherAttributes, src => src.SalesSku.OtherAttributes)
            .Map(dest => dest.CreatorId, src => src.SalesSku.CreatorId)
            .Map(dest => dest.Creator, src => src.SalesSku.Creator)
            .Map(dest => dest.CreationTime, src => src.SalesSku.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.SalesSku.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.SalesSku.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.SalesSku.LastModificationTime);
    }
}
