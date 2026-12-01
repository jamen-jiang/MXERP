using Snow.Application.Dtos;

namespace MXERP.Application.BulkOrders.Queries;

/// <summary>
/// 批量订单查询服务
/// </summary>
/// <remarks>
/// 对应 Java 侧 bulkorder/query/BulkOrderQueryService。
/// </remarks>
public interface IBulkOrderQueryService
{
    /// <summary>
    /// 按Id查询批量订单(含订单项与操作日志), 不存在抛异常
    /// </summary>
    /// <param name="id">批量订单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>批量订单</returns>
    Task<BulkOrderDto> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按 Id 查询, 不存在返回 null
    /// </summary>
    /// <param name="id">主键</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>批量订单或 null</returns>
    Task<BulkOrderDto?> FindByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按Id或单号查询批量订单, 都不匹配返回 null
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>批量订单, 不存在返回 null</returns>
    Task<BulkOrderDto?> GetByIdOrNumberAsync(GetBulkOrderByIdOrNumberQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询批量订单
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<BulkOrderDto>> GetPageAsync(GetPageBulkOrdersQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按批量订单Id查询订单项
    /// </summary>
    /// <param name="bulkOrderId">批量订单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>订单项列表</returns>
    Task<List<BulkOrderItemDto>> GetItemListAsync(long bulkOrderId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按批量订单Id查询销售Sku信息
    /// </summary>
    /// <param name="bulkOrderId">批量订单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售Sku信息列表</returns>
    Task<List<BulkOrderItemSalesSkuInfoDto>> GetSalesSkuListAsync(long bulkOrderId, CancellationToken cancellationToken = default);
}
