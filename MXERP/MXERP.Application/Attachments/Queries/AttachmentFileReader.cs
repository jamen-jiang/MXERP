using Microsoft.Extensions.Options;
using MXERP.Application.Config;
using MXERP.Domain.Attachments;
using Snow.DependencyInjection;

namespace MXERP.Application.Attachments.Queries;

/// <summary>
/// 附件文件读取器
/// </summary>
/// <remarks>
/// 按附件记录的 SavePath 走 HTTP 通道读文件: 地址为 MXERP:AttachmentUrl 配置 + SavePath;
/// 没有附件、地址未配置、请求失败都按"没有图"返回, 让报表照常渲染, 与 Java 侧 attachmentDownloader 失败即忽略的口径一致。
/// </remarks>
[Dependency(ServiceLifetime.Scoped)]
public sealed class AttachmentFileReader : IAttachmentFileReader
{
    /// <summary>
    /// 共享 HttpClient(长驻复用连接, 避免套接字耗尽)
    /// </summary>
    private static readonly HttpClient HttpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(30),
    };

    private readonly IAttachmentRepository _attachmentRepository;
    private readonly MXERPOptions _options;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="attachmentRepository">附件仓储</param>
    /// <param name="options">业务配置(取 AttachmentUrl 前缀)</param>
    public AttachmentFileReader(IAttachmentRepository attachmentRepository, IOptions<MXERPOptions> options)
    {
        _attachmentRepository = attachmentRepository;
        _options = options.Value;
    }

    /// <inheritdoc />
    public async Task<byte[]?> GetFirstContentAsync(string ownerType, long? ownerId, CancellationToken cancellationToken = default)
    {
        List<byte[]> contents = await GetContentsAsync(ownerType, ownerId, cancellationToken);
        return contents.Count == 0 ? null : contents[0];
    }

    /// <inheritdoc />
    public async Task<List<byte[]>> GetContentsAsync(string ownerType, long? ownerId, CancellationToken cancellationToken = default)
    {
        List<byte[]> contents = [];

        if (ownerId is null || ownerId.Value <= 0 || string.IsNullOrWhiteSpace(ownerType))
        {
            return contents;
        }

        List<Attachment> attachments = await _attachmentRepository.GetByOwnerTypeAndOwnerIdAsync(ownerType, ownerId.Value, cancellationToken);
        foreach (Attachment attachment in attachments)
        {
            byte[]? content = await ReadAllBytesAsync(attachment.SavePath, cancellationToken);
            if (content is { Length: > 0 })
            {
                contents.Add(content);
            }
        }

        return contents;
    }

    /// <summary>
    /// 按附件存储路径读文件
    /// </summary>
    /// <param name="savePath">附件存储路径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件内容, 读取失败返回 null</returns>
    private async Task<byte[]?> ReadAllBytesAsync(string savePath, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(savePath))
        {
            return null;
        }

        string baseUrl = _options.AttachmentUrl.Trim().TrimEnd('/');
        if (baseUrl.Length == 0)
        {
            return null;
        }

        string url = baseUrl + "/" + savePath.TrimStart('/');

        try
        {
            return await HttpClient.GetByteArrayAsync(url, cancellationToken);
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return null;
        }
        catch (IOException)
        {
            return null;
        }
    }
}
