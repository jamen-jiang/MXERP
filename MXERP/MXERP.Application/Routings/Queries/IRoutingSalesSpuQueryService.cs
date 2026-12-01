namespace MXERP.Application.Routings.Queries;

/// <summary>
/// 按(销售产品, 产品)解析路线工序的查询服务接口
/// </summary>
/// <remarks>
/// 设计说明书 §5.3: 本批只提供能力, 不接进出库批次。未绑定路线时返回空列表, 不抛异常。
/// </remarks>
public interface IRoutingSalesSpuQueryService
{
    /// <summary>
    /// 按(销售产品, 产品)解析路线工序
    /// </summary>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="spuId">产品Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工序行响应列表(已按 sequence 升序); 未绑定路线时返回空列表</returns>
    Task<List<RoutingStepDto>> GetRoutingStepsBySalesSpuIdAndSpuIdAsync(long salesSpuId, long spuId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按(销售产品, 产品)解析路线Id
    /// </summary>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="spuId">产品Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>路线Id, 未绑定返回 null</returns>
    Task<long?> GetRoutingIdBySalesSpuIdAndSpuIdAsync(long salesSpuId, long spuId, CancellationToken cancellationToken = default);
}
