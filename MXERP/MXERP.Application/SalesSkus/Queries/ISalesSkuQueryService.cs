using Snow.Application.Dtos;

namespace MXERP.Application.SalesSkus.Queries;

/// <summary>
/// 销售SKU查询服务
/// </summary>
public interface ISalesSkuQueryService
{
    /// <summary>
    /// 按Id查询
    /// </summary>
    /// <param name="id">销售SKU Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售SKU, 不存在返回 null</returns>
    Task<SalesSkuDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">分页查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<SalesSkuDto>> GetPageAsync(GetPageSalesSkusQuery query, CancellationToken cancellationToken = default);
}
