namespace MXERP.Application.SalesSpus.Queries;

/// <summary>
/// 销售产品工序响应(对应 Java SalesSpuWorkStepResponse)
/// </summary>
public sealed class SalesSpuWorkStepDto
{
    /// <summary>
    /// 销售产品工序Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long? SalesSpuId { get; set; }

    /// <summary>
    /// 工序Id
    /// </summary>
    public long WorkStepId { get; set; }

    /// <summary>
    /// 序列(取工序表上的序列)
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
