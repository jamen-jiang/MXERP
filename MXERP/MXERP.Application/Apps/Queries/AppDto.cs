using Snow.Application.Dtos;

namespace MXERP.Application.Apps.Queries;

/// <summary>
/// 应用响应: 与 Java 侧 AppResponse 字段一致
/// </summary>
public sealed class AppDto : AuditedEntityDto
{
    /// <summary>
    /// 类型
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// 父Id(可空)
    /// </summary>
    public long? ParentId { get; set; }

    /// <summary>
    /// 应用级别字符串(可空)
    /// </summary>
    public string? Level { get; set; }

    /// <summary>
    /// 名称(可空)
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 路径(可空)
    /// </summary>
    public string? Path { get; set; }

    /// <summary>
    /// 组件路径(可空)
    /// </summary>
    public string? Component { get; set; }

    /// <summary>
    /// 路由重定向(可空)
    /// </summary>
    public string? Redirect { get; set; }

    /// <summary>
    /// 许可证(可空)
    /// </summary>
    public string? License { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 路由元数据
    /// </summary>
    public MetaDto Meta { get; set; } = new();
}
