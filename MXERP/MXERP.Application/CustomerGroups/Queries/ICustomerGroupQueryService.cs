using Snow.Application.Dtos;

namespace MXERP.Application.CustomerGroups.Queries;

/// <summary>
/// 客户分组查询服务: 接口在应用层, 实现(EF 查询)在基础设施层
/// </summary>
public interface ICustomerGroupQueryService
{
    /// <summary>
    /// 按Id取客户分组
    /// </summary>
    /// <param name="id">客户分组Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>客户分组, 不存在为 null</returns>
    Task<CustomerGroupDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 全部客户分组
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>客户分组列表</returns>
    Task<List<CustomerGroupDto>> GetListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<CustomerGroupDto>> GetPageAsync(GetPageCustomerGroupsQuery query, CancellationToken cancellationToken = default);
}
