using MXERP.Application.Security;
using MXERP.Domain.Users;
using Snow.Authorization.Permissions;
using Snow.Users;

namespace MXERP.Infrastructure.Security;

/// <summary>
/// 服务端权限检查器: 按当前用户实时加载权限, 不依赖访问令牌中的权限声明。
/// <para>权限数据只在当前 Scoped 请求内复用; 不跨请求缓存, 权限变更后的新请求立即使用最新数据。</para>
/// </summary>
public sealed class UserPermissionChecker : IPermissionChecker
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserRepository _userRepository;
    private readonly IUserPermissionLoader _permissionLoader;
    private long? _loadedUserId;
    private UserPermissionData? _loadedPermission;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="currentUser">当前用户</param>
    /// <param name="userRepository">用户仓储</param>
    /// <param name="permissionLoader">权限加载器</param>
    public UserPermissionChecker(
        ICurrentUser currentUser,
        IUserRepository userRepository,
        IUserPermissionLoader permissionLoader)
    {
        _currentUser = currentUser;
        _userRepository = userRepository;
        _permissionLoader = permissionLoader;
    }

    /// <inheritdoc />
    public async Task<bool> IsGrantedAsync(string permissionName, CancellationToken cancellationToken = default)
    {
        long? userId = _currentUser.Id;
        if (!userId.HasValue)
        {
            return false;
        }

        if (_loadedUserId != userId)
        {
            User? user = await _userRepository.GetWithDetailsAsync(userId.Value, cancellationToken);
            _loadedPermission = user is null
                ? null
                : await _permissionLoader.LoadAsync(user, cancellationToken);
            _loadedUserId = userId;
        }

        if (_loadedPermission is null)
        {
            return false;
        }

        return _loadedPermission.SuperAdmin
            || _loadedPermission.Licenses.Any(license =>
                license is "*" or "*:*:*"
                || string.Equals(license, permissionName, StringComparison.Ordinal));
    }
}
