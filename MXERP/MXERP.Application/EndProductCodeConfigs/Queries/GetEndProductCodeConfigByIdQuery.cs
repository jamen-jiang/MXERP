using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.EndProductCodeConfigs.Queries;

/// <summary>
/// 按Id查询成品代码配置(对应 Java 的 GetEndProductCodeConfigByIdQuery)
/// </summary>
public sealed class GetEndProductCodeConfigByIdQuery : IQuery<EndProductCodeConfigDto>
{
    /// <summary>
    /// 构造器: 供模型绑定使用
    /// </summary>
    public GetEndProductCodeConfigByIdQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">配置Id</param>
    public GetEndProductCodeConfigByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 配置Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 按Id查询成品代码配置处理器
/// </summary>
[TransientService]
public sealed class GetEndProductCodeConfigByIdQueryHandler : IQueryHandler<GetEndProductCodeConfigByIdQuery, EndProductCodeConfigDto>
{
    private readonly IEndProductCodeConfigQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">成品代码配置查询服务</param>
    public GetEndProductCodeConfigByIdQueryHandler(IEndProductCodeConfigQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<EndProductCodeConfigDto> HandleAsync(GetEndProductCodeConfigByIdQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("成品代码配置不存在!");
    }
}
