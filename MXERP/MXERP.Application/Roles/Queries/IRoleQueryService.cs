using Snow.Application.Dtos;

namespace MXERP.Application.Roles.Queries;

/// <summary>
/// 角色查询服务接口: 对应 Java 侧 RoleQueryService
/// </summary>
/// <remarks>
/// 缓存挂在控制器动作上(对应 Java 侧 @Cacheable/@CacheEvict 的位置), 接口与实现都不带缓存注解。
/// </remarks>
public interface IRoleQueryService
{
    /// <summary>
    /// 按Id查询角色
    /// </summary>
    /// <param name="id">角色Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>角色, 不存在返回 null</returns>
    Task<RoleDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询所有角色
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>角色列表</returns>
    Task<List<RoleDto>> GetListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询角色
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<RoleDto>> GetPageAsync(GetPageRolesQuery query, CancellationToken cancellationToken = default);
}
