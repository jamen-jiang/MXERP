using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Emails.Queries;

/// <summary>
/// 分页获取邮件列表: 分页字段来自 <see cref="PagedResultRequestDto"/>(pageIndex / pageSize, 页码从 1 开始)
/// </summary>
public sealed class GetPageEmailsQuery : PagedResultRequestDto, IQuery<PagedResultDto<EmailDto>>
{
    /// <summary>
    /// 收件人(可空, 模糊匹配)
    /// </summary>
    public string? To { get; set; }

    /// <summary>
    /// 抄送人(可空, 模糊匹配)
    /// </summary>
    public string? Cc { get; set; }

    /// <summary>
    /// 标题(可空, 模糊匹配)
    /// </summary>
    public string? Subject { get; set; }

    /// <summary>
    /// 发送人邮箱(可空, 模糊匹配)
    /// </summary>
    public string? From { get; set; }

    /// <summary>
    /// 发送人名称(可空, 模糊匹配)
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 发送开始时间(可空)
    /// </summary>
    public DateTime? SendedTimeStart { get; set; }

    /// <summary>
    /// 发送结束时间(可空)
    /// </summary>
    public DateTime? SendedTimeEnd { get; set; }

    /// <summary>
    /// 是否成功(可空)
    /// </summary>
    public bool? IsSuccess { get; set; }
}

/// <summary>
/// 分页获取邮件列表处理器
/// </summary>
[TransientService]
public sealed class GetPageEmailsQueryHandler : IQueryHandler<GetPageEmailsQuery, PagedResultDto<EmailDto>>
{
    private readonly IEmailQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">邮件查询服务</param>
    public GetPageEmailsQueryHandler(IEmailQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<EmailDto>> HandleAsync(GetPageEmailsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
