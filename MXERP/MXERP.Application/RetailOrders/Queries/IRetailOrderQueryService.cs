using Snow.Application.Dtos;

namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// 散镜订单查询服务
/// </summary>
public interface IRetailOrderQueryService
{
    /// <summary>
    /// 按Id查询散镜订单(含跟踪与审计日志)
    /// </summary>
    /// <param name="id">散镜订单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>散镜订单, 不存在抛 UserFriendlyException</returns>
    Task<RetailOrderDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按单号查询散镜订单(含跟踪与审计日志)
    /// </summary>
    /// <param name="number">散镜订单号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>散镜订单, 不存在抛 UserFriendlyException</returns>
    Task<RetailOrderDto?> GetByNumberAsync(string number, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按单号查询可出库的散镜订单(状态必须是待发货)
    /// </summary>
    /// <param name="number">散镜订单号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>散镜订单</returns>
    Task<RetailOrderDto?> GetCanLeaveStockByNumberAsync(string number, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按Id集合查询散镜订单列表(含跟踪与审计日志, 供导出用)
    /// </summary>
    /// <param name="ids">散镜订单Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>散镜订单列表</returns>
    Task<List<RetailOrderDto>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询散镜订单
    /// </summary>
    /// <param name="query">分页查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<RetailOrderDto>> GetPageAsync(GetPageRetailOrdersQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取当日来单量(按公司组别统计)
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>来单量列表</returns>
    Task<List<EveryDayOrderQtyDto>> GetEveryDayQtyAsync(CancellationToken cancellationToken = default);
}
