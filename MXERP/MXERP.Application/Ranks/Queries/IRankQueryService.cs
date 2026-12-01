namespace MXERP.Application.Ranks.Queries;

/// <summary>
/// 职级查询服务接口: 对应 Java 侧 RankQueryService
/// </summary>
/// <remarks>
/// 缓存挂在控制器动作上(对应 Java 侧 @Cacheable/@CacheEvict 的位置), 接口与实现都不带缓存注解。
/// </remarks>
public interface IRankQueryService
{
    /// <summary>
    /// 按Id查询职级
    /// </summary>
    /// <param name="id">职级Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>职级, 不存在返回 null</returns>
    Task<RankDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询所有职级
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>职级列表</returns>
    Task<List<RankDto>> GetListAsync(CancellationToken cancellationToken = default);
}
