using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Roles.Queries;

/// <summary>
/// 分页查询角色列表(对应 Java 的 GetPageRolesQuery extends PageRequestWithUnique&lt;Long&gt;)
/// </summary>
/// <remarks>Java 侧 RoleQueryMapper.xml 的 getPage 只消费 name, <see cref="UniqueValues"/> 仅为对齐请求契约而保留。</remarks>
public sealed class GetPageRolesQuery : PagedResultRequestDto, IQuery<PagedResultDto<RoleDto>>
{
    /// <summary>
    /// 角色名称
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 唯一值列表(Java 侧 Mapper 未消费)
    /// </summary>
    public List<long>? UniqueValues { get; set; }
}

/// <summary>
/// 分页查询角色列表处理器
/// </summary>
[TransientService]
public sealed class GetPageRolesQueryHandler : IQueryHandler<GetPageRolesQuery, PagedResultDto<RoleDto>>
{
    private readonly IRoleQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">角色查询服务</param>
    public GetPageRolesQueryHandler(IRoleQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<RoleDto>> HandleAsync(GetPageRolesQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
