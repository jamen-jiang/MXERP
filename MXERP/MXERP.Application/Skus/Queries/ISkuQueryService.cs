namespace MXERP.Application.Skus.Queries;

using MXERP.Application.Common.Contracts;
using Snow.Application.Dtos;

/// <summary>
/// Sku 区间查询服务: 对应 Java 侧 BasicQueryService
/// </summary>
/// <remarks>
/// 同时供 GetSkus API 与导出等内部流程使用; API 仅序列化 Id 和 SpecAttributes。
/// </remarks>
public interface ISkuQueryService
{
    /// <summary>
    /// 按产品Id取 Sku 度数区间
    /// </summary>
    /// <param name="spuId">产品Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>Sku 区间列表</returns>
    Task<List<SkuRangeDto>> GetListBySpuIdsAsync(long spuId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按销售产品Id取 Sku 度数区间
    /// </summary>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>Sku 区间列表</returns>
    Task<List<SkuRangeDto>> GetListBySalesSpuIdsAsync(long salesSpuId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按产品Id集合取 Sku 度数区间(对应 Java 侧 getListBySpuIds(Long[]))
    /// </summary>
    /// <param name="spuIds">产品Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>Sku 区间列表</returns>
    Task<List<SkuRangeDto>> GetListBySpuIdListAsync(IReadOnlyCollection<long> spuIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按销售产品Id集合取 Sku 度数区间(对应 Java 侧 getListBySalesSpuIds(Long[]))
    /// </summary>
    /// <param name="salesSpuIds">销售产品Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>Sku 区间列表</returns>
    Task<List<SkuRangeDto>> GetListBySalesSpuIdListAsync(IReadOnlyCollection<long> salesSpuIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按产品Id取产品摘要(类型/代码/名称 + Sku 度数区间), 不存在抛 BusinessException
    /// </summary>
    /// <param name="spuId">产品Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>产品摘要</returns>
    Task<SpuSummaryDto> GetSpuSummaryAsync(long? spuId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按销售产品Id取产品摘要(类型/代码/名称 + Sku 度数区间), 不存在抛 BusinessException
    /// </summary>
    /// <param name="salesSpuId">销售产品Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>产品摘要</returns>
    Task<SpuSummaryDto> GetSalesSpuSummaryAsync(long? salesSpuId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按Id查询SKU(含产品/供应商/品牌/币种/单位/税率信息)
    /// </summary>
    /// <param name="id">SKU Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>SKU, 不存在返回 null</returns>
    Task<SkuDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按产品Id取SKU列表(对应 Java 侧 getListBySpuId)
    /// </summary>
    /// <param name="spuId">产品Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>SKU列表</returns>
    Task<List<SkuDto>> GetListBySpuIdAsync(long spuId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询SKU
    /// </summary>
    /// <param name="query">分页查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<SkuDto>> GetPageAsync(GetPageSkusQuery query, CancellationToken cancellationToken = default);
}
