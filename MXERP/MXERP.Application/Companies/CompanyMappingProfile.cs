using Mapster;
using MXERP.Application.Companies.Queries;
using MXERP.Application.Views;
using MXERP.Domain.Companies;
using Snow.ObjectMapping;

namespace MXERP.Application.Companies;

/// <summary>
/// 公司查询映射: 把「公司左连接币种」的中间形状摊平成 <see cref="CompanyDto"/>
/// <para>币种缺失时 CurrencyCode 为空串, 与 Java 侧 CompanyQueryMapper.xml 一致。</para>
/// <para>联系人集合由 CompanyView 中 Company 的 AutoInclude 自动带出, 这里直接投影并映射。</para>
/// </summary>
public sealed class CompanyMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<CompanyView, CompanyDto>()
            .Map(dest => dest.Id, src => src.Company.Id)
            .Map(dest => dest.Region, src => src.Company.Region)
            .Map(dest => dest.Group, src => src.Company.Group)
            .Map(dest => dest.Code, src => src.Company.Code)
            .Map(dest => dest.Name, src => src.Company.Name)
            .Map(dest => dest.ShortName, src => src.Company.ShortName)
            .Map(dest => dest.NumberCode, src => src.Company.NumberCode)
            .Map(dest => dest.Telephone, src => src.Company.Telephone)
            .Map(dest => dest.Fax, src => src.Company.Fax)
            .Map(dest => dest.Email, src => src.Company.Email)
            .Map(dest => dest.AreaCode, src => src.Company.AreaCode)
            .Map(dest => dest.PostCode, src => src.Company.PostCode)
            .Map(dest => dest.CurrencyId, src => src.Company.CurrencyId)
            .Map(dest => dest.CurrencyCode, src => src.Currency == null ? string.Empty : src.Currency.Code)
            .Map(dest => dest.Address, src => src.Company.Address)
            .Map(dest => dest.BillingAddress, src => src.Company.BillingAddress)
            .Map(dest => dest.Sort, src => src.Company.Sort)
            .Map(dest => dest.Remark, src => src.Company.Remark)
            .Map(dest => dest.CreatorId, src => src.Company.CreatorId)
            .Map(dest => dest.Creator, src => src.Company.Creator)
            .Map(dest => dest.CreationTime, src => src.Company.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.Company.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.Company.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.Company.LastModificationTime)
            .Map(dest => dest.CompanyContacts, src => src.Company.CompanyContacts.OrderBy(x => x.Id));

        config.ForType<CompanyContact, CompanyContactDto>()
            .Map(dest => dest.Id, src => src.Id)
            .Map(dest => dest.CompanyId, src => src.CompanyId)
            .Map(dest => dest.Name, src => src.Name)
            .Map(dest => dest.Telephone, src => src.Telephone)
            .Map(dest => dest.Area, src => src.Area)
            .Map(dest => dest.Address, src => src.Address);
    }
}
