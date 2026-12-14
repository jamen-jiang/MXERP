using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.ExternalRetailOrderTrackings.Queries;

/// <summary>
/// 分页查询外部散镜订单跟踪
/// </summary>
public sealed class GetPageExternalRetailOrderTrackingsQuery : PagedResultRequestDto, IQuery<PagedResultDto<ExternalRetailOrderTrackingDto>>
{
    /// <summary>
    /// 外部散镜订单号(模糊匹配, 可空)
    /// </summary>
    public string? ExternalRetailOrderNumber { get; set; }

    /// <summary>
    /// 员工Id(可空)
    /// </summary>
    public long? EmployeeId { get; set; }

    /// <summary>
    /// 出部门Id(可空)
    /// </summary>
    public long? OutDepartmentId { get; set; }

    /// <summary>
    /// 入部门Id(可空)
    /// </summary>
    public long? InDepartmentId { get; set; }

    /// <summary>
    /// 工序Id(可空)
    /// </summary>
    public long? WorkStepId { get; set; }

    /// <summary>
    /// 原因(精确匹配, 可空)
    /// </summary>
    public string? Reason { get; set; }

    /// <summary>
    /// 创建时间起(可空)
    /// </summary>
    public DateTime? CreationTimeStart { get; set; }

    /// <summary>
    /// 创建时间止(可空)
    /// </summary>
    public DateTime? CreationTimeEnd { get; set; }
}

/// <summary>
/// 分页查询外部散镜订单跟踪处理器
/// </summary>
[TransientService]
public sealed class GetPageExternalRetailOrderTrackingsQueryHandler : IQueryHandler<GetPageExternalRetailOrderTrackingsQuery, PagedResultDto<ExternalRetailOrderTrackingDto>>
{
    private readonly IExternalRetailOrderTrackingQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">查询服务</param>
    public GetPageExternalRetailOrderTrackingsQueryHandler(IExternalRetailOrderTrackingQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<ExternalRetailOrderTrackingDto>> HandleAsync(GetPageExternalRetailOrderTrackingsQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
