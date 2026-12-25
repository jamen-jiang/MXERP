using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SpecAttributes.Queries;

/// <summary>
/// 全部属性查询(下拉框用)
/// </summary>
public sealed class GetSpecAttributesQuery : IQuery<List<SpecAttributeDto>>
{
}

/// <summary>
/// 全部属性查询处理器
/// <para>缓存挂在控制器动作上(对应 Java 侧 @Cacheable 的位置), 这一层不缓存。</para>
/// </summary>
[TransientService]
public sealed class GetSpecAttributesQueryHandler : IQueryHandler<GetSpecAttributesQuery, List<SpecAttributeDto>>
{
    private readonly ISpecAttributeQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">属性查询服务</param>
    public GetSpecAttributesQueryHandler(ISpecAttributeQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<SpecAttributeDto>> HandleAsync(GetSpecAttributesQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
