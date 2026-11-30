using Snow.Application.Dtos;

namespace MXERP.Application.PurchaseOrders.Queries;

/// <summary>
/// 采购单查询服务: 对应 Java 侧 PurchaseOrderQueryService
/// </summary>
public interface IPurchaseOrderQueryService
{
    /// <summary>
    /// 按Id查询
    /// </summary>
    /// <param name="id">采购单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>采购单, 不存在返回 null</returns>
    Task<PurchaseOrderDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按Id列表查询
    /// </summary>
    /// <param name="ids">采购单Id列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>采购单列表</returns>
    Task<List<PurchaseOrderDto>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按采购单Id查询产品项列表
    /// </summary>
    /// <param name="purchaseOrderId">采购单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>产品项列表</returns>
    Task<List<PurchaseOrderItemDto>> GetItemListAsync(long purchaseOrderId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<PurchaseOrderDto>> GetPageAsync(GetPagePurchaseOrdersQuery query, CancellationToken cancellationToken = default);
}
