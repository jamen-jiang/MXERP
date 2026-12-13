using Mapster;
using MXERP.Application.Spus.Queries;
using MXERP.Application.Views;
using Snow.ObjectMapping;

namespace MXERP.Application.Spus;

/// <summary>
/// 产品查询映射: 把 SpuSummary 摊平成 <see cref="SpuDto"/>
/// <para>关联缺失时的空值处理与 Java 侧 SpuQueryMapper.xml 一致: 字符串给空串, 可空字段给 null。</para>
/// <para>附件与公司集合不在这里映射: 查询服务取完主表后按产品Id批量回填。</para>
/// </summary>
public sealed class SpuRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<SpuSummary, SpuDto>()
            .Map(dest => dest.Id, src => src.Spu.Id)
            .Map(dest => dest.ProductType, src => src.Spu.ProductType)
            .Map(dest => dest.Group, src => src.Spu.Group)
            .Map(dest => dest.SupplierId, src => src.Spu.SupplierId)
            .Map(dest => dest.SupplierCode, src => src.Supplier == null ? string.Empty : src.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.Supplier == null ? string.Empty : src.Supplier.Name)
            .Map(dest => dest.SupplierNumber, src => src.Supplier == null ? null : src.Supplier.Number)
            .Map(dest => dest.BrandId, src => src.Spu.BrandId)
            .Map(dest => dest.BrandCode, src => src.SpuBrand == null ? null : src.SpuBrand.Code)
            .Map(dest => dest.BrandName, src => src.SpuBrand == null ? null : src.SpuBrand.Name)
            .Map(dest => dest.Code, src => src.Spu.Code)
            .Map(dest => dest.Name, src => src.Spu.Name)
            .Map(dest => dest.Description, src => src.Spu.Description)
            .Map(dest => dest.PurchasePrice, src => src.Spu.PurchasePrice)
            .Map(dest => dest.CurrencyId, src => src.Spu.CurrencyId)
            .Map(dest => dest.CurrencyCode, src => src.Currency == null ? string.Empty : src.Currency.Code)
            .Map(dest => dest.CurrencyName, src => src.Currency == null ? string.Empty : src.Currency.Name)
            .Map(dest => dest.UnitId, src => src.Spu.UnitId)
            .Map(dest => dest.UnitCode, src => src.Unit == null ? string.Empty : src.Unit.Code)
            .Map(dest => dest.UnitName, src => src.Unit == null ? string.Empty : src.Unit.Name)
            .Map(dest => dest.TaxRateId, src => src.Spu.TaxRateId)
            .Map(dest => dest.TaxRateCode, src => src.TaxRate == null ? null : src.TaxRate.Code)
            .Map(dest => dest.TaxRateName, src => src.TaxRate == null ? null : src.TaxRate.Name)
            .Map(dest => dest.Moq, src => src.Spu.Moq)
            .Map(dest => dest.IsDisabled, src => src.Spu.IsDisabled)
            .Map(dest => dest.Remark, src => src.Spu.Remark)
            .Map(dest => dest.Attributes, src => src.Spu.Attributes)
            .Map(dest => dest.CreatorId, src => src.Spu.CreatorId)
            .Map(dest => dest.Creator, src => src.Spu.Creator)
            .Map(dest => dest.CreationTime, src => src.Spu.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.Spu.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.Spu.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.Spu.LastModificationTime)
            .Ignore(dest => dest.AttachmentIds)
            .Ignore(dest => dest.Companies);
    }
}
