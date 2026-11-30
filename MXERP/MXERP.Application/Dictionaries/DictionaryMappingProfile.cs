using Mapster;
using MXERP.Application.Common.Contracts;
using MXERP.Application.Dictionaries.Queries;
using MXERP.Domain.Dictionaries;
using Snow.ObjectMapping;

namespace MXERP.Application.Dictionaries;

/// <summary>
/// 字典聚合的映射配置: 对应 Java 侧 DictionaryQueryMapper.xml 里 resultMap 的 &lt;collection&gt;
/// <para>放在本程序集是为了被 <c>SnowObjectMappingModule</c> 扫到(它扫描的是模块的 AllAssemblies),
/// 不需要打生命周期注解。</para>
/// <para>字典项排序规则必须写在这里: <c>ProjectToType</c> 只按成员名对齐, 不会替你补 ORDER BY,
/// 而 Java 的子 mapper 明确是 <c>ORDER BY Sort</c>, 且 Sort 为空时排最后(nullsLast)。</para>
/// </summary>
public sealed class DictionaryMappingProfile : IRegister
{
    /// <summary>
    /// 声明映射
    /// </summary>
    /// <param name="config">映射配置对象</param>
    public void Register(TypeAdapterConfig config)
    {
        // 字典项: 成员名与领域实体完全对齐, 只有排序需要显式声明
        config.ForType<DictionaryItem, DictionaryItemDto>();

        // 主表: 集合导航要显式带排序, 否则顺序随数据库返回而定
        config.ForType<Dictionary, DictionaryDto>()
            .Map(
                dest => dest.DictionaryItems,
                src => src.DictionaryItems
                    .OrderBy(item => item.Sort == null)
                    .ThenBy(item => item.Sort)
                    .ThenBy(item => item.Id));

        // 下拉框项: 只暴露 Value/Label(Java 这条路径不填 i18ns)
        config.ForType<DictionaryItem, ComboBoxItemDto>()
            .Map(dest => dest.Value, src => src.Value)
            .Map(dest => dest.Label, src => src.Label)
            .Ignore(dest => dest.I18ns);

        // 下拉框: 排序与主表保持一致, 否则下拉项顺序随数据库返回而定
        config.ForType<Dictionary, ComboBoxDto>()
            .Map(dest => dest.Category, src => src.Category)
            .Map(
                dest => dest.ComboBoxItems,
                src => src.DictionaryItems
                    .OrderBy(item => item.Sort == null)
                    .ThenBy(item => item.Sort)
                    .ThenBy(item => item.Id));
    }
}
