using MXERP.Application.Security;
using MXERP.Domain.Apps;
using MXERP.Domain.Users;
using Snow.DependencyInjection;
using Snow.Messaging;
using Snow.Users;

namespace MXERP.Application.Apps.Queries;

/// <summary>
/// 查询当前用户的应用与权限标识(对应 Java 的 GetCurrentUserAppsQuery)
/// </summary>
public sealed class GetCurrentUserAppsQuery : IQuery<CurrentUserPermissionDto>
{
}

/// <summary>
/// 查询当前用户的应用与权限标识处理器
/// </summary>
/// <remarks>
/// 对应 Java 侧 GetCurrentUserAppsQueryHandler: 取当前用户可见的应用Id, 过滤掉资源类型, 再带上权限标识。
/// Snow 的 ICurrentUser 不带应用与权限集合, 只能经 IUserPermissionLoader 从用户 -> 岗位 -> 部门/职级 逐层展开。
/// </remarks>
[TransientService]
public sealed class GetCurrentUserAppsQueryHandler : IQueryHandler<GetCurrentUserAppsQuery, CurrentUserPermissionDto>
{
    private readonly IAppQueryService _queryService;
    private readonly ICurrentUser _currentUser;
    private readonly IUserRepository _userRepository;
    private readonly IUserPermissionLoader _permissionLoader;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">应用查询服务</param>
    /// <param name="currentUser">当前用户</param>
    /// <param name="userRepository">用户仓储</param>
    /// <param name="permissionLoader">用户权限加载器</param>
    public GetCurrentUserAppsQueryHandler(IAppQueryService queryService, ICurrentUser currentUser, IUserRepository userRepository, IUserPermissionLoader permissionLoader)
    {
        _queryService = queryService;
        _currentUser = currentUser;
        _userRepository = userRepository;
        _permissionLoader = permissionLoader;
    }

    /// <inheritdoc />
    public async Task<CurrentUserPermissionDto> HandleAsync(GetCurrentUserAppsQuery query, CancellationToken cancellationToken)
    {
        long userId = _currentUser.GetId();
        User? user = await _userRepository.GetWithDetailsAsync(userId, cancellationToken);

        var response = new CurrentUserPermissionDto();
        if (user is null)
        {
            return response;
        }

        UserPermissionData permission = await _permissionLoader.LoadAsync(user, cancellationToken);

        List<AppDto> apps = await _queryService.GetListByIdsAsync(permission.AppIds, cancellationToken);

        response.Apps = apps.Where(x => x.Type != nameof(AppTypeEnum.Resource)).ToList();
        response.Licenses = [.. permission.Licenses];

        return response;
    }
}
