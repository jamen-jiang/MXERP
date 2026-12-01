using MXERP.Domain.Common.Contracts;

namespace MXERP.Domain.LeaveStockBatches;

/// <summary>
/// 出库批次领域服务接口
/// </summary>
public interface ILeaveStockBatchDomainService
{
    /// <summary>
    /// 添加跟踪
    /// </summary>
    /// <param name="number">出库批次号</param>
    /// <param name="workStepId">工序Id（可空）</param>
    /// <param name="reason">原因（可空）</param>
    /// <param name="employeeId">员工Id</param>
    /// <param name="inDepartmentId">当前用户关联部门Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出库批次</returns>
    Task<LeaveStockBatch> AddTrackingAsync(string number, long? workStepId, string? reason, long employeeId, long inDepartmentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按出库批次Id同步工序列表
    /// </summary>
    /// <param name="id">出库批次Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出库批次</returns>
    Task<LeaveStockBatch> SyncLeaveStockBatchWorkStepsAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 同步出库批次工序列表
    /// </summary>
    /// <param name="leaveStockBatch">出库批次</param>
    /// <param name="workStepIds">工序Id列表（可空）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    Task SyncLeaveStockBatchWorkStepsAsync(LeaveStockBatch leaveStockBatch, IEnumerable<long>? workStepIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// 从采购批次生成出库批次（按指定Sku明细）
    /// </summary>
    /// <param name="purchaseBatchId">采购批次Id</param>
    /// <param name="remark">备注（可空）</param>
    /// <param name="skuInfos">Sku明细</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出库批次列表</returns>
    Task<List<LeaveStockBatch>> GenerateFromPurchaseBatchAsync(long purchaseBatchId, string? remark, IReadOnlyCollection<SkuInfoData> skuInfos, CancellationToken cancellationToken = default);

    /// <summary>
    /// 从采购批次自动生成出库批次（数据取自采购批次项）
    /// </summary>
    /// <param name="purchaseBatchId">采购批次Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出库批次列表</returns>
    Task<List<LeaveStockBatch>> GenerateFromPurchaseBatchAsync(long purchaseBatchId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 更新出库批次明细的出库数量(含冲销到零的跨聚合校验)
    /// </summary>
    /// <param name="leaveStockBatch">出库批次</param>
    /// <param name="itemId">出库批次项Id</param>
    /// <param name="qty">出库数量增量</param>
    /// <param name="userId">操作人Id</param>
    /// <param name="userName">操作人名称</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    Task UpdateLeaveStockQtyAsync(LeaveStockBatch leaveStockBatch, long itemId, double qty, long userId, string userName, CancellationToken cancellationToken = default);

    /// <summary>
    /// 从已审核申购单生成出库批次
    /// </summary>
    /// <param name="purchaseRequisitionOrderId">申购单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出库批次, 无出库计划时返回 null</returns>
    Task<LeaveStockBatch?> GenerateFromCheckPurchaseRequisitionOrderAsync(long purchaseRequisitionOrderId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 从批量订单项生成出库批次
    /// </summary>
    /// <param name="bulkOrderItemId">批量订单项Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出库批次列表</returns>
    Task<List<LeaveStockBatch>> GenerateFromBulkOrderItemAsync(long bulkOrderItemId, CancellationToken cancellationToken = default);
}
