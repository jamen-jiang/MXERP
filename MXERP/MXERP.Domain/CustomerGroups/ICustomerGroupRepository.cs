using Snow.Domain.Repositories;

namespace MXERP.Domain.CustomerGroups;

/// <summary>
/// 客户分组仓储: 额外暴露按代码查询/判重
/// </summary>
public interface ICustomerGroupRepository : IRepository<CustomerGroup>
{
    /// <summary>
    /// 按代码取客户分组(未删除的), 取不到返回 null
    /// </summary>
    /// <param name="code">客户分组代码</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>客户分组或 null</returns>
    Task<CustomerGroup?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按Id集合取客户分组(未删除的)
    /// </summary>
    /// <param name="ids">客户分组Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>客户分组列表</returns>
    Task<List<CustomerGroup>> GetListByIdsAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken = default);

    /// <summary>
    /// 代码是否已存在(未删除的, 可排除指定主键)
    /// </summary>
    /// <param name="code">客户分组代码</param>
    /// <param name="id">主键, 为空表示不排除</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>存在返回 true</returns>
    Task<bool> IsExistByCodeExcludeIdAsync(string code, long? id = null, CancellationToken cancellationToken = default);
}
