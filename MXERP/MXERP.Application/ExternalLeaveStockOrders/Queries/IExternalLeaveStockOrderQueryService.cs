using Snow.Application.Dtos;

namespace MXERP.Application.ExternalLeaveStockOrders.Queries;

/// <summary>
/// 外部出库单查询服务(对应 Java ExternalLeaveStockOrderQueryService)
/// </summary>
public interface IExternalLeaveStockOrderQueryService
{
    /// <summary>
    /// 按Id查询外部出库单(含跟踪与审计日志)
    /// </summary>
    /// <param name="id">外部出库单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>外部出库单, 不存在为 null</returns>
    Task<ExternalLeaveStockOrderDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询外部出库单列表
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>外部出库单列表</returns>
    Task<List<ExternalLeaveStockOrderDto>> GetListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 按Id列表查询外部出库单(为空返回空集合)
    /// </summary>
    /// <param name="ids">外部出库单Id列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>外部出库单列表</returns>
    Task<List<ExternalLeaveStockOrderDto>> GetListByIdsAsync(List<long>? ids, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询外部出库单
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<ExternalLeaveStockOrderDto>> GetPageAsync(GetPageExternalLeaveStockOrdersQuery query, CancellationToken cancellationToken = default);
}
