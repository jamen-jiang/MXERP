using System.ComponentModel;
using System.Reflection;
using MXERP.Application.Common.Contracts;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;

namespace MXERP.Application.Common.Enums;

/// <summary>
/// 枚举下拉框提供者: 对应 Java 侧 EnumComboBoxProvider
/// </summary>
/// <remarks>
/// <para>Java 用 ClassPathScanningCandidateComponentProvider 扫 com.mxerp.domain 与 com.mxerp.application 两个包下的所有枚举,
/// 读字段上的 @Schema(description) 当标签; .NET 侧改成反射 MXERP.Domain / MXERP.Application 两个程序集, 读 [Description] 特性。</para>
/// <para>value 取枚举成员名(对齐 Java 的 getCode() 缺省回退 name()), 分类名取枚举类型简单名, 首次调用后缓存。</para>
/// </remarks>
[Dependency(ServiceLifetime.Singleton)]
public sealed class EnumComboBoxProvider
{
    /// <summary>
    /// 懒加载缓存(启动后枚举集合不变)
    /// </summary>
    private readonly Lazy<List<ComboBoxDto>> _cache = new(Scan, LazyThreadSafetyMode.ExecutionAndPublication);

    /// <summary>
    /// 获取所有枚举下拉框列表
    /// </summary>
    /// <returns>下拉框列表</returns>
    public List<ComboBoxDto> GetComboBoxs()
    {
        return _cache.Value;
    }

    /// <summary>
    /// 扫描两个程序集下的所有枚举并组装下拉框列表
    /// </summary>
    /// <returns>下拉框列表</returns>
    private static List<ComboBoxDto> Scan()
    {
        Assembly domainAssembly = typeof(ProductTypeEnum).Assembly;
        Assembly applicationAssembly = typeof(EnumComboBoxProvider).Assembly;

        List<Type> enumTypes = [.. domainAssembly.GetTypes()
            .Concat(applicationAssembly.GetTypes())
            .Where(x => x.IsEnum && x.IsPublic && !x.IsNested)
            .Distinct()
            .OrderBy(x => x.Name, StringComparer.Ordinal)];

        List<ComboBoxDto> result = [];
        foreach (Type enumType in enumTypes)
        {
            List<ComboBoxItemDto> items = [.. Enum.GetValues(enumType)
                .Cast<object>()
                .Select(x => new ComboBoxItemDto
                {
                    Value = x.ToString() ?? string.Empty,
                    Label = GetLabel(enumType, x),
                })];

            if (items.Count == 0)
            {
                continue;
            }

            result.Add(new ComboBoxDto
            {
                Category = enumType.Name,
                ComboBoxItems = items,
            });
        }

        return result;
    }

    /// <summary>
    /// 获取枚举成员的标签(优先 Description 特性的描述值, 未标注时回退成员名称)
    /// </summary>
    /// <param name="enumType">枚举类型</param>
    /// <param name="value">枚举成员</param>
    /// <returns>标签</returns>
    private static string GetLabel(Type enumType, object value)
    {
        string name = value.ToString() ?? string.Empty;
        FieldInfo? field = enumType.GetField(name);
        DescriptionAttribute? attribute = field?.GetCustomAttribute<DescriptionAttribute>();
        return attribute?.Description ?? name;
    }
}
