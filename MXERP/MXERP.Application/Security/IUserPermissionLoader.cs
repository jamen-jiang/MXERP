using MXERP.Domain.Users;

namespace MXERP.Application.Security;

/// <summary>
/// 用户权限加载器(对应 Java 的 UserPermissionLoader): 由用户 -> 岗位 -> 部门/职级 -> 权限 逐层展开
/// </summary>
public interface IUserPermissionLoader
{
    /// <summary>
    /// 加载指定用户的权限数据
    /// </summary>
    /// <param name="user">用户实体(需带 UserRoles / UserPosts)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>权限数据</returns>
    Task<UserPermissionData> LoadAsync(User user, CancellationToken cancellationToken = default);
}
