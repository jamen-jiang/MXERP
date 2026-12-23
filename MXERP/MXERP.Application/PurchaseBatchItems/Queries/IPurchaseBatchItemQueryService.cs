using Snow.Application.Dtos;

namespace MXERP.Application.PurchaseBatchItems.Queries;

/// <summary>
/// 采购批次项查询服务
/// </summary>
public interface IPurchaseBatchItemQueryService
{
    /// <summary>
    /// 分页查询采购批次项
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<PurchaseBatchItemExpandedDto>> GetPageAsync(
        GetPagePurchaseBatchItemsQuery query,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// 按唯一键查询采购批次项
    /// </summary>
    /// <param name="uniqueKeys">唯一键集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>采购批次项列表</returns>
    Task<List<PurchaseBatchItemExpandedDto>> GetListByUniqueKeysAsync(
        IReadOnlyCollection<string> uniqueKeys,
        CancellationToken cancellationToken = default
    );
}
