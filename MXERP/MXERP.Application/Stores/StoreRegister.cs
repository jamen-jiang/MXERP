using Mapster;
using MXERP.Application.Stores.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.Stores;

/// <summary>
/// 门店查询映射: 把门店视图与联系人视图摊平成 <see cref="StoreDto"/> / <see cref="StoreContactDto"/>
/// <para>客户分组缺失时 CustomerGroupCode/CustomerGroupName 为空串, 与 Java 侧 StoreQueryMapper.xml 一致。</para>
/// </summary>
public sealed class StoreRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<StoreSummary, StoreDto>()
            .Map(dest => dest, src => src.Store)
            .Map(
                dest => dest.CustomerGroupCode,
                src => src.CustomerGroup == null ? string.Empty : src.CustomerGroup.Code
            )
            .Map(
                dest => dest.CustomerGroupName,
                src => src.CustomerGroup == null ? string.Empty : src.CustomerGroup.Name
            );

        config
            .ForType<StoreContactSummary, StoreContactDto>()
            .Map(dest => dest.Id, src => src.StoreContact.Id)
            .Map(
                dest => dest.CompanyCode,
                src => src.Company == null ? string.Empty : src.Company.Code
            )
            .Map(
                dest => dest.CompanyName,
                src => src.Company == null ? string.Empty : src.Company.Name
            );
    }
}
