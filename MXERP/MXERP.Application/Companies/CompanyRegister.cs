using Mapster;
using MXERP.Application.Companies.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.Companies;

namespace MXERP.Application.Companies;

/// <summary>
/// 公司查询映射: 把「公司左连接币种」的中间形状摊平成 <see cref="CompanyDto"/>
/// <para>币种缺失时 CurrencyCode 为空串, 与 Java 侧 CompanyQueryMapper.xml 一致。</para>
/// <para>联系人集合由 CompanySummary 中 Company 的 AutoInclude 自动带出, 这里直接投影并映射。</para>
/// </summary>
public sealed class CompanyRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<CompanySummary, CompanyDto>()
            .Map(dest => dest, src => src.Company)
            .Map(
                dest => dest.CurrencyCode,
                src => src.Currency == null ? string.Empty : src.Currency.Code
            );
    }
}
