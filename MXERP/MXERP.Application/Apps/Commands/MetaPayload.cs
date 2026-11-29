namespace MXERP.Application.Apps.Commands;

/// <summary>
/// 路由元数据(对应 Java 的 MetaPayload)
/// </summary>
/// <remarks>三个布尔参数不用 bool?: System.Text.Json 要求构造器参数类型与属性类型一致, 缺字段自然为 false,
/// 与 Java 的 Objects.requireNonNullElse(..., false) 等价。</remarks>
public sealed class MetaPayload
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="title">模块标题</param>
    /// <param name="i18nKey">国际化Key(可空)</param>
    /// <param name="icon">图标(可空)</param>
    /// <param name="isKeepAlive">是否缓存</param>
    /// <param name="fixedIndexInTab">固定页签序号(可空)</param>
    /// <param name="isMultiTab">是否多页签</param>
    /// <param name="isHide">是否隐藏</param>
    /// <param name="sort">排序(可空)</param>
    public MetaPayload(string title, string? i18nKey, string? icon, bool isKeepAlive, int? fixedIndexInTab, bool isMultiTab, bool isHide, int? sort)
    {
        Title = title;
        I18nKey = i18nKey;
        Icon = icon;
        IsKeepAlive = isKeepAlive;
        FixedIndexInTab = fixedIndexInTab;
        IsMultiTab = isMultiTab;
        IsHide = isHide;
        Sort = sort;
    }

    /// <summary>
    /// 模块标题
    /// </summary>
    public string Title { get; private set; }

    /// <summary>
    /// 国际化Key(可空)
    /// </summary>
    public string? I18nKey { get; private set; }

    /// <summary>
    /// 图标(可空)
    /// </summary>
    public string? Icon { get; private set; }

    /// <summary>
    /// 是否缓存
    /// </summary>
    public bool IsKeepAlive { get; private set; }

    /// <summary>
    /// 固定页签序号(可空)
    /// </summary>
    public int? FixedIndexInTab { get; private set; }

    /// <summary>
    /// 是否多页签
    /// </summary>
    public bool IsMultiTab { get; private set; }

    /// <summary>
    /// 是否隐藏
    /// </summary>
    public bool IsHide { get; private set; }

    /// <summary>
    /// 排序(可空)
    /// </summary>
    public int? Sort { get; private set; }
}
