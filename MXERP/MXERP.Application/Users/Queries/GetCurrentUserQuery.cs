using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.Users.Queries;

/// <summary>
/// 查询当前登录用户详情(对应 Java 的 GetCurrentUserQuery)
/// </summary>
public sealed class GetCurrentUserQuery : IQuery<UserDto?>
{
}

/// <summary>
/// 查询当前登录用户详情处理器
/// </summary>
/// <remarks>
/// 对应 Java 侧 GetCurrentUserQueryHandler: 从 ICurrentUser 取用户Id, 再走用户查询服务。用户已被删时返回 null。
/// </remarks>
[TransientService]
public sealed class GetCurrentUserQueryHandler : IQueryHandler<GetCurrentUserQuery, UserDto?>
{
    private readonly IUserQueryService _queryService;
    private readonly ICurrentUser _currentUser;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">用户查询服务</param>
    /// <param name="currentUser">当前用户</param>
    public GetCurrentUserQueryHandler(IUserQueryService queryService, ICurrentUser currentUser)
    {
        _queryService = queryService;
        _currentUser = currentUser;
    }

    /// <inheritdoc />
    public Task<UserDto?> HandleAsync(GetCurrentUserQuery query, CancellationToken cancellationToken)
    {
        long userId = _currentUser.GetId();
        return _queryService.GetByIdAsync(userId, cancellationToken);
    }
}
