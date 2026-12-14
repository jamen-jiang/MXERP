using MXERP.Application.Attachments.Queries;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Attachments.Queries;

/// <summary>
/// 按Ids获取附件列表查询
/// </summary>
public sealed class GetAttachmentsByIdsQuery : IQuery<List<AttachmentDto>>
{
    /// <summary>
    /// 无参构造器(供模型绑定使用)
    /// </summary>
    public GetAttachmentsByIdsQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">附件Id集合</param>
    public GetAttachmentsByIdsQuery(List<long> ids)
    {
        Ids = ids;
    }

    /// <summary>
    /// 附件Id集合
    /// </summary>
    public List<long> Ids { get; set; } = [];
}

/// <summary>
/// 按Ids获取附件列表查询处理器
/// </summary>
[TransientService]
public sealed class GetAttachmentsByIdsQueryHandler : IQueryHandler<GetAttachmentsByIdsQuery, List<AttachmentDto>>
{
    private readonly IAttachmentQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">附件查询服务</param>
    public GetAttachmentsByIdsQueryHandler(IAttachmentQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<AttachmentDto>> HandleAsync(GetAttachmentsByIdsQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetListByIdsAsync(query.Ids, cancellationToken);
    }
}
