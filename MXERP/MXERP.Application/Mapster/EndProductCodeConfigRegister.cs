using Mapster;
using MXERP.Application.EndProductCodeConfigs;
using MXERP.Application.EndProductCodeConfigs.Queries;
using MXERP.Application.Summarys;

namespace MXERP.Application.Mapster;

/// <summary>
/// 成品代码配置查询映射: 把 <see cref="EndProductCodeConfigSummary"/> 摊平成 <see cref="EndProductCodeConfigDto"/>
/// <para>产品缺失时产品代码为空串(与 Java 侧 LEFT JOIN 后投影到 String 默认值一致); 表里没有 Remark 列, 恒为 null。</para>
/// </summary>
public sealed class EndProductCodeConfigRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config
            .ForType<EndProductCodeConfigSummary, EndProductCodeConfigDto>()
            .Map(dest => dest, src => src.EndProductCodeConfig)
            .Map(dest => dest.SpuCode, src => src.Spu.Code);
    }
}
