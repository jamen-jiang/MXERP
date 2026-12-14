using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Routings.Queries;

/// <summary>
/// 分页查询工艺路线列表
/// </summary>
public sealed class GetPageRoutingsQuery : PagedResultRequestDto, IQuery<PagedResultDto<RoutingDto>>
{
    /// <summary>
    /// 路线代码(模糊)
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// 路线名称(模糊)
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 是否停用
    /// </summary>
    public bool? Disabled { get; set; }
}

/// <summary>
/// 分页查询工艺路线列表查询处理器
/// </summary>
[TransientService]
public sealed class GetPageRoutingsQueryHandler : IQueryHandler<GetPageRoutingsQuery, PagedResultDto<RoutingDto>>
{
    private readonly IRoutingQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">路线查询服务</param>
    public GetPageRoutingsQueryHandler(IRoutingQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<RoutingDto>> HandleAsync(GetPageRoutingsQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
