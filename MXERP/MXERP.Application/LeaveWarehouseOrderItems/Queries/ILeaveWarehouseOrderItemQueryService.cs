using Snow.Application.Dtos;

namespace MXERP.Application.LeaveWarehouseOrderItems.Queries;

/// <summary>
/// 出仓单项查询服务
/// </summary>
public interface ILeaveWarehouseOrderItemQueryService
{
    /// <summary>
    /// 分页查询出仓单项
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<LeaveWarehouseOrderItemExpandedDto>> GetPageAsync(
        GetPageLeaveWarehouseOrderItemsQuery query,
        CancellationToken cancellationToken = default
    );
}
