using Snow.Application.Dtos;

namespace MXERP.Application.ExpressOrderItems.Queries;

/// <summary>
/// 快递单项查询服务(对应 Java 的 ExpressOrderItemQueryService)
/// <para>快递单项是快递单的子实体, 没有自己的仓储, 查询走 ExpressOrderItem LEFT JOIN ExpressOrder。</para>
/// </summary>
public interface IExpressOrderItemQueryService
{
    /// <summary>
    /// 分页查询快递单项
    /// </summary>
    /// <param name="query">分页查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<ExpressOrderItemDto>> GetPageAsync(GetPageExpressOrderItemsQuery query, CancellationToken cancellationToken = default);
}
