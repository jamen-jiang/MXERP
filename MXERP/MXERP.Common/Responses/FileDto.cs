using System.Text;

namespace MXERP.Common.Responses;

/// <summary>
/// 文件下载载体: 与 Java 侧 FileResponse 一致
/// <para>contentDisposition 同时给出 filename 与 filename*(RFC 5987), 中文文件名才不会乱码。</para>
/// </summary>
public sealed class FileDto
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="fileName">文件名(可含中文)</param>
    /// <param name="buffer">文件内容</param>
    public FileDto(string fileName, byte[] buffer)
        : this(fileName, buffer, null)
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="fileName">文件名(可含中文)</param>
    /// <param name="buffer">文件内容</param>
    /// <param name="contentType">内容类型, 为空按 application/octet-stream</param>
    public FileDto(string fileName, byte[] buffer, string? contentType)
    {
        ArgumentNullException.ThrowIfNull(buffer);

        FileName = fileName;
        Buffer = buffer;
        ContentType = string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType;

        // 一次编码用于 filename, 两次编码用于 filename*(RFC 5987): 浏览器按后者取真实名字
        string once = Uri.EscapeDataString(fileName);
        string twice = Uri.EscapeDataString(once);
        ContentDisposition = $"attachment; filename={once}; filename*=UTF-8''{twice}";
    }

    /// <summary>
    /// 文件名
    /// </summary>
    public string FileName { get; }

    /// <summary>
    /// Content-Disposition 头
    /// </summary>
    public string ContentDisposition { get; }

    /// <summary>
    /// 文件内容
    /// </summary>
    public byte[] Buffer { get; }

    /// <summary>
    /// 内容类型
    /// </summary>
    public string ContentType { get; }

    /// <summary>
    /// 取文件名编码后的字节长度(便于排查中文名)
    /// </summary>
    /// <returns>字节数</returns>
    public int GetFileNameByteCount() => Encoding.UTF8.GetByteCount(FileName);
}
