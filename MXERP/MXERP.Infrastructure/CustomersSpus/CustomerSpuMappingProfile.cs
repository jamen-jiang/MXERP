using Mapster;
using MXERP.Application.CustomersSpus.Queries;
using Snow.ObjectMapping;

namespace MXERP.Infrastructure.CustomersSpus;

/// <summary>
/// 客人产品查询映射: 把「客人产品左连接销售产品/公司/品牌」的中间形状摊平成 <see cref="CustomerSpuDto"/>
/// <para>左连接缺失时按 Java 侧投影到 String 的默认值取空串; AttachmentIds 由查询服务回填。</para>
/// </summary>
public sealed class CustomerSpuMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<CustomerSpuJoinShape, CustomerSpuDto>()
            .Map(dest => dest.Id, src => src.CustomerSpu.Id)
            .Map(dest => dest.ProductType, src => src.CustomerSpu.ProductType)
            .Map(dest => dest.Code, src => src.CustomerSpu.Code)
            .Map(dest => dest.Name, src => src.CustomerSpu.Name)
            .Map(dest => dest.BagNumber, src => src.CustomerSpu.BagNumber)
            .Map(dest => dest.CompanyId, src => src.SalesSpu == null ? (long?)null : src.SalesSpu.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.Company == null ? string.Empty : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? string.Empty : src.Company.Name)
            .Map(dest => dest.SalesSpuId, src => src.CustomerSpu.SalesSpuId)
            .Map(dest => dest.SalesSpuCode, src => src.SalesSpu == null ? string.Empty : src.SalesSpu.Code)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu == null ? string.Empty : src.SalesSpu.Name)
            .Map(dest => dest.BrandId, src => src.CustomerSpu.BrandId)
            .Map(dest => dest.BrandCode, src => src.Brand == null ? null : src.Brand.Code)
            .Map(dest => dest.BrandName, src => src.Brand == null ? null : src.Brand.Name)
            .Map(dest => dest.AttachmentIds, src => (List<long>?)null)
            .Map(dest => dest.CreatorId, src => src.CustomerSpu.CreatorId)
            .Map(dest => dest.Creator, src => src.CustomerSpu.Creator)
            .Map(dest => dest.CreationTime, src => src.CustomerSpu.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.CustomerSpu.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.CustomerSpu.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.CustomerSpu.LastModificationTime);
    }
}
