using Mapster;
using MXERP.Application.Suppliers.Queries;
using MXERP.Application.Views;
using Snow.ObjectMapping;

namespace MXERP.Application.Suppliers;

/// <summary>
/// 供应商查询映射: 把供应商视图摊平成 <see cref="SupplierDto"/>
/// <para>税率缺失时 TaxRateCode/TaxRateName 为空串, 与 Java 侧 SupplierQueryMapper.xml 的表现一致。</para>
/// </summary>
public sealed class SupplierMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<SupplierView, SupplierDto>()
            .Map(dest => dest.Id, src => src.Supplier.Id)
            .Map(dest => dest.Code, src => src.Supplier.Code)
            .Map(dest => dest.OldCode, src => src.Supplier.OldCode)
            .Map(dest => dest.Name, src => src.Supplier.Name)
            .Map(dest => dest.Number, src => src.Supplier.Number)
            .Map(dest => dest.ShortName, src => src.Supplier.ShortName)
            .Map(dest => dest.Address, src => src.Supplier.Address)
            .Map(dest => dest.Telephone, src => src.Supplier.Telephone)
            .Map(dest => dest.Fax, src => src.Supplier.Fax)
            .Map(dest => dest.Email, src => src.Supplier.Email)
            .Map(dest => dest.ContactPerson, src => src.Supplier.ContactPerson)
            .Map(dest => dest.TaxRateId, src => src.Supplier.TaxRateId)
            .Map(dest => dest.TaxRateCode, src => src.TaxRate == null ? string.Empty : src.TaxRate.Code)
            .Map(dest => dest.TaxRateName, src => src.TaxRate == null ? string.Empty : src.TaxRate.Name)
            .Map(dest => dest.PayMode, src => src.Supplier.PayMode)
            .Map(dest => dest.DeliveryMode, src => src.Supplier.DeliveryMode)
            .Map(dest => dest.Remark, src => src.Supplier.Remark)
            .Map(dest => dest.CreatorId, src => src.Supplier.CreatorId)
            .Map(dest => dest.Creator, src => src.Supplier.Creator)
            .Map(dest => dest.CreationTime, src => src.Supplier.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.Supplier.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.Supplier.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.Supplier.LastModificationTime);
    }
}
