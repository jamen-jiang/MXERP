using Mapster;
using MXERP.Application.CustomersSpus;
using MXERP.Application.CustomersSpus.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.Mapster;

/// <summary>
/// 客人产品查询映射: 把 <see cref="CustomerSpuSummary"/> 摊平成 <see cref="CustomerSpuDto"/>
/// <para>对应 Java 侧 CustomerSpuQueryMapper.xml 的列投影; 左连接缺失时按 Java 侧投影到 String 的默认值取空串。</para>
/// <para>AttachmentIds 由视图内的相关子查询直接带出。</para>
/// </summary>
public sealed class CustomerSpuRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<CustomerSpuSummary, CustomerSpuDto>()
            .Map(dest => dest, src => src)
            .Map(dest => dest, src => src.CustomerSpu)
            .Map(dest => dest.CustomerGroupId, src => src.SalesSpu.CustomerGroupId)
            .Map(dest => dest.CustomerGroupCode, src => src.CustomerGroup.Code)
            .Map(dest => dest.CustomerGroupName, src => src.CustomerGroup.Name)
            .Map(dest => dest.SalesSpuCode, src => src.SalesSpu.Code)
            .Map(dest => dest.SalesSpuName, src => src.SalesSpu.Name)
            .Map(dest => dest.BrandCode, src => src.Brand.Code)
            .Map(dest => dest.BrandName, src => src.Brand.Name);
    }
}
