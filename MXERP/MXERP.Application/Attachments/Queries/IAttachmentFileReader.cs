namespace MXERP.Application.Attachments.Queries;

/// <summary>
/// 附件文件读取器
/// </summary>
/// <remarks>
/// 报表导出需要附件的二进制内容(镭射标记图、镜袋图等), 这里按附件记录的 SavePath 走 FTP 通道读取。
/// 没有附件、文件不存在或读取失败一律按"没有图"处理, 不打断报表渲染。
/// </remarks>
public interface IAttachmentFileReader
{
    /// <summary>
    /// 按持有者取附件内容, 只取第一个
    /// </summary>
    /// <param name="ownerType">持有者类型, 见 <see cref="MXERP.Domain.Attachments.AttachmentOwnerTypeEnum"/></param>
    /// <param name="ownerId">持有者Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件内容, 没有附件或读取失败返回 null</returns>
    Task<byte[]?> GetFirstContentAsync(string ownerType, long? ownerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按持有者取全部附件内容
    /// </summary>
    /// <param name="ownerType">持有者类型, 见 <see cref="MXERP.Domain.Attachments.AttachmentOwnerTypeEnum"/></param>
    /// <param name="ownerId">持有者Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件内容列表, 读取失败的附件会被跳过</returns>
    Task<List<byte[]>> GetContentsAsync(string ownerType, long? ownerId, CancellationToken cancellationToken = default);
}
