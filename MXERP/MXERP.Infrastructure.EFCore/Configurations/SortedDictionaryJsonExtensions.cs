using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MXERP.Infrastructure.EFCore.Configurations;

/// <summary>
/// SortedDictionary&lt;string, object?&gt; 与 JSON 字符串互转的 EF 映射扩展
/// </summary>
public static class SortedDictionaryJsonExtensions
{
    /// <summary>
    /// 配置属性以 JSON 字符串存储, 并设置值比较器
    /// </summary>
    /// <param name="propertyBuilder">属性构建器</param>
    /// <returns>属性构建器</returns>
    public static PropertyBuilder<SortedDictionary<string, object?>?> HasSortedDictionaryJsonConversion(this PropertyBuilder<SortedDictionary<string, object?>?> propertyBuilder)
    {
        return propertyBuilder.HasJsonConversion();
    }
}
