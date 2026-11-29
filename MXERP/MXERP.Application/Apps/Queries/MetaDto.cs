using System.Text.Json.Serialization;

namespace MXERP.Application.Apps.Queries;

/// <summary>
/// 路由元数据(对应 Java 的 MetaResponse)
/// </summary>
/// <remarks>
/// Java 侧除了 isKeepAlive/isMultiTab/isHide/sort 之外, 还用 @JsonProperty 输出了 keepAlive/multiTab/hideInMenu/order
/// 四个旧字段名。这里用只读属性加 <see cref="JsonPropertyNameAttribute"/> 复刻, 前端两套字段名都能读到。
/// </remarks>
public sealed class MetaDto
{
    /// <summary>
    /// 模块标题
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 国际化Key(可空)
    /// </summary>
    public string? I18nKey { get; set; }

    /// <summary>
    /// 图标(可空)
    /// </summary>
    public string? Icon { get; set; }

    /// <summary>
    /// 是否缓存
    /// </summary>
    public bool IsKeepAlive { get; set; }

    /// <summary>
    /// 固定页签序号(可空)
    /// </summary>
    public int? FixedIndexInTab { get; set; }

    /// <summary>
    /// 是否多页签
    /// </summary>
    public bool IsMultiTab { get; set; }

    /// <summary>
    /// 是否隐藏
    /// </summary>
    public bool IsHide { get; set; }

    /// <summary>
    /// 排序(可空)
    /// </summary>
    public int? Sort { get; set; }

    /// <summary>
    /// 是否缓存(Java 侧 keepAlive 别名)
    /// </summary>
    [JsonPropertyName("keepAlive")]
    public bool KeepAlive => IsKeepAlive;

    /// <summary>
    /// 是否多页签(Java 侧 multiTab 别名)
    /// </summary>
    [JsonPropertyName("multiTab")]
    public bool MultiTab => IsMultiTab;

    /// <summary>
    /// 是否隐藏(Java 侧 hideInMenu 别名)
    /// </summary>
    [JsonPropertyName("hideInMenu")]
    public bool HideInMenu => IsHide;

    /// <summary>
    /// 排序(Java 侧 order 别名)
    /// </summary>
    [JsonPropertyName("order")]
    public int? Order => Sort;
}
