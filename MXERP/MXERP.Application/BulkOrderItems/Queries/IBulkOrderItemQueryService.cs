using MXERP.Application.BulkOrders.Queries;
using Snow.Application.Dtos;

namespace MXERP.Application.BulkOrderItems.Queries;

/// <summary>
/// 批量订单项查询服务(对应 Java BulkOrderItemQueryService)
/// </summary>
public interface IBulkOrderItemQueryService
{
    /// <summary>
    /// 按批量订单Id查询订单项列表
    /// </summary>
    /// <param name="bulkOrderId">批量订单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>批量订单项列表</returns>
    Task<List<BulkOrderItemResponse>> GetListByBulkOrderIdAsync(long bulkOrderId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按批量订单Id查询销售Sku列表(跨订单项)
    /// </summary>
    /// <param name="bulkOrderId">批量订单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售Sku列表</returns>
    Task<List<BulkOrderItemSalesSkuInfoDto>> GetItemListByBulkOrderIdAsync(long bulkOrderId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按订单项Id查询销售Sku列表
    /// </summary>
    /// <param name="bulkOrderItemId">批量订单项Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售Sku列表</returns>
    Task<List<BulkOrderItemSalesSkuInfoDto>> GetItemListAsync(long bulkOrderItemId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按Id查询订单项视图
    /// </summary>
    /// <param name="id">批量订单项Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>批量订单项视图(可空)</returns>
    Task<BulkOrderItemViewResponse?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按Id集合查询订单项视图
    /// </summary>
    /// <param name="ids">批量订单项Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>批量订单项视图列表</returns>
    Task<List<BulkOrderItemViewResponse>> GetListByIdsAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询订单项视图
    /// </summary>
    /// <param name="query">分页查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<BulkOrderItemViewResponse>> GetPageAsync(GetPageBulkOrderItemsQuery query, CancellationToken cancellationToken = default);
}
