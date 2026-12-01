using Snow.Application.Dtos;

namespace MXERP.Application.Positions.Queries;

/// <summary>
/// 仓位查询服务接口: 对应 Java 侧 PositionQueryService
/// </summary>
/// <remarks>
/// 缓存挂在控制器动作上(对应 Java 侧 @Cacheable/@CacheEvict 的位置), 接口与实现都不带缓存注解。
/// </remarks>
public interface IPositionQueryService
{
    /// <summary>
    /// 按Id查询仓位
    /// </summary>
    /// <param name="id">仓位Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>仓位, 不存在返回 null</returns>
    Task<PositionDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询所有仓位
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>仓位列表</returns>
    Task<List<PositionDto>> GetListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询仓位
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<PositionDto>> GetPageAsync(GetPagePositionsQuery query, CancellationToken cancellationToken = default);
}
