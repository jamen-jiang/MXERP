using Mapster;
using MXERP.Application.CustomerGroups.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.CustomerGroups;

namespace MXERP.Application.Mapster;

/// <summary>
/// 客户分组查询映射: 把「客户分组左连接币种」的中间形状摊平成 <see cref="CustomerGroupDto"/>
/// <para>币种缺失时 CurrencyCode 为空串。</para>
/// </summary>
public sealed class CustomerGroupRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<CustomerGroupSummary, CustomerGroupDto>()
            .Map(dest => dest, src => src.CustomerGroup)
            .Map(dest => dest.CurrencyCode, src => src.Currency.Code);
    }
}
