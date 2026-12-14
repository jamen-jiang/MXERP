using MXERP.Application.Attachments.Queries;
using MXERP.Domain.Attachments;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Ftping;
using Snow.Messaging;

namespace MXERP.Application.Attachments.Commands;

/// <summary>
/// 添加附件命令: 把上传流写到 FTP, 再登记一条附件记录
/// </summary>
public sealed class AddAttachmentCommand : ICommand<AttachmentDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="content">文件内容流</param>
    /// <param name="fileName">原始文件名(用来取后缀)</param>
    /// <param name="contentType">内容类型(只允许 image/jpeg、image/png)</param>
    /// <param name="ownerType">持有者类型</param>
    /// <param name="ownerId">持有者Id(可空)</param>
    public AddAttachmentCommand(Stream content, string fileName, string? contentType, string ownerType, long? ownerId)
    {
        Content = content;
        FileName = fileName;
        ContentType = contentType;
        OwnerType = ownerType;
        OwnerId = ownerId;
    }

    /// <summary>
    /// 文件内容流
    /// </summary>
    public Stream Content { get; }

    /// <summary>
    /// 原始文件名
    /// </summary>
    public string FileName { get; }

    /// <summary>
    /// 内容类型
    /// </summary>
    public string? ContentType { get; }

    /// <summary>
    /// 持有者类型
    /// </summary>
    public string OwnerType { get; }

    /// <summary>
    /// 持有者Id(可空)
    /// </summary>
    public long? OwnerId { get; }
}

/// <summary>
/// 添加附件命令处理器
/// </summary>
[TransientService]
public sealed class AddAttachmentCommandHandler : ICommandHandler<AddAttachmentCommand, AttachmentDto>
{
    /// <summary>
    /// 允许的图片内容类型(对应 Java AttachmentCommandHandler.validateContentType)
    /// </summary>
    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg",
        "image/png",
    };

    private readonly IAttachmentRepository _attachmentRepository;
    private readonly IFtpClient _ftpClient;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="attachmentRepository">附件仓储</param>
    /// <param name="ftpClient">FTP 客户端</param>
    public AddAttachmentCommandHandler(IAttachmentRepository attachmentRepository, IFtpClient ftpClient)
    {
        _attachmentRepository = attachmentRepository;
        _ftpClient = ftpClient;
    }

    /// <inheritdoc />
    public async Task<AttachmentDto> HandleAsync(AddAttachmentCommand command, CancellationToken cancellationToken = default)
    {
        if (command.Content is null || command.Content.Length == 0)
        {
            throw new UserFriendlyException("文件接收异常");
        }

        if (command.ContentType is null || !AllowedContentTypes.Contains(command.ContentType))
        {
            throw new UserFriendlyException("文件格式异常");
        }

        // Java 用 FilenameUtils.getExtension 取后缀后拼成 ".jpg" 形式, 这里等价实现
        int dotIndex = command.FileName.LastIndexOf('.');
        string fileExtend = dotIndex < 0 ? string.Empty : command.FileName[dotIndex..];

        var attachment = new Attachment(command.OwnerId, command.OwnerType, fileExtend, command.Content.Length);
        try
        {
            await _ftpClient.UploadAsync(command.Content, attachment.SavePath, overwrite: true, cancellationToken);
        }
        catch (FtpOperationException)
        {
            throw new UserFriendlyException("文件上传异常");
        }

        await _attachmentRepository.InsertAsync(attachment, autoSave: true, cancellationToken);

        return ToDto(attachment);
    }

    /// <summary>
    /// 实体转 DTO
    /// </summary>
    /// <param name="attachment">附件</param>
    /// <returns>附件 DTO</returns>
    private static AttachmentDto ToDto(Attachment attachment)
    {
        return new AttachmentDto
        {
            Id = attachment.Id,
            OwnerId = attachment.OwnerId,
            OwnerType = attachment.OwnerType,
            FileName = attachment.FileName,
            FileSize = attachment.FileSize,
            FileExtend = attachment.FileExtend,
            BasePath = attachment.BasePath,
            SavePath = attachment.SavePath,
            CreatorId = attachment.CreatorId,
            Creator = attachment.Creator,
            CreationTime = attachment.CreationTime,
            LastModifierId = attachment.LastModifierId,
            LastModifier = attachment.LastModifier,
            LastModificationTime = attachment.LastModificationTime,
        };
    }
}
