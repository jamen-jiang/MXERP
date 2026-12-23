using Snow.Application.Dtos;

namespace MXERP.Application.LeaveStockBatchItems.Queries;

/// <summary>
/// 出库批次项查询服务
/// </summary>
public interface ILeaveStockBatchItemQueryService
{
    /// <summary>
    /// 分页查询出库批次项
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<LeaveStockBatchItemExpandedDto>> GetPageAsync(
        GetPageLeaveStockBatchItemsQuery query,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// 按唯一键查询出库批次项
    /// </summary>
    /// <param name="uniqueKeys">唯一键集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出库批次项列表</returns>
    Task<List<LeaveStockBatchItemExpandedDto>> GetListByUniqueKeysAsync(
        IReadOnlyCollection<string> uniqueKeys,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// 按单号查询可开单的出库批次项
    /// </summary>
    /// <param name="number">出库批次号或散镜订单号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出库批次项列表</returns>
    Task<List<LeaveStockBatchItemExpandedDto>> GetByNumberAsync(
        string number,
        CancellationToken cancellationToken = default
    );
}
