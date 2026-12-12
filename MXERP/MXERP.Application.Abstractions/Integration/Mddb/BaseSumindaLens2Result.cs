using System.Text.Json.Serialization;

namespace MXERP.Application.Abstractions.Integration.Mddb;

/// <summary>
/// BaseSumindaLens2Result（对应 Java 侧同名 DTO）
/// </summary>
public sealed class BaseSumindaLens2Result
{
    /// <summary>
    /// 主键
    /// </summary>
    [JsonPropertyName("id")]
    public long Id { get; set; }

    /// <summary>
    /// 镜种类 R
    /// </summary>
    [JsonPropertyName("lensTypeR")]
    public string? LensTypeR { get; set; }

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
}
