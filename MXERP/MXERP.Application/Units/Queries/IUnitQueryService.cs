using Snow.Application.Dtos;

namespace MXERP.Application.Units.Queries;

/// <summary>
/// 单位查询服务接口: 对应 Java 侧 UnitQueryService
/// </summary>
/// <remarks>
/// 缓存挂在控制器动作上(对应 Java 侧 @Cacheable/@CacheEvict 的位置), 接口与实现都不带缓存注解。
/// </remarks>
public interface IUnitQueryService
{
    /// <summary>
    /// 按Id查询单位
    /// </summary>
    /// <param name="id">单位Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>单位, 不存在返回 null</returns>
    Task<UnitDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询所有单位
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>单位列表</returns>
    Task<List<UnitDto>> GetListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询单位
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<UnitDto>> GetPageAsync(GetPageUnitsQuery query, CancellationToken cancellationToken = default);
}
