using Mapster;
using MXERP.Application.Summarys;
using MXERP.Application.Suppliers;
using MXERP.Application.Suppliers.Queries;

namespace MXERP.Application.Mapster;

/// <summary>
/// 供应商查询映射: 把供应商视图摊平成 <see cref="SupplierDto"/>
/// <para>税率缺失时 TaxRateCode/TaxRateName 为空串, 与 Java 侧 SupplierQueryMapper.xml 的表现一致。</para>
/// </summary>
public sealed class SupplierRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<SupplierSummary, SupplierDto>()
            .Map(dest => dest, src => src.Supplier)
            .Map(dest => dest.TaxRateCode, src => src.TaxRate.Code)
            .Map(dest => dest.TaxRateName, src => src.TaxRate.Name);
    }
}
