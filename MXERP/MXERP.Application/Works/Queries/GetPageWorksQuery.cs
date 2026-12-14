using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Works.Queries;

/// <summary>
/// 分页获取工作列表
/// </summary>
/// <remarks>
/// <para>type 决定数据范围, 与 Java 侧 WorkQueryMapper.getPage 一致:</para>
/// <para>ToDo: 当前任务分配人包含当前用户; Done: 当前用户处理过的工作; 其他: 当前用户创建的。</para>
/// </remarks>
public sealed class GetPageWorksQuery : PagedResultRequestDto, IQuery<PagedResultDto<WorkDto>>
{
    /// <summary>
    /// 类型
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// 状态(可空)
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// 工作名称(可空)
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 业务类型(可空)
    /// </summary>
    public string? BusinessType { get; set; }

    /// <summary>
    /// 业务编号(可空)
    /// </summary>
    public string? BusinessNumber { get; set; }

    /// <summary>
    /// 创建开始时间(可空)
    /// </summary>
    public DateTime? CreationTimeStart { get; set; }

    /// <summary>
    /// 创建结束时间(可空)
    /// </summary>
    public DateTime? CreationTimeEnd { get; set; }
}

/// <summary>
/// 分页获取工作列表处理器
/// </summary>
[TransientService]
public sealed class GetPageWorksQueryHandler : IQueryHandler<GetPageWorksQuery, PagedResultDto<WorkDto>>
{
    private readonly IWorkQueryService _workQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="workQueryService">工作查询服务</param>
    public GetPageWorksQueryHandler(IWorkQueryService workQueryService)
    {
        _workQueryService = workQueryService;
    }

    /// <summary>
    /// 处理
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public Task<PagedResultDto<WorkDto>> HandleAsync(GetPageWorksQuery query, CancellationToken cancellationToken = default)
    {
        return _workQueryService.GetPageAsync(query, cancellationToken);
    }
}
