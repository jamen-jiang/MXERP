using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Apps.Queries;

/// <summary>
/// 全部应用查询(下拉框与列表页共用, 对应 Java 的 GetAppsQuery)
/// </summary>
public sealed class GetAppsQuery : IQuery<List<AppDto>>
{
}

/// <summary>
/// 全部应用查询处理器
/// </summary>
[TransientService]
public sealed class GetAppsQueryHandler : IQueryHandler<GetAppsQuery, List<AppDto>>
{
    private readonly IAppQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">应用查询服务</param>
    public GetAppsQueryHandler(IAppQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<AppDto>> HandleAsync(GetAppsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
