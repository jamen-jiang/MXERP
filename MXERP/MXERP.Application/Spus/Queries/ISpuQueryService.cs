using Snow.Application.Dtos;

namespace MXERP.Application.Spus.Queries;

/// <summary>
/// 产品查询服务
/// </summary>
public interface ISpuQueryService
{
    /// <summary>
    /// 按Id查询产品
    /// </summary>
    /// <param name="id">产品Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>产品, 不存在返回 null</returns>
    Task<SpuDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询产品列表(下拉框/按唯一值匹配)
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>产品列表</returns>
    Task<List<SpuDto>> GetListAsync(GetSpusQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询产品
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<SpuDto>> GetPageAsync(GetPageSpusQuery query, CancellationToken cancellationToken = default);
}
