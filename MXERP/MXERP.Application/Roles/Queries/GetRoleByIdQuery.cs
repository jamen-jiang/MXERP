using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Roles.Queries;

/// <summary>
/// 按Id查询角色(对应 Java 的 GetRoleByIdQuery)
/// </summary>
public sealed class GetRoleByIdQuery : IQuery<RoleDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">角色Id</param>
    public GetRoleByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 角色Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id查询角色处理器
/// </summary>
[TransientService]
public sealed class GetRoleByIdQueryHandler : IQueryHandler<GetRoleByIdQuery, RoleDto>
{
    private readonly IRoleQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">角色查询服务</param>
    public GetRoleByIdQueryHandler(IRoleQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<RoleDto> HandleAsync(GetRoleByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken) ?? throw new UserFriendlyException("角色不存在!");
    }
}
