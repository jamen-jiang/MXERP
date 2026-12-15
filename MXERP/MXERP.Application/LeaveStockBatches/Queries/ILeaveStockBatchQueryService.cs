using Snow.Application.Dtos;

namespace MXERP.Application.LeaveStockBatches.Queries;

/// <summary>
/// 出库批次查询服务
/// </summary>
public interface ILeaveStockBatchQueryService
{
    /// <summary>
    /// 按Id查询出库批次(不存在抛异常)
    /// </summary>
    /// <param name="id">出库批次Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出库批次</returns>
    Task<LeaveStockBatchDto> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按出库批次号查询(不存在抛异常)
    /// </summary>
    /// <param name="number">出库批次号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出库批次</returns>
    Task<LeaveStockBatchDto> GetByNumberAsync(
        string number,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// 按Id列表查询(含明细/工序/跟踪)
    /// </summary>
    /// <param name="ids">出库批次Id列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出库批次列表</returns>
    Task<List<LeaveStockBatchDto>> GetListByIdsAsync(
        IEnumerable<long> ids,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// 按出库批次号或关联客户PO号查询(不含已取消)
    /// </summary>
    /// <param name="number">出库批次号 / 关联客户PO号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出库批次列表</returns>
    Task<List<LeaveStockBatchDto>> GetByNumberOrCustomerPONumberAsync(
        string number,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// 按出库批次Id查询产品明细
    /// </summary>
    /// <param name="leaveStockBatchId">出库批次Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>产品明细列表</returns>
    Task<List<LeaveStockBatchSpuDto>> GetSpuListAsync(
        long leaveStockBatchId,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// 按出库批次Id查询产品明细
    /// </summary>
    /// <param name="leaveStockBatchId">出库批次Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>产品明细列表</returns>
    Task<List<LeaveStockBatchItemDto>> GetItemListAsync(
        long leaveStockBatchId,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// 按关联查询出库批次列表(不含已取消)
    /// </summary>
    /// <param name="relationType">关联类型</param>
    /// <param name="relationId">关联Id</param>
    /// <param name="relationItemId">关联项Id(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出库批次列表</returns>
    Task<List<LeaveStockBatchDto>> GetListByRelationAsync(
        string relationType,
        long relationId,
        long? relationItemId,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// 按单号查询出库批次列表(含散镜订单回退)
    /// </summary>
    /// <param name="number">单号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出库批次列表</returns>
    Task<List<LeaveStockBatchDto>> GetListByNumberAsync(
        string number,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// 按单号查询可开单列表(含散镜订单回退)
    /// </summary>
    /// <param name="number">单号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>可开单列表</returns>
    Task<List<LeaveStockBatchBillDto>> GetBillsByNumberAsync(
        string number,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// 分页查询可开单列表
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<LeaveStockBatchBillDto>> GetPageBillsAsync(
        GetPageLeaveStockBatchBillsQuery query,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// 分页查询出库批次
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<LeaveStockBatchDto>> GetPageAsync(
        GetPageLeaveStockBatchsQuery query,
        CancellationToken cancellationToken = default
    );
}
