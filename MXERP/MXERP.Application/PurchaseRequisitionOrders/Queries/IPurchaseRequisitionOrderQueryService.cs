using Snow.Application.Dtos;

namespace MXERP.Application.PurchaseRequisitionOrders.Queries;

/// <summary>
/// 申购单查询服务
/// </summary>
public interface IPurchaseRequisitionOrderQueryService
{
    /// <summary>
    /// 按Id查询申购单
    /// </summary>
    /// <param name="id">申购单Id(可空)</param>
    /// <param name="number">申购单号(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>申购单, 不存在返回 null</returns>
    Task<PurchaseRequisitionOrderDto?> GetByIdOrNumberAsync(
        long? id,
        string? number,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// 按Ids查询申购单列表
    /// </summary>
    /// <param name="ids">申购单Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>申购单列表</returns>
    Task<List<PurchaseRequisitionOrderDto>> GetListByIdsAsync(
        IEnumerable<long> ids,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// 查询申购单项列表
    /// </summary>
    /// <param name="id">申购单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>申购单项列表</returns>
    Task<List<PurchaseRequisitionOrderItemDto>> GetItemListAsync(
        long id,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// 分页查询申购单
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<PurchaseRequisitionOrderDto>> GetPageAsync(
        GetPagePurchaseRequisitionOrdersQuery query,
        CancellationToken cancellationToken = default
    );
}
