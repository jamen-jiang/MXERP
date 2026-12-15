using Snow.Application.Dtos;

namespace MXERP.Application.ExpressOrders.Queries;

/// <summary>
/// 快递单查询服务
/// </summary>
public interface IExpressOrderQueryService
{
    /// <summary>
    /// 按Id查询(含快递单项)
    /// </summary>
    /// <param name="id">快递单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>快递单, 不存在返回 null</returns>
    Task<ExpressOrderDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按快递单号查询(含快递单项)
    /// </summary>
    /// <param name="number">快递单号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>快递单, 不存在返回 null</returns>
    Task<ExpressOrderDto?> GetByNumberAsync(string number, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">分页查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<ExpressOrderDto>> GetPageAsync(GetPageExpressOrdersQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询快递单项
    /// </summary>
    /// <param name="query">分页查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<ExpressOrderItemQueryDto>> GetPageItemsAsync(GetPageExpressOrderItemsQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按客户PO号查询快递单号列表
    /// </summary>
    /// <param name="customerPONumber">客户PO号</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>快递单号列表</returns>
    Task<List<string>> GetNumbersByCustomerPONumberAsync(string customerPONumber, CancellationToken cancellationToken = default);
}
