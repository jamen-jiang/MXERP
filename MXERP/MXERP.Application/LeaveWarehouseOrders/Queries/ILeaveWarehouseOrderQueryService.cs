using Snow.Application.Dtos;

namespace MXERP.Application.LeaveWarehouseOrders.Queries;

/// <summary>
/// 出仓单查询服务
/// </summary>
public interface ILeaveWarehouseOrderQueryService
{
    /// <summary>
    /// 按Id获取出仓单(含明细)
    /// </summary>
    /// <param name="id">出仓单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出仓单</returns>
    Task<LeaveWarehouseOrderDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按Id列表获取出仓单(含明细)
    /// </summary>
    /// <param name="ids">出仓单Id列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出仓单列表</returns>
    Task<List<LeaveWarehouseOrderDto>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取出仓单项列表
    /// </summary>
    /// <param name="id">出仓单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出仓单项列表</returns>
    Task<List<LeaveWarehouseOrderItemDto>> GetItemListAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询出仓单
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<LeaveWarehouseOrderDto>> GetPageAsync(GetPageLeaveWarehouseOrdersQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询出仓单项
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<LeaveWarehouseOrderItemExpandedDto>> GetPageItemsAsync(GetPageLeaveWarehouseOrderItemsQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 构建对账单
    /// </summary>
    /// <param name="month">月份(yyyy-MM)</param>
    /// <param name="customerGroupId">客户组Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>对账单; 无数据返回 null</returns>
    Task<StatementBillDto?> BuildStatementBillAsync(string month, long customerGroupId, CancellationToken cancellationToken = default);
}
