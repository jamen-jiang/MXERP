using System.Text.Json.Serialization;

namespace MXERP.Application.Abstractions.Integration.Mddb;

/// <summary>
/// BaseJinsLensTwResult（对应 Java 侧同名 DTO）
/// </summary>
public sealed class BaseJinsLensTwResult
{
    /// <summary>
    /// 主键
    /// </summary>
    [JsonPropertyName("id")]
    public int Id { get; set; }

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

    /// <summary>
    /// 球镜 2
    /// </summary>
    [JsonPropertyName("sph2")]
    public string? Sph2 { get; set; }

    /// <summary>
    /// 柱镜 2
    /// </summary>
    [JsonPropertyName("cyl2")]
    public string? Cyl2 { get; set; }

    /// <summary>
    /// 度数
    /// </summary>
    [JsonPropertyName("degree")]
    public string? Degree { get; set; }

    /// <summary>
    /// 镜种类
    /// </summary>
    [JsonPropertyName("mirrorSpecies")]
    public string? MirrorSpecies { get; set; }

    /// <summary>
    /// 尺寸
    /// </summary>
    [JsonPropertyName("size")]
    public string? Size { get; set; }

    /// <summary>
    /// CT
    /// </summary>
    [JsonPropertyName("ct")]
    public string? Ct { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    [JsonPropertyName("barCode")]
    public string? BarCode { get; set; }

    /// <summary>
    /// 球镜
    /// </summary>
    [JsonPropertyName("sph")]
    public int Sph { get; set; }

    /// <summary>
    /// 柱镜
    /// </summary>
    [JsonPropertyName("cyl")]
    public int Cyl { get; set; }
}
