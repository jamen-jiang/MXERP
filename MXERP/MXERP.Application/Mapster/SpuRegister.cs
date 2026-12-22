using Mapster;
using MXERP.Application.Spus;
using MXERP.Application.Spus.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.Mapster;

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
        config
            .ForType<SpuSummary, SpuDto>()
            .Map(dest => dest, src => src)
            .Map(dest => dest, src => src.Spu)
            .Map(dest => dest.SupplierCode, src => src.Supplier.Code)
            .Map(dest => dest.SupplierName, src => src.Supplier.Name)
            .Map(dest => dest.SupplierNumber, src => src.Supplier.Number)
            .Map(dest => dest.BrandCode, src => src.SpuBrand.Code)
            .Map(dest => dest.BrandName, src => src.SpuBrand.Name)
            .Map(dest => dest.CurrencyCode, src => src.Currency.Code)
            .Map(dest => dest.CurrencyName, src => src.Currency.Name)
            .Map(dest => dest.UnitCode, src => src.Unit.Code)
            .Map(dest => dest.UnitName, src => src.Unit.Name)
            .Map(dest => dest.TaxRateCode, src => src.TaxRate.Code)
            .Map(dest => dest.TaxRateName, src => src.TaxRate.Name)
            .Map(dest => dest.Companies, src => src.Companies);
    }
}
