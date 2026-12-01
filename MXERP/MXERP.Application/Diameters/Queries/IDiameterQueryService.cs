using Snow.Application.Dtos;

namespace MXERP.Application.Diameters.Queries;

/// <summary>
/// 直径查询服务接口: 对应 Java 侧 DiameterQueryService
/// </summary>
/// <remarks>
/// 缓存挂在控制器动作上(对应 Java 侧 @Cacheable/@CacheEvict 的位置), 接口与实现都不带缓存注解。
/// </remarks>
public interface IDiameterQueryService
{
    /// <summary>
    /// 按Id查询直径
    /// </summary>
    /// <param name="id">直径Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>直径, 不存在返回 null</returns>
    Task<DiameterDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询所有直径
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>直径列表</returns>
    Task<List<DiameterDto>> GetListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询直径
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<DiameterDto>> GetPageAsync(GetPageDiametersQuery query, CancellationToken cancellationToken = default);
}
