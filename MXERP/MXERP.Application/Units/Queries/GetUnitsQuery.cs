using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Units.Queries;

/// <summary>
/// 查询所有单位列表(对应 Java 的 GetUnitsQuery)
/// </summary>
public sealed class GetUnitsQuery : IQuery<List<UnitDto>>
{
}

/// <summary>
/// 查询所有单位列表处理器
/// </summary>
[TransientService]
public sealed class GetUnitsQueryHandler : IQueryHandler<GetUnitsQuery, List<UnitDto>>
{
    private readonly IUnitQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">单位查询服务</param>
    public GetUnitsQueryHandler(IUnitQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<UnitDto>> HandleAsync(GetUnitsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
