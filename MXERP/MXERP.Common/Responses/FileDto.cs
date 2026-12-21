namespace MXERP.Common.Responses;

/// <summary>
/// 文件下载载体
/// <para>Content-Disposition 由 FileContentResult 依 <see cref="FileName"/> 生成, 本类型无需自带响应头。</para>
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
        FileName = fileName;
        Buffer = buffer;
        ContentType = contentType.IsNullOrWhiteSpace() ? "application/octet-stream" : contentType;
    }

    /// <summary>
    /// 文件名
    /// </summary>
    public string FileName { get; }

    /// <summary>
    /// 文件内容
    /// </summary>
    public byte[] Buffer { get; }

    /// <summary>
    /// 内容类型
    /// </summary>
    public string ContentType { get; }
}
