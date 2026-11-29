using Snow.Application.Dtos;

namespace MXERP.Application.Attachments.Queries;

/// <summary>
/// 附件响应: 与 Java 侧 AttachmentResponse 字段一致
/// </summary>
public sealed class AttachmentDto : AuditedEntityDto
{
    /// <summary>
    /// 持有者Id(可空: 上传时可能还没归属)
    /// </summary>
    public long? OwnerId { get; set; }

    /// <summary>
    /// 持有者类型
    /// </summary>
    public string OwnerType { get; set; } = string.Empty;

    /// <summary>
    /// 文件名(服务端生成, Guid + 后缀)
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// 文件大小(字节)
    /// </summary>
    public long FileSize { get; set; }

    /// <summary>
    /// 文件后缀(不含点)
    /// </summary>
    public string FileExtend { get; set; } = string.Empty;

    /// <summary>
    /// FTP 根路径
    /// </summary>
    public string BasePath { get; set; } = string.Empty;

    /// <summary>
    /// FTP 保存路径(相对根路径)
    /// </summary>
    public string SavePath { get; set; } = string.Empty;
}
