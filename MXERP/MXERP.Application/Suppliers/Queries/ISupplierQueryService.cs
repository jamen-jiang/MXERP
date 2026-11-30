using Snow.Application.Dtos;

namespace MXERP.Application.Suppliers.Queries;

/// <summary>
/// 供应商查询服务: 与 Java 侧 SupplierQueryService 一致 —— 接口在应用层, 实现(EF 查询)在基础设施层
/// </summary>
public interface ISupplierQueryService
{
    /// <summary>
    /// 按Id取供应商(含税率)
    /// </summary>
    /// <param name="id">供应商Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>供应商, 不存在为 null</returns>
    Task<SupplierDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 供应商全量列表(Java 侧无排序条件)
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>供应商列表</returns>
    Task<List<SupplierDto>> GetListAsync(GetSuppliersQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<SupplierDto>> GetPageAsync(GetPageSuppliersQuery query, CancellationToken cancellationToken = default);
}
