using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Attributes.Queries;

/// <summary>
/// 全部属性查询(下拉框用)
/// </summary>
public sealed class GetAttributesQuery : IQuery<List<AttributeDto>>
{
}

/// <summary>
/// 全部属性查询处理器
/// <para>缓存挂在控制器动作上(对应 Java 侧 @Cacheable 的位置), 这一层不缓存。</para>
/// </summary>
[TransientService]
public sealed class GetAttributesQueryHandler : IQueryHandler<GetAttributesQuery, List<AttributeDto>>
{
    private readonly IAttributeQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">属性查询服务</param>
    public GetAttributesQueryHandler(IAttributeQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<AttributeDto>> HandleAsync(GetAttributesQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
