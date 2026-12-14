using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Emails.Queries;

/// <summary>
/// 按Id获取邮件
/// </summary>
public sealed class GetEmailByIdQuery : IQuery<EmailDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetEmailByIdQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">邮件Id</param>
    public GetEmailByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 邮件Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 按Id获取邮件处理器
/// </summary>
[TransientService]
public sealed class GetEmailByIdQueryHandler : IQueryHandler<GetEmailByIdQuery, EmailDto>
{
    private readonly IEmailQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">邮件查询服务</param>
    public GetEmailByIdQueryHandler(IEmailQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<EmailDto> HandleAsync(GetEmailByIdQuery query, CancellationToken cancellationToken)
    {
        EmailDto? response = await _queryService.GetByIdAsync(query.Id, cancellationToken);

        return response ?? throw new UserFriendlyException("邮件不存在!");
    }
}
