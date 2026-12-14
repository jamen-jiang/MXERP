using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.ExternalOrderLogs.Queries;

/// <summary>
/// 分页查询外部订单日志列表: 分页字段来自 <see cref="PagedResultRequestDto"/>(pageIndex / pageSize, 页码从 1 开始)
/// </summary>
public sealed class GetPageExternalOrderLogsQuery : PagedResultRequestDto, IQuery<PagedResultDto<ExternalOrderLogDto>>
{
    /// <summary>
    /// 类型(可空, 等值匹配)
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// 用户名(可空, 模糊匹配)
    /// </summary>
    public string? UserName { get; set; }

    /// <summary>
    /// 流水號HK(可空, 模糊匹配)
    /// </summary>
    public string? HKNumber { get; set; }

    /// <summary>
    /// 跟单条码(可空, 模糊匹配)
    /// </summary>
    public string? DocumentaryBarCode { get; set; }

    /// <summary>
    /// 客户单号(可空, 模糊匹配)
    /// </summary>
    public string? CustomerOrderNumber { get; set; }

    /// <summary>
    /// 客户PO号(可空, 模糊匹配)
    /// </summary>
    public string? CustomerPONumber { get; set; }

    /// <summary>
    /// 公司订单编号(可空, 模糊匹配)
    /// </summary>
    public string? OrderRef { get; set; }

    /// <summary>
    /// 客户流水号(可空, 模糊匹配)
    /// </summary>
    public string? CustomerSerialNumber { get; set; }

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
/// 分页查询外部订单日志列表查询处理器
/// </summary>
[TransientService]
public sealed class GetPageExternalOrderLogsQueryHandler : IQueryHandler<GetPageExternalOrderLogsQuery, PagedResultDto<ExternalOrderLogDto>>
{
    private readonly IExternalOrderLogQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">外部订单日志查询服务</param>
    public GetPageExternalOrderLogsQueryHandler(IExternalOrderLogQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<ExternalOrderLogDto>> HandleAsync(GetPageExternalOrderLogsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
