using Snow.Application.Dtos;

namespace MXERP.Application.Users.Queries;

/// <summary>
/// 用户查询服务接口: 对应 Java 侧 UserQueryService
/// </summary>
public interface IUserQueryService
{
    /// <summary>
    /// 按Id查询用户(含岗位与角色)
    /// </summary>
    /// <param name="id">用户Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户, 不存在返回 null</returns>
    Task<UserDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按账号查询用户(含岗位与角色)
    /// </summary>
    /// <param name="userName">账号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>用户, 不存在返回 null</returns>
    Task<UserDto?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询用户(含岗位与角色)
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<UserDto>> GetPageAsync(GetPageUsersQuery query, CancellationToken cancellationToken = default);
}
