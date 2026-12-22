using MXERP.Domain.Attachments;
using MXERP.Domain.BulkOrderItems;
using MXERP.Domain.CustomersSpus;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Spus;
using Snow.DependencyInjection;
using Snow.EventBus;
using Snow.Exceptions;
using Snow.Ftping;

namespace MXERP.Application.Attachments.Events;

/// <summary>
/// 附件事件处理器: 各业务聚合根保存后把附件归属到该聚合根
/// </summary>
/// <remarks>
/// 对应 Java 侧 AttachmentEventHandler 的 4 个 @DomainEventHandler。
/// 保存事件由 SnowDbContext 在写库之后派发, 处理器自己改的实体必须显式落库。
/// </remarks>
[TransientService]
public sealed class AttachmentEventHandler
    : IEventHandler<SpuSavedEvent>,
        IEventHandler<SalesSpuSavedEvent>,
        IEventHandler<CustomerSpuSavedEvent>
{
    /// <summary>
    /// 允许的图片后缀(对应 Java 侧 upload 的白名单)
    /// </summary>
    private static readonly HashSet<string> AllowedExtensions = new(
        StringComparer.OrdinalIgnoreCase
    )
    {
        ".jpg",
        ".jpeg",
        ".png",
    };

    private readonly IAttachmentRepository _attachmentRepository;
    private readonly IFtpClient _ftpClient;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="attachmentRepository">附件仓储</param>
    /// <param name="ftpClient">FTP 客户端</param>
    public AttachmentEventHandler(IAttachmentRepository attachmentRepository, IFtpClient ftpClient)
    {
        _attachmentRepository = attachmentRepository;
        _ftpClient = ftpClient;
    }

    /// <inheritdoc />
    public async Task HandleAsync(
        SpuSavedEvent @event,
        CancellationToken cancellationToken = default
    )
    {
        await AssignAsync(
            @event.AggregateRoot.Id,
            nameof(AttachmentOwnerTypeEnum.Spu),
            @event.AttachmentIds,
            cancellationToken
        );
    }

    /// <inheritdoc />
    public async Task HandleAsync(
        SalesSpuSavedEvent @event,
        CancellationToken cancellationToken = default
    )
    {
        long ownerId = @event.AggregateRoot.Id;
        await AssignAsync(
            ownerId,
            nameof(AttachmentOwnerTypeEnum.SalesLens),
            @event.AttachmentIds,
            cancellationToken
        );
        await AssignAsync(
            ownerId,
            nameof(AttachmentOwnerTypeEnum.SalesLensMarking),
            @event.MarkingAttachmentIds,
            cancellationToken
        );
    }

    /// <inheritdoc />
    public async Task HandleAsync(
        CustomerSpuSavedEvent @event,
        CancellationToken cancellationToken = default
    )
    {
        await AssignAsync(
            @event.AggregateRoot.Id,
            nameof(AttachmentOwnerTypeEnum.CustomerLens),
            @event.AttachmentIds,
            cancellationToken
        );
    }

    /// <summary>
    /// 上传图片并登记附件(对应 Java 侧 upload)
    /// </summary>
    /// <param name="ownerId">持有者Id</param>
    /// <param name="ownerType">持有者类型</param>
    /// <param name="attachments">文件名到内容的映射</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task UploadAsync(
        long ownerId,
        string ownerType,
        IReadOnlyDictionary<string, byte[]> attachments,
        CancellationToken cancellationToken
    )
    {
        // 先软删该归属下的旧附件
        List<Attachment> existList = await _attachmentRepository.GetByOwnerTypeAndOwnerIdAsync(
            ownerType,
            ownerId,
            cancellationToken
        );
        foreach (Attachment exist in existList)
        {
            exist.Delete();
            await _attachmentRepository.UpdateAsync(exist, autoSave: true, cancellationToken);
        }

        foreach (KeyValuePair<string, byte[]> item in attachments)
        {
            int dotIndex = item.Key.LastIndexOf('.');
            string fileExtend = dotIndex < 0 ? string.Empty : item.Key[dotIndex..];
            if (!AllowedExtensions.Contains(fileExtend))
            {
                throw new UserFriendlyException("文件格式错误");
            }

            var attachment = new Attachment(ownerId, ownerType, fileExtend, item.Value.LongLength);
            await using (var stream = new MemoryStream(item.Value, writable: false))
            {
                await _ftpClient.UploadAsync(
                    stream,
                    attachment.SavePath,
                    overwrite: true,
                    cancellationToken
                );
            }

            await _attachmentRepository.InsertAsync(attachment, autoSave: true, cancellationToken);
        }
    }

    /// <summary>
    /// 把已有附件改归属到目标聚合根(对应 Java 侧 assign)
    /// </summary>
    /// <param name="ownerId">持有者Id</param>
    /// <param name="ownerType">持有者类型</param>
    /// <param name="attachmentIds">要保留/归属的附件Id集合(为空表示清空该归属)</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task AssignAsync(
        long ownerId,
        string ownerType,
        IReadOnlyCollection<long>? attachmentIds,
        CancellationToken cancellationToken
    )
    {
        if (attachmentIds is null || attachmentIds.Count == 0)
        {
            List<Attachment> all = await _attachmentRepository.GetByOwnerTypeAndOwnerIdAsync(
                ownerType,
                ownerId,
                cancellationToken
            );
            foreach (Attachment item in all)
            {
                item.Delete();
                await _attachmentRepository.UpdateAsync(item, autoSave: true, cancellationToken);
            }

            return;
        }

        // 不在本次 ids 里的旧附件软删
        List<Attachment> removed =
            await _attachmentRepository.GetByOwnerTypeAndOwnerIdExcludeIdsAsync(
                ownerType,
                ownerId,
                attachmentIds,
                cancellationToken
            );
        foreach (Attachment item in removed)
        {
            item.Delete();
            await _attachmentRepository.UpdateAsync(item, autoSave: true, cancellationToken);
        }

        foreach (long attachmentId in attachmentIds)
        {
            Attachment? attachment = await _attachmentRepository.FindAsync(
                attachmentId,
                cancellationToken
            );
            if (attachment is null)
            {
                continue;
            }

            if (
                attachment.OwnerId is not null
                && (attachment.OwnerId != ownerId || attachment.OwnerType != ownerType)
            )
            {
                // 已被别的归属占用: 复制一条新记录, 原记录不动
                var copy = new Attachment(
                    ownerId,
                    ownerType,
                    attachment.FileName,
                    attachment.FileExtend,
                    attachment.FileSize,
                    attachment.SavePath,
                    attachment.BasePath
                );
                await _attachmentRepository.InsertAsync(copy, autoSave: true, cancellationToken);
                continue;
            }

            attachment.ChangeOwnerId(ownerId);
            await _attachmentRepository.UpdateAsync(attachment, autoSave: true, cancellationToken);
        }
    }
}
