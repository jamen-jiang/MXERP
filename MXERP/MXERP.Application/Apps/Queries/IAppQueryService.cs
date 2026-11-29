namespace MXERP.Application.Apps.Queries;

/// <summary>
/// 应用查询服务: 与 Java 侧 AppQueryService 一致 —— 接口在应用层, 实现(EF 查询)在基础设施层
/// <para>缓存挂在控制器动作上(对应 Java 侧 @Cacheable/@CacheEvict 的位置), 接口与实现都不带缓存注解。</para>
/// </summary>
public interface IAppQueryService
{
    /// <summary>
    /// 按Id取应用
    /// </summary>
    /// <param name="id">应用Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>应用, 不存在为 null</returns>
    Task<AppDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按Id集合取应用
    /// </summary>
    /// <param name="ids">应用Id集合, 为空时返回空列表(对应 Java Mapper 的 AND 1 = 0)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>应用列表</returns>
    Task<List<AppDto>> GetListByIdsAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken = default);

    /// <summary>
    /// 全部应用(按 Sort 升序)
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>应用列表</returns>
    Task<List<AppDto>> GetListAsync(CancellationToken cancellationToken = default);
}
