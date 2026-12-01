namespace MXERP.Application.TripleInvoices.Queries;

/// <summary>
/// 三联发票查询服务
/// </summary>
/// <remarks>
/// 对应 Java 侧 TripleInvoiceQueryService。
/// </remarks>
public interface ITripleInvoiceQueryService
{
    /// <summary>
    /// 按零售单Id查询三联发票
    /// </summary>
    /// <param name="retailOrderId">零售单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>三联发票, 不存在返回 null</returns>
    Task<TripleInvoiceDto?> GetByRetailOrderIdAsync(long retailOrderId, CancellationToken cancellationToken = default);
}
