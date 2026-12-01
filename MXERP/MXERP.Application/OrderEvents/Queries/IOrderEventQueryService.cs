using Snow.Application.Dtos;

namespace MXERP.Application.OrderEvents.Queries;

/// <summary>
/// 订单事件查询服务: 对应 Java 侧 OrderEventQueryService
/// </summary>
public interface IOrderEventQueryService
{
    /// <summary>
    /// 按Id取订单事件(含部门与事件项), 不存在返回 null
    /// </summary>
    /// <param name="id">订单事件Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>订单事件, 不存在为 null</returns>
    Task<OrderEventDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询订单事件
    /// </summary>
    /// <param name="query">分页条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<OrderEventDto>> GetPageAsync(GetPageOrderEventsQuery query, CancellationToken cancellationToken = default);
}
