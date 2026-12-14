using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.EndProductCodeConfigs.Queries;

/// <summary>
/// 分页查询成品代码配置: 分页字段来自 <see cref="PagedResultRequestDto"/>(pageIndex / pageSize, 页码从 1 开始)
/// </summary>
public sealed class GetPageEndProductCodeConfigsQuery : PagedResultRequestDto, IQuery<PagedResultDto<EndProductCodeConfigDto>>
{
    /// <summary>
    /// 分类(Total / Inactive, 可空, 等值匹配)
    /// </summary>
    public string? Category { get; set; }

    /// <summary>
    /// 产品Id(可空, 等值匹配)
    /// </summary>
    public long? SpuId { get; set; }

    /// <summary>
    /// 度数类型(+/- 或 -/-, 可空, 等值匹配)
    /// </summary>
    public string? DegreesType { get; set; }
}

/// <summary>
/// 分页查询成品代码配置处理器
/// </summary>
[TransientService]
public sealed class GetPageEndProductCodeConfigsQueryHandler : IQueryHandler<GetPageEndProductCodeConfigsQuery, PagedResultDto<EndProductCodeConfigDto>>
{
    private readonly IEndProductCodeConfigQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">成品代码配置查询服务</param>
    public GetPageEndProductCodeConfigsQueryHandler(IEndProductCodeConfigQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<EndProductCodeConfigDto>> HandleAsync(GetPageEndProductCodeConfigsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
