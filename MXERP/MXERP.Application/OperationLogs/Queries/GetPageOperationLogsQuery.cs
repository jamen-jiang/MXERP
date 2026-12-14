using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.OperationLogs.Queries;

/// <summary>
/// 分页查询操作日志列表: 分页字段来自 <see cref="PagedResultRequestDto"/>(pageIndex / pageSize, 页码从 1 开始)
/// </summary>
public sealed class GetPageOperationLogsQuery : PagedResultRequestDto, IQuery<PagedResultDto<OperationLogDto>>
{
    /// <summary>
    /// TraceId(可空, 等值匹配)
    /// </summary>
    public string? TraceId { get; set; }

    /// <summary>
    /// 用户名(可空, 模糊匹配)
    /// </summary>
    public string? UserName { get; set; }

    /// <summary>
    /// 接口模块(可空, 模糊匹配)
    /// </summary>
    public string? ApiModule { get; set; }

    /// <summary>
    /// 接口名称(可空, 模糊匹配)
    /// </summary>
    public string? ApiName { get; set; }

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
/// 分页查询操作日志列表查询处理器
/// </summary>
[TransientService]
public sealed class GetPageOperationLogsQueryHandler : IQueryHandler<GetPageOperationLogsQuery, PagedResultDto<OperationLogDto>>
{
    private readonly IOperationLogQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">操作日志查询服务</param>
    public GetPageOperationLogsQueryHandler(IOperationLogQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<OperationLogDto>> HandleAsync(GetPageOperationLogsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}

