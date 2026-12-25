using MXERP.Domain.SpecAttributes;
using Snow.Application.Dtos;

namespace MXERP.Application.SpecAttributes.Queries;

/// <summary>
/// 属性查询服务: 接口在应用层, EF 实现在基础设施层(对应 Java 的 SpecAttributeQueryService)
/// </summary>
public interface ISpecAttributeQueryService
{
    /// <summary>
    /// 按Id查询(含属性项与校验规则)
    /// </summary>
    /// <param name="id">属性Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>属性响应, 不存在返回 null</returns>
    Task<SpecAttributeDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 全部属性(按 Sort 升序, 含属性项与校验规则)
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>属性响应列表</returns>
    Task<List<SpecAttributeDto>> GetListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 按产品类型查询属性(只投影基础字段, 不含属性项与校验规则)
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>属性响应列表</returns>
    Task<List<SpecAttributeDto>> GetListByProductTypeAsync(string productType, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询属性(含属性项与校验规则)
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页响应</returns>
    Task<PagedResultDto<SpecAttributeDto>> GetPageAsync(GetPageSpecAttributesQuery query, CancellationToken cancellationToken = default);
}
