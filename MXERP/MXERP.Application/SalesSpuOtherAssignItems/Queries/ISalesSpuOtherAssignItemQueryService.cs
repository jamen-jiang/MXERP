using Snow.Application.Dtos;

namespace MXERP.Application.SalesSpuOtherAssignItems.Queries;

/// <summary>
/// 销售产品其他分配项查询服务
/// </summary>
public interface ISalesSpuOtherAssignItemQueryService
{
    /// <summary>
    /// 按Id查询
    /// </summary>
    /// <param name="id">Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>响应(可空), 不存在返回 null</returns>
    Task<SalesSpuOtherAssignItemDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询所有
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>响应列表</returns>
    Task<List<SalesSpuOtherAssignItemDto>> GetListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页响应</returns>
    Task<PagedResultDto<SalesSpuOtherAssignItemDto>> GetPageAsync(GetPageSalesSpuOtherAssignItemsQuery query, CancellationToken cancellationToken = default);
}
