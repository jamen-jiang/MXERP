namespace MXERP.Application.Attachments.Queries;

/// <summary>
/// 附件查询服务
/// </summary>
public interface IAttachmentQueryService
{
    /// <summary>
    /// 按Id查询附件
    /// </summary>
    /// <param name="id">附件Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>附件, 不存在返回 null</returns>
    Task<AttachmentDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按Id集合查询附件列表
    /// </summary>
    /// <param name="ids">附件Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>附件列表</returns>
    Task<List<AttachmentDto>> GetListByIdsAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按持有者查询附件列表
    /// </summary>
    /// <param name="ownerType">持有者类型</param>
    /// <param name="ownerId">持有者Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>附件列表</returns>
    Task<List<AttachmentDto>> GetListByOwnerAsync(string ownerType, long ownerId, CancellationToken cancellationToken = default);
}
