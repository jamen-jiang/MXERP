using Mapster;
using MXERP.Application.EndProductCodeConfigs.Queries;
using MXERP.Application.Views;
using Snow.ObjectMapping;

namespace MXERP.Application.EndProductCodeConfigs;

/// <summary>
/// 成品代码配置查询映射: 把 <see cref="EndProductCodeConfigView"/> 摊平成 <see cref="EndProductCodeConfigDto"/>
/// <para>产品缺失时产品代码为空串(与 Java 侧 LEFT JOIN 后投影到 String 默认值一致); 表里没有 Remark 列, 恒为 null。</para>
/// </summary>
public sealed class EndProductCodeConfigMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<EndProductCodeConfigView, EndProductCodeConfigDto>()
            .Map(dest => dest.Id, src => src.EndProductCodeConfig.Id)
            .Map(dest => dest.Category, src => src.EndProductCodeConfig.Category)
            .Map(dest => dest.SpuId, src => src.EndProductCodeConfig.SpuId)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? string.Empty : src.Spu.Code)
            .Map(dest => dest.DegreesType, src => src.EndProductCodeConfig.DegreesType)
            .Map(dest => dest.Sort, src => src.EndProductCodeConfig.Sort)
            .Map(dest => dest.Remark, src => (string?)null)
            .Map(dest => dest.CreatorId, src => src.EndProductCodeConfig.CreatorId)
            .Map(dest => dest.Creator, src => src.EndProductCodeConfig.Creator)
            .Map(dest => dest.CreationTime, src => src.EndProductCodeConfig.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.EndProductCodeConfig.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.EndProductCodeConfig.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.EndProductCodeConfig.LastModificationTime);
    }
}
