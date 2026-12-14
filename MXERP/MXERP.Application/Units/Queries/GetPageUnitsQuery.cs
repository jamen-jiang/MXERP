using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Units.Queries;

/// <summary>
/// 分页查询单位列表(对应 Java 的 GetPageUnitsQuery)
/// </summary>
public sealed class GetPageUnitsQuery : PagedResultRequestDto, IQuery<PagedResultDto<UnitDto>>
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
/// 分页查询单位列表处理器
/// </summary>
[TransientService]
public sealed class GetPageUnitsQueryHandler : IQueryHandler<GetPageUnitsQuery, PagedResultDto<UnitDto>>
{
    private readonly IUnitQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">单位查询服务</param>
    public GetPageUnitsQueryHandler(IUnitQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<UnitDto>> HandleAsync(GetPageUnitsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
