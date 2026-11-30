using Snow.Application.Dtos;

namespace MXERP.Application.EnterStockOrders.Queries;

/// <summary>
/// 入库单查询服务(对应 Java EnterStockOrderQueryService)
/// </summary>
public interface IEnterStockOrderQueryService
{
    /// <summary>
    /// 按Id或单号查询(两者都传时命中任一即可)
    /// </summary>
    /// <param name="id">入库单Id(可空)</param>
    /// <param name="number">入库单号(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>入库单(可空)</returns>
    Task<EnterStockOrderDto?> GetByIdOrNumberAsync(long? id, string? number, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按Id列表查询
    /// </summary>
    /// <param name="ids">Id列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>入库单列表</returns>
    Task<List<EnterStockOrderDto>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按入库单Id获取产品项列表
    /// </summary>
    /// <param name="enterStockOrderId">入库单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>产品项列表</returns>
    Task<List<EnterStockOrderItemDto>> GetItemListAsync(long enterStockOrderId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<EnterStockOrderDto>> GetPageAsync(GetPageEnterStockOrdersQuery query, CancellationToken cancellationToken = default);
}
