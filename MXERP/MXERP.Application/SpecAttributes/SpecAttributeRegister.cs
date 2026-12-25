using Mapster;
using MXERP.Application.SpecAttributes.Queries;
using MXERP.Domain.SpecAttributes;
using SpecAttributeEntity = MXERP.Domain.SpecAttributes.SpecAttribute;

namespace MXERP.Application.SpecAttributes;

/// <summary>
/// 属性聚合的映射配置: 对应 Java 侧 SpecAttributeQueryMapper.xml 里 resultMap 的两个 &lt;collection&gt;
/// <para>放在本程序集是为了被 <c>ApplicationModule</c> 的 Mapster 扫描收集,
/// 不需要打生命周期注解。</para>
/// <para>子集合的排序规则必须写在这里: <c>ProjectToType</c> 只按成员名对齐, 不会替你补 ORDER BY,
/// 而 Java 的子 mapper 明确是 <c>ORDER BY Sort</c>。</para>
/// </summary>
public sealed class SpecAttributeRegister : IRegister
{
    /// <summary>
    /// 声明映射
    /// </summary>
    /// <param name="config">映射配置对象</param>
    public void Register(TypeAdapterConfig config)
    {
        // 子项与校验规则: 成员名与领域实体完全对齐, 按约定映射即可
        config.ForType<SpecAttributeItem, SpecAttributeItemDto>();
        config.ForType<SpecAttributeValidateRule, SpecAttributeValidateRuleDto>();

        // 主表: 两个集合导航要显式带排序, 否则顺序随数据库返回而定
        config.ForType<SpecAttributeEntity, SpecAttributeDto>()
            .Map(
                dest => dest.SpecAttributeItems,
                src => src.SpecAttributeItems.OrderBy(x => x.Sort).ThenBy(x => x.Id))
            .Map(
                dest => dest.SpecAttributeValidateRules,
                src => src.SpecAttributeValidateRules.OrderBy(x => x.Sort).ThenBy(x => x.Id));
    }
}
