using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Roles.Queries;

/// <summary>
/// 查询所有角色列表(对应 Java 的 GetRolesQuery)
/// </summary>
public sealed class GetRolesQuery : IQuery<List<RoleDto>>
{
}

/// <summary>
/// 查询所有角色列表处理器
/// </summary>
[TransientService]
public sealed class GetRolesQueryHandler : IQueryHandler<GetRolesQuery, List<RoleDto>>
{
    private readonly IRoleQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">角色查询服务</param>
    public GetRolesQueryHandler(IRoleQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<RoleDto>> HandleAsync(GetRolesQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
