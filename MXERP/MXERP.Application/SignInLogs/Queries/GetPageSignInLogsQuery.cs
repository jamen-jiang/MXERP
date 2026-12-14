using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SignInLogs.Queries;

/// <summary>
/// 分页查询登录日志列表: 分页字段来自 <see cref="PagedResultRequestDto"/>(pageIndex / pageSize, 页码从 1 开始)
/// </summary>
public sealed class GetPageSignInLogsQuery : PagedResultRequestDto, IQuery<PagedResultDto<SignInLogDto>>
{
    /// <summary>
    /// 类型(可空, 等值匹配)
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// 用户账号(可空, 模糊匹配)
    /// </summary>
    public string? UserCode { get; set; }

    /// <summary>
    /// 用户名称(可空, 模糊匹配)
    /// </summary>
    public string? UserName { get; set; }

    /// <summary>
    /// 开始时间(可空, 下界: StartedTime &gt;= 该值)
    /// </summary>
    public DateTime? StartedTime { get; set; }

    /// <summary>
    /// 结束时间(可空, 上界: StartedTime &lt;= 该值)
    /// </summary>
    public DateTime? EndedTime { get; set; }

    /// <summary>
    /// 是否成功(可空, 等值匹配)
    /// </summary>
    public bool? IsSuccess { get; set; }
}

/// <summary>
/// 分页查询登录日志列表查询处理器
/// </summary>
[TransientService]
public sealed class GetPageSignInLogsQueryHandler : IQueryHandler<GetPageSignInLogsQuery, PagedResultDto<SignInLogDto>>
{
    private readonly ISignInLogQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">登录日志查询服务</param>
    public GetPageSignInLogsQueryHandler(ISignInLogQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<SignInLogDto>> HandleAsync(GetPageSignInLogsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}

