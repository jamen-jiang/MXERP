using System.Text.Json.Serialization;

namespace MXERP.Application.Abstractions.Integration.Mddb;

/// <summary>
/// BaseRodenstockLensResult（对应 Java 侧同名 DTO）
/// </summary>
public sealed class BaseRodenstockLensResult
{
    /// <summary>
    /// 主键
    /// </summary>
    [JsonPropertyName("id")]
    public long Id { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    [JsonPropertyName("barcode")]
    public string? Barcode { get; set; }

    /// <summary>
    /// 球镜
    /// </summary>
    [JsonPropertyName("sph")]
    public string? Sph { get; set; }

    /// <summary>
    /// 柱镜
    /// </summary>
    [JsonPropertyName("cyl")]
    public string? Cyl { get; set; }

    /// <summary>
    /// 镜种类
    /// </summary>
    [JsonPropertyName("mirrorSpecies")]
    public string? MirrorSpecies { get; set; }

    /// <summary>
    /// 方向
    /// </summary>
    [JsonPropertyName("dir")]
    public int? Dir { get; set; }

    /// <summary>
    /// 属性 1
    /// </summary>
    [JsonPropertyName("attribute1")]
    public string? Attribute1 { get; set; }

    /// <summary>
    /// 球镜 1
    /// </summary>
    [JsonPropertyName("sph1")]
    public string? Sph1 { get; set; }

    /// <summary>
    /// 柱镜 1
    /// </summary>
    [JsonPropertyName("cyl1")]
    public string? Cyl1 { get; set; }
}
