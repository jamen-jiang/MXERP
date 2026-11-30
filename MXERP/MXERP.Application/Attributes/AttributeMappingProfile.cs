using Mapster;
using MXERP.Application.Attributes.Queries;
using MXERP.Domain.Attributes;
using Snow.ObjectMapping;
using AttributeEntity = MXERP.Domain.Attributes.Attribute;

namespace MXERP.Application.Attributes;

/// <summary>
/// 属性聚合的映射配置: 对应 Java 侧 AttributeQueryMapper.xml 里 resultMap 的两个 &lt;collection&gt;
/// <para>放在本程序集是为了被 <c>SnowObjectMappingModule</c> 扫到(它扫描的是模块的 AllAssemblies),
/// 不需要打生命周期注解。</para>
/// <para>子集合的排序规则必须写在这里: <c>ProjectToType</c> 只按成员名对齐, 不会替你补 ORDER BY,
/// 而 Java 的子 mapper 明确是 <c>ORDER BY Sort</c>。</para>
/// </summary>
public sealed class AttributeMappingProfile : IRegister
{
    /// <summary>
    /// 声明映射
    /// </summary>
    /// <param name="config">映射配置对象</param>
    public void Register(TypeAdapterConfig config)
    {
        // 子项与校验规则: 成员名与领域实体完全对齐, 按约定映射即可
        config.ForType<AttributeItem, AttributeItemDto>();
        config.ForType<AttributeValidateRule, AttributeValidateRuleDto>();

        // 主表: 两个集合导航要显式带排序, 否则顺序随数据库返回而定
        config.ForType<AttributeEntity, AttributeDto>()
            .Map(
                dest => dest.AttributeItems,
                src => src.AttributeItems.OrderBy(x => x.Sort).ThenBy(x => x.Id))
            .Map(
                dest => dest.AttributeValidateRules,
                src => src.AttributeValidateRules.OrderBy(x => x.Sort).ThenBy(x => x.Id));
    }
}
