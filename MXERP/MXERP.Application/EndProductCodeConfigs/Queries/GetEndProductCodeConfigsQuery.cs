using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.EndProductCodeConfigs.Queries;

/// <summary>
/// 查询全部成品代码配置(对应 Java 的 getList: 按分类、排序、Id 升序)
/// </summary>
public sealed class GetEndProductCodeConfigsQuery : IQuery<List<EndProductCodeConfigDto>>
{
}

/// <summary>
/// 查询全部成品代码配置处理器
/// </summary>
[TransientService]
public sealed class GetEndProductCodeConfigsQueryHandler : IQueryHandler<GetEndProductCodeConfigsQuery, List<EndProductCodeConfigDto>>
{
    private readonly IEndProductCodeConfigQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">成品代码配置查询服务</param>
    public GetEndProductCodeConfigsQueryHandler(IEndProductCodeConfigQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<EndProductCodeConfigDto>> HandleAsync(GetEndProductCodeConfigsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
