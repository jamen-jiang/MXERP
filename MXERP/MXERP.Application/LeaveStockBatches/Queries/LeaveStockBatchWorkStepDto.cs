namespace MXERP.Application.LeaveStockBatches.Queries;

/// <summary>
/// 出库批次工序
/// </summary>
public sealed class LeaveStockBatchWorkStepDto
{
    /// <summary>
    /// Id
    /// </summary>
    public long Id { get; set; }
    /// <summary>
    /// 出库批次Id
    /// </summary>
    public long LeaveStockBatchId { get; set; }
    /// <summary>
    /// 工序Id
    /// </summary>
    public long WorkStepId { get; set; }
    /// <summary>
    /// 序号
    /// </summary>
    public int Sequence { get; set; }
    /// <summary>
    /// 工序代码
    /// </summary>
    public string WorkStepCode { get; set; } = string.Empty;
    /// <summary>
    /// 工序名称
    /// </summary>
    public string WorkStepName { get; set; } = string.Empty;
}
