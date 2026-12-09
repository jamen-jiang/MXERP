using Mapster;
using MXERP.Application.CustomersSpus.Queries;
using MXERP.Application.Views;
using Snow.ObjectMapping;

namespace MXERP.Application.CustomersSpus;

/// <summary>
/// 客人产品查询映射: 把 <see cref="CustomerSpuView"/> 摊平成 <see cref="CustomerSpuDto"/>
/// <para>对应 Java 侧 CustomerSpuQueryMapper.xml 的列投影; 左连接缺失时按 Java 侧投影到 String 的默认值取空串。</para>
/// <para>AttachmentIds 由视图内的相关子查询直接带出。</para>
/// </summary>
public sealed class CustomerSpuMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<CustomerSpuView, CustomerSpuDto>()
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
            .Map(dest => dest.AttachmentIds, src => src.AttachmentIds == null ? null : src.AttachmentIds.ToList())
            .Map(dest => dest.CreatorId, src => src.CustomerSpu.CreatorId)
            .Map(dest => dest.Creator, src => src.CustomerSpu.Creator)
            .Map(dest => dest.CreationTime, src => src.CustomerSpu.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.CustomerSpu.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.CustomerSpu.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.CustomerSpu.LastModificationTime);
    }
}
