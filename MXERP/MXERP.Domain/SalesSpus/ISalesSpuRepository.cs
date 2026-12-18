using MXERP.Domain.Common.Enums;
using Snow.Domain.Repositories;

namespace MXERP.Domain.SalesSpus;

/// <summary>
/// 销售产品仓储接口
/// </summary>
public interface ISalesSpuRepository : IRepository<SalesSpu>
{
    /// <summary>
    /// 按产品类型 + 客户分组Id + 代码查询
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="customerGroupId">客户分组Id</param>
    /// <param name="code">销售产品代码</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售产品, 不存在返回 null</returns>
    Task<SalesSpu?> GetByProductTypeAndCustomerGroupIdAndCodeAsync(string productType, long customerGroupId, string code, CancellationToken cancellationToken = default);

    /// <summary>
    /// 判断产品类型 + 客户分组Id + 代码是否存在(排除指定主键)
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="customerGroupId">客户分组Id</param>
    /// <param name="code">销售产品代码</param>
    /// <param name="id">排除的主键Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>true 表示已存在</returns>
    Task<bool> IsExistByProductTypeAndCustomerGroupIdAndCodeExcludeIdAsync(string productType, long customerGroupId, string code, long? id = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按主键查询并加载子集合(分配项/工序/路线)
    /// </summary>
    /// <param name="id">销售产品Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>销售产品, 不存在返回 null</returns>
    Task<SalesSpu?> GetWithDetailsAsync(long id, CancellationToken cancellationToken = default);
}
