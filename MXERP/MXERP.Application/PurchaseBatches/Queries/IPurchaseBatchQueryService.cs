using Snow.Application.Dtos;

namespace MXERP.Application.PurchaseBatches.Queries;

/// <summary>
/// 采购批次查询服务: 与 Java 侧 PurchaseBatchQueryService 对齐
/// <para>接口在应用层, EF 查询实现在基础设施层。</para>
/// </summary>
public interface IPurchaseBatchQueryService
{
    /// <summary>
    /// 按Id取采购批次(含明细与审计日志), 不存在返回 null
    /// </summary>
    /// <param name="id">采购批次Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>采购批次, 不存在返回 null</returns>
    Task<PurchaseBatchDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按关联单取采购批次列表(排除已取消)
    /// </summary>
    /// <param name="relationType">关联类型</param>
    /// <param name="relationId">关联Id</param>
    /// <param name="relationItemId">关联项Id(可空, 为空时只取未关联具体项的批次)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>采购批次列表</returns>
    Task<List<PurchaseBatchDto>> GetListByRelationAsync(string relationType, long relationId, long? relationItemId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按Id列表取采购批次(含明细与审计日志)
    /// </summary>
    /// <param name="ids">采购批次Id列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>采购批次列表</returns>
    Task<List<PurchaseBatchDto>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default);

    /// <summary>
    /// 取采购批次的产品明细
    /// </summary>
    /// <param name="purchaseBatchId">采购批次Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>产品明细列表</returns>
    Task<List<PurchaseBatchItemDto>> GetItemListAsync(long purchaseBatchId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<PurchaseBatchDto>> GetPageAsync(GetPagePurchaseBatchsQuery query, CancellationToken cancellationToken = default);
}

