using Snow.Application.Dtos;

namespace MXERP.Application.CustomersSpus.Queries;

/// <summary>
/// 客人产品查询服务(对应 Java CustomerSpuQueryService)
/// </summary>
public interface ICustomerSpuQueryService
{
    /// <summary>
    /// 按Id查询客人产品
    /// </summary>
    /// <param name="id">客人产品Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>客人产品, 不存在返回 null</returns>
    Task<CustomerSpuDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询客人产品列表
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>客人产品列表</returns>
    Task<List<CustomerSpuDto>> GetListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询客人产品
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<CustomerSpuDto>> GetPageAsync(GetPageCustomerSpusQuery query, CancellationToken cancellationToken = default);
}
