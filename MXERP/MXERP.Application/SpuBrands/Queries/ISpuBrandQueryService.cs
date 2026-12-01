using Snow.Application.Dtos;

namespace MXERP.Application.SpuBrands.Queries;

/// <summary>
/// 产品品牌查询服务
/// </summary>
public interface ISpuBrandQueryService
{
    /// <summary>
    /// 按Id查询
    /// </summary>
    /// <param name="id">品牌Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>品牌响应, 不存在返回 null</returns>
    Task<SpuBrandDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询所有品牌
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>品牌响应列表</returns>
    Task<List<SpuBrandDto>> GetListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询品牌
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页响应</returns>
    Task<PagedResultDto<SpuBrandDto>> GetPageAsync(GetPageSpuBrandsQuery query, CancellationToken cancellationToken = default);
}
