using Snow.Application.Dtos;

namespace MXERP.Application.InventoryOrders.Queries;

/// <summary>
/// 盘点单查询服务接口(对应 Java InventoryOrderQueryService)
/// </summary>
public interface IInventoryOrderQueryService
{
    /// <summary>
    /// 按Id查询盘点单
    /// </summary>
    /// <param name="id">盘点单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>盘点单响应, 不存在返回 null</returns>
    Task<InventoryOrderDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询盘点单列表
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页响应</returns>
    Task<PagedResultDto<InventoryOrderDto>> GetPageAsync(GetPageInventoryOrdersQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按盘点单Id查询产品列表
    /// </summary>
    /// <param name="inventoryOrderId">盘点单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>盘点单产品项响应列表</returns>
    Task<List<InventoryOrderItemDto>> GetItemListAsync(long inventoryOrderId, CancellationToken cancellationToken = default);
}
