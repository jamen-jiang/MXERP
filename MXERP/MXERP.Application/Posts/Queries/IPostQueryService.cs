using Snow.Application.Dtos;

namespace MXERP.Application.Posts.Queries;

/// <summary>
/// 岗位查询服务接口: 对应 Java 侧 PostQueryService
/// </summary>
/// <remarks>
/// 缓存挂在控制器动作上(对应 Java 侧 @Cacheable/@CacheEvict 的位置), 接口与实现都不带缓存注解。
/// </remarks>
public interface IPostQueryService
{
    /// <summary>
    /// 按Id查询岗位(含公司/部门/职级与角色列表)
    /// </summary>
    /// <param name="id">岗位Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>岗位, 不存在返回 null</returns>
    Task<PostDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询所有岗位(含公司/部门/职级与角色列表)
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>岗位列表</returns>
    Task<List<PostDto>> GetListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询岗位(含公司/部门/职级与角色列表)
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<PostDto>> GetPageAsync(GetPagePostsQuery query, CancellationToken cancellationToken = default);
}
