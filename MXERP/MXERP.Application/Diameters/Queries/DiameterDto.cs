using System.Globalization;
using Snow.Application.Dtos;

namespace MXERP.Application.Diameters.Queries;

/// <summary>
/// 直径响应: 与 Java 侧 DiameterResponse 字段一致
/// </summary>
/// <remarks>
/// 继承 <see cref="AuditedEntityDto"/>: 主键与创建/更新审计字段全部由基类提供, 这里只声明业务字段。
/// <para>R/G/B/Argb/FontColor 在 Java 侧是 <c>getXxx()</c> 派生属性, 这里同样用只读计算属性, 不进库也不参与投影。</para>
/// </remarks>
public sealed class DiameterDto : AuditedEntityDto
{
    /// <summary>
    /// 直径大小
    /// </summary>
    public int Size { get; set; }

    /// <summary>
    /// 颜色
    /// </summary>
    public string Color { get; set; } = string.Empty;

    /// <summary>
    /// 是否默认
    /// </summary>
    public bool IsDefault { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// R(派生自 Color)
    /// </summary>
    public int R => (Argb >> 16) & 0xFF;

    /// <summary>
    /// G(派生自 Color)
    /// </summary>
    public int G => (Argb >> 8) & 0xFF;

    /// <summary>
    /// B(派生自 Color)
    /// </summary>
    public int B => Argb & 0xFF;

    /// <summary>
    /// Argb(派生自 Color)
    /// </summary>
    /// <remarks>
    /// 与 Java 的 java.awt.Color.decode(...).getRGB() 对齐: #RRGGBB / 0xRRGGBB / #AARRGGBB 都认, 解析失败返回 0。
    /// </remarks>
    public int Argb => ParseArgb(Color);

    /// <summary>
    /// 字体颜色: 深色背景返回白字, 浅色背景返回黑字
    /// </summary>
    public string FontColor => IsColorDark(R, G, B) ? "#FFF" : "#000";

    /// <summary>
    /// 解析颜色为 ARGB 整数
    /// </summary>
    /// <param name="color">颜色文本</param>
    /// <returns>ARGB 整数, 解析失败返回 0</returns>
    private static int ParseArgb(string? color)
    {
        if (color.IsNullOrWhiteSpace())
        {
            return 0;
        }

        string text = color.Trim();
        if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
        {
            text = text[2..];
        }
        else if (text.StartsWith('#'))
        {
            text = text[1..];
        }

        // 6 位补满不透明, 8 位原样使用
        if (text.Length == 6)
        {
            text = "FF" + text;
        }

        return int.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int argb) ? argb : 0;
    }

    /// <summary>
    /// 判断颜色是否偏暗
    /// </summary>
    /// <param name="r">红</param>
    /// <param name="g">绿</param>
    /// <param name="b">蓝</param>
    /// <returns>true 表示偏暗</returns>
    private static bool IsColorDark(int r, int g, int b)
    {
        double darkness = 1 - (0.299 * r + 0.587 * g + 0.114 * b) / 255;
        return darkness >= 0.5;
    }
}
