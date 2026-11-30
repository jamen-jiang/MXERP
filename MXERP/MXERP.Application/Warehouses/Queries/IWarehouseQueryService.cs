using Snow.Application.Dtos;

namespace MXERP.Application.Warehouses.Queries;

/// <summary>
/// 仓库查询服务: 与 Java 侧 WarehouseQueryService 一致 —— 接口在应用层, 实现(EF 查询)在基础设施层
/// </summary>
public interface IWarehouseQueryService
{
    /// <summary>
    /// 按Id取仓库
    /// </summary>
    /// <param name="id">仓库Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>仓库, 不存在为 null</returns>
    Task<WarehouseDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 仓库全量列表(Java 侧无排序条件)
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>仓库列表</returns>
    Task<List<WarehouseDto>> GetListAsync(GetWarehousesQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<WarehouseDto>> GetPageAsync(GetPageWarehousesQuery query, CancellationToken cancellationToken = default);
}
