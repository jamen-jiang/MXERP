using System.Text.Json.Serialization;

namespace MXERP.Application.Abstractions.Integration.Mddb;

/// <summary>
/// BaseTwOdLensResult（对应 Java 侧同名 DTO）
/// </summary>
public sealed class BaseTwOdLensResult
{
    /// <summary>
    /// 主键
    /// </summary>
    [JsonPropertyName("id")]
    public long Id { get; set; }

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

    /// <summary>
    /// 镜种类
    /// </summary>
    [JsonPropertyName("mirrorSpecies")]
    public string? MirrorSpecies { get; set; }

    /// <summary>
    /// 镜片代号
    /// </summary>
    [JsonPropertyName("lensCode")]
    public string? LensCode { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    [JsonPropertyName("barCode")]
    public string? BarCode { get; set; }
}
