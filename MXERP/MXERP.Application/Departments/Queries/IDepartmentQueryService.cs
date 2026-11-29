namespace MXERP.Application.Departments.Queries;

/// <summary>
/// 部门查询服务接口(对应 Java 侧 DepartmentQueryService)
/// <para>缓存挂在控制器动作上(对应 Java 侧 @Cacheable/@CacheEvict 的位置), 接口与实现都不带缓存注解。</para>
/// </summary>
public interface IDepartmentQueryService
{
    /// <summary>
    /// 按Id查询部门(含公司与父部门信息), 不存在返回 null
    /// </summary>
    /// <param name="id">部门Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>部门, 不存在返回 null</returns>
    Task<DepartmentDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 查询部门列表(含公司与父部门信息)
    /// </summary>
    /// <param name="query">查询条件(可空条件不参与过滤)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>部门列表</returns>
    Task<List<DepartmentDto>> GetListAsync(GetDepartmentsQuery query, CancellationToken cancellationToken = default);
}
