using Snow.Application.Dtos;

namespace MXERP.Application.LeaveStockOrders.Queries;

/// <summary>
/// 出库单查询服务(对应 Java LeaveStockOrderQueryService)
/// </summary>
public interface ILeaveStockOrderQueryService
{
    /// <summary>
    /// 按Id或单号查询(两者都传时命中任一即可)
    /// </summary>
    /// <param name="id">出库单Id(可空)</param>
    /// <param name="number">出库单号(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出库单(可空)</returns>
    Task<LeaveStockOrderDto?> GetByIdOrNumberAsync(long? id, string? number, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按Id列表查询
    /// </summary>
    /// <param name="ids">Id列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出库单列表</returns>
    Task<List<LeaveStockOrderDto>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按出库单Id获取产品项列表
    /// </summary>
    /// <param name="leaveStockOrderId">出库单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>产品项列表</returns>
    Task<List<LeaveStockOrderItemDto>> GetItemListAsync(long leaveStockOrderId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按月份统计产品用量
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="spuId">产品Id(可空)</param>
    /// <param name="warehouseId">仓库Id(可空)</param>
    /// <param name="types">业务类型集合(为空不过滤)</param>
    /// <param name="startDate">开始日期(含)</param>
    /// <param name="endDate">结束日期(不含)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>月度用量列表</returns>
    Task<List<SpuUsageMonthItemDto>> GetUsageByMonthAsync(string productType, long? spuId, long? warehouseId, IReadOnlyCollection<string> types, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<LeaveStockOrderDto>> GetPageAsync(GetPageLeaveStockOrdersQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按波次号/客户代码/快递单号/出库批次号取分拣数据
    /// </summary>
    /// <param name="waveCode">波次号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分拣数据列表</returns>
    Task<List<SortingDataDto>> GetSortingDataAsync(string waveCode, CancellationToken cancellationToken = default);
}
