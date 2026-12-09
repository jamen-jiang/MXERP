using Snow.Application.Dtos;

namespace MXERP.Application.Employees.Queries;

/// <summary>
/// 员工查询服务: 与 Java 侧 EmployeeQueryService 一致 —— 接口在应用层, 实现(EF 查询)在基础设施层
/// </summary>
public interface IEmployeeQueryService
{
    /// <summary>
    /// 按Id取员工(含部门)
    /// </summary>
    /// <param name="id">员工Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>员工, 不存在为 null</returns>
    Task<EmployeeDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 员工全量列表(Java 侧按 CreationTime 倒序)
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>员工列表</returns>
    Task<List<EmployeeDto>> GetListAsync(GetEmployeesQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// 分页查询
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    Task<PagedResultDto<EmployeeDto>> GetPageAsync(GetPageEmployeesQuery query, CancellationToken cancellationToken = default);
}
