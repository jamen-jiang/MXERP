using Mapster;
using MXERP.Application.Stores.Queries;
using MXERP.Application.Views;
using Snow.ObjectMapping;

namespace MXERP.Application.Stores;

/// <summary>
/// 门店查询映射: 把门店视图与联系人视图摊平成 <see cref="StoreDto"/> / <see cref="StoreContactDto"/>
/// <para>公司缺失时 CompanyCode/CompanyName 为空串, 与 Java 侧 StoreQueryMapper.xml 一致。</para>
/// </summary>
public sealed class StoreMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<StoreView, StoreDto>()
            .Map(dest => dest.Id, src => src.Store.Id)
            .Map(dest => dest.CompanyId, src => src.Store.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.Company == null ? string.Empty : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? string.Empty : src.Company.Name)
            .Map(dest => dest.Code, src => src.Store.Code)
            .Map(dest => dest.Name, src => src.Store.Name)
            .Map(dest => dest.ShortName, src => src.Store.ShortName)
            .Map(dest => dest.Number, src => src.Store.Number)
            .Map(dest => dest.InvoiceTitle, src => src.Store.InvoiceTitle)
            .Map(dest => dest.Telephone, src => src.Store.Telephone)
            .Map(dest => dest.Fax, src => src.Store.Fax)
            .Map(dest => dest.Email, src => src.Store.Email)
            .Map(dest => dest.CityCode, src => src.Store.CityCode)
            .Map(dest => dest.CityName, src => src.Store.CityName)
            .Map(dest => dest.AreaCode, src => src.Store.AreaCode)
            .Map(dest => dest.PostCode, src => src.Store.PostCode)
            .Map(dest => dest.LogisticsCode, src => src.Store.LogisticsCode)
            .Map(dest => dest.LogisticsName, src => src.Store.LogisticsName)
            .Map(dest => dest.Signer, src => src.Store.Signer)
            .Map(dest => dest.ConvertCode, src => src.Store.ConvertCode)
            .Map(dest => dest.Address, src => src.Store.Address)
            .Map(dest => dest.BillingAddress, src => src.Store.BillingAddress)
            .Map(dest => dest.CreatorId, src => src.Store.CreatorId)
            .Map(dest => dest.Creator, src => src.Store.Creator)
            .Map(dest => dest.CreationTime, src => src.Store.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.Store.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.Store.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.Store.LastModificationTime)
            .Ignore(dest => dest.StoreContacts);

        config.ForType<StoreContactView, StoreContactDto>()
            .Map(dest => dest.Id, src => src.StoreContact.Id)
            .Map(dest => dest.StoreId, src => src.StoreContact.StoreId)
            .Map(dest => dest.Name, src => src.StoreContact.Name)
            .Map(dest => dest.CompanyId, src => src.StoreContact.CompanyId)
            .Map(dest => dest.CompanyCode, src => src.Company == null ? string.Empty : src.Company.Code)
            .Map(dest => dest.CompanyName, src => src.Company == null ? string.Empty : src.Company.Name)
            .Map(dest => dest.Telephone, src => src.StoreContact.Telephone)
            .Map(dest => dest.Area, src => src.StoreContact.Area)
            .Map(dest => dest.Address, src => src.StoreContact.Address);
    }
}
