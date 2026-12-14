using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Positions.Queries;

/// <summary>
/// 分页查询仓位列表(对应 Java 的 GetPagePositionsQuery)
/// </summary>
public sealed class GetPagePositionsQuery : PagedResultRequestDto, IQuery<PagedResultDto<PositionDto>>
{
    /// <summary>
    /// 代码
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// 名称
    /// </summary>
    public string? Name { get; set; }
}

/// <summary>
/// 分页查询仓位列表处理器
/// </summary>
[TransientService]
public sealed class GetPagePositionsQueryHandler : IQueryHandler<GetPagePositionsQuery, PagedResultDto<PositionDto>>
{
    private readonly IPositionQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">仓位查询服务</param>
    public GetPagePositionsQueryHandler(IPositionQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<PositionDto>> HandleAsync(GetPagePositionsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
