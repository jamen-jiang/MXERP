using Mapster;
using MXERP.Application.SalesSpus.Queries;

namespace MXERP.Infrastructure.SalesSpus;

/// <summary>
/// 销售产品映射配置: 联表投影 -> 响应
/// </summary>
public sealed class SalesSpuMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<SalesSpuJoinShape, SalesSpuDto>()
            .Map(dest => dest.Id, src => src.SalesSpu.Id)
            .Map(dest => dest.ProductType, src => src.SalesSpu.ProductType)
            .Map(dest => dest.CompanyId, src => src.SalesSpu.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.Company == null ? string.Empty : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? string.Empty : src.Company.Name)
            .Map(dest => dest.Code, src => src.SalesSpu.Code)
            .Map(dest => dest.Name, src => src.SalesSpu.Name)
            .Map(dest => dest.Description, src => src.SalesSpu.Description)
            .Map(dest => dest.BulkOrderPacketInfo, src => src.SalesSpu.BulkOrderPacketInfo)
            .Map(dest => dest.RetailOrderPacketInfo, src => src.SalesSpu.RetailOrderPacketInfo)
            .Map(dest => dest.Price, src => src.SalesSpu.Price)
            .Map(dest => dest.CurrencyCode, src => src.Currency == null ? string.Empty : src.Currency.Code)
            .Map(dest => dest.Attributes, src => src.SalesSpu.Attributes)
            .Map(dest => dest.SalesSpuAssignItems, src => new List<SalesSpuAssignItemDto>())
            .Map(dest => dest.SalesSpuWorkSteps, src => new List<SalesSpuWorkStepDto>())
            .Map(dest => dest.SalesSpuRoutings, src => new List<SalesSpuRoutingDto>())
            .Map(dest => dest.AttachmentIds, src => (List<long>?)null)
            .Map(dest => dest.MarkingAttachmentIds, src => (List<long>?)null)
            .Map(dest => dest.CreationTime, src => src.SalesSpu.CreationTime)
            .Map(dest => dest.CreatorId, src => src.SalesSpu.CreatorId)
            .Map(dest => dest.Creator, src => src.SalesSpu.Creator)
            .Map(dest => dest.LastModificationTime, src => src.SalesSpu.LastModificationTime)
            .Map(dest => dest.LastModifierId, src => src.SalesSpu.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.SalesSpu.LastModifier);
    }
}
