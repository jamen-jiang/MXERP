using MXERP.Application.Attachments.Queries;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Attachments.Queries;

/// <summary>
/// 按持有者获取附件列表查询
/// </summary>
public sealed class GetAttachmentsByOwnerQuery : IQuery<List<AttachmentDto>>
{
    /// <summary>
    /// 无参构造器(供模型绑定使用)
    /// </summary>
    public GetAttachmentsByOwnerQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ownerType">持有者类型</param>
    /// <param name="ownerId">持有者Id</param>
    public GetAttachmentsByOwnerQuery(string ownerType, long ownerId)
    {
        OwnerType = ownerType;
        OwnerId = ownerId;
    }

    /// <summary>
    /// 持有者类型
    /// </summary>
    public string OwnerType { get; set; } = string.Empty;

    /// <summary>
    /// 持有者Id
    /// </summary>
    public long OwnerId { get; set; }
}

/// <summary>
/// 按持有者获取附件列表查询处理器
/// </summary>
[TransientService]
public sealed class GetAttachmentsByOwnerQueryHandler : IQueryHandler<GetAttachmentsByOwnerQuery, List<AttachmentDto>>
{
    private readonly IAttachmentQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">附件查询服务</param>
    public GetAttachmentsByOwnerQueryHandler(IAttachmentQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<AttachmentDto>> HandleAsync(GetAttachmentsByOwnerQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetListByOwnerAsync(query.OwnerType, query.OwnerId, cancellationToken);
    }
}
