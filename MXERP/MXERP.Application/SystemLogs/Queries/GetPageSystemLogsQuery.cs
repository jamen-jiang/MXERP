using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SystemLogs.Queries;

/// <summary>
/// 分页获取系统日志列表: 分页字段来自 <see cref="PagedResultRequestDto"/>(pageIndex / pageSize, 页码从 1 开始)
/// </summary>
public sealed class GetPageSystemLogsQuery : PagedResultRequestDto, IQuery<PagedResultDto<SystemLogDto>>
{
    /// <summary>
    /// 级别(可空, 模糊匹配)
    /// </summary>
    public string? Level { get; set; }

    /// <summary>
    /// 记录开始时间(可空, 下界: TimeStamp &gt;= 该值)
    /// </summary>
    public DateTime? TimeStampStart { get; set; }

    /// <summary>
    /// 记录结束时间(可空, 上界: TimeStamp &lt;= 该值)
    /// </summary>
    public DateTime? TimeStampEnd { get; set; }
}

/// <summary>
/// 分页获取系统日志列表查询处理器
/// </summary>
[TransientService]
public sealed class GetPageSystemLogsQueryHandler : IQueryHandler<GetPageSystemLogsQuery, PagedResultDto<SystemLogDto>>
{
    private readonly ISystemLogQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">系统日志查询服务</param>
    public GetPageSystemLogsQueryHandler(ISystemLogQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<SystemLogDto>> HandleAsync(GetPageSystemLogsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
