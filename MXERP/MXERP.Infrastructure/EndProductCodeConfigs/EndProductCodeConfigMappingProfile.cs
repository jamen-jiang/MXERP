using Mapster;
using MXERP.Application.EndProductCodeConfigs.Queries;
using Snow.ObjectMapping;

namespace MXERP.Infrastructure.EndProductCodeConfigs;

/// <summary>
/// 成品代码配置查询映射: 把「配置左连接产品」的中间形状摊平成 <see cref="EndProductCodeConfigDto"/>
/// <para>产品缺失时产品代码为空串(与 Java 侧 LEFT JOIN 后投影到 String 默认值一致); 表里没有 Remark 列, 恒为 null。</para>
/// </summary>
public sealed class EndProductCodeConfigMappingProfile : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.ForType<EndProductCodeConfigJoinShape, EndProductCodeConfigDto>()
            .Map(dest => dest.Id, src => src.Config.Id)
            .Map(dest => dest.Category, src => src.Config.Category)
            .Map(dest => dest.SpuId, src => src.Config.SpuId)
            .Map(dest => dest.SpuCode, src => src.Spu == null ? string.Empty : src.Spu.Code)
            .Map(dest => dest.DegreesType, src => src.Config.DegreesType)
            .Map(dest => dest.Sort, src => src.Config.Sort)
            .Map(dest => dest.Remark, src => (string?)null)
            .Map(dest => dest.CreatorId, src => src.Config.CreatorId)
            .Map(dest => dest.Creator, src => src.Config.Creator)
            .Map(dest => dest.CreationTime, src => src.Config.CreationTime)
            .Map(dest => dest.LastModifierId, src => src.Config.LastModifierId)
            .Map(dest => dest.LastModifier, src => src.Config.LastModifier)
            .Map(dest => dest.LastModificationTime, src => src.Config.LastModificationTime);
    }
}
