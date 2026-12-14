using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Diameters.Queries;

/// <summary>
/// 查询所有直径列表(对应 Java 的 GetDiametersQuery)
/// </summary>
public sealed class GetDiametersQuery : IQuery<List<DiameterDto>>
{
}

/// <summary>
/// 查询所有直径列表处理器
/// </summary>
[TransientService]
public sealed class GetDiametersQueryHandler : IQueryHandler<GetDiametersQuery, List<DiameterDto>>
{
    private readonly IDiameterQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">直径查询服务</param>
    public GetDiametersQueryHandler(IDiameterQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<DiameterDto>> HandleAsync(GetDiametersQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
