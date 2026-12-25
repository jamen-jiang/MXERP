using MXERP.Domain.Common.Enums;
using Snow.Domain.Repositories;

namespace MXERP.Domain.Attributes;

/// <summary>
/// 属性仓储接口
/// </summary>
public interface IAttributeRepository : IRepository<Attribute>
{
    /// <summary>
    /// 按产品类型 + 实体类型 + 代码查询
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="entityType">实体类型</param>
    /// <param name="code">属性代码</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>属性, 不存在返回 null</returns>
    Task<Attribute?> GetByProductTypeAndEntityTypeAndCodeAsync(string productType, string entityType, string code, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按产品类型 + 实体类型查询列表
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="entityType">实体类型</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>属性列表</returns>
    Task<List<Attribute>> GetListByProductTypeAndEntityTypeAsync(string productType, string entityType, CancellationToken cancellationToken = default);

    /// <summary>
    /// 判断属性代码是否存在(排除指定主键)
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="entityType">实体类型</param>
    /// <param name="code">属性代码</param>
    /// <param name="id">排除的主键Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>true 表示已存在</returns>
    Task<bool> IsExistByProductTypeAndEntityTypeAndCodeExcludeIdAsync(string productType, string entityType, string code, long? id = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按Id查询属性, 同时带出属性项与校验规则
    /// </summary>
    /// <param name="id">属性Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>属性, 不存在返回 null</returns>
    /// <remarks>Snow 的 FindAsync 不 Include 导航属性, 修改命令同步子集合前必须用本方法拿到库里的现有项,
    /// 否则已有项会被当成新项重复插入。</remarks>
    Task<Attribute?> GetWithItemsAsync(long id, CancellationToken cancellationToken = default);
}
