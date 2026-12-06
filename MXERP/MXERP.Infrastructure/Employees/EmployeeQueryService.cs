using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Employees.Queries;
using MXERP.Common.Responses;
using MXERP.Domain.Departments;
using MXERP.Domain.Employees;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Employees;

/// <summary>
/// 员工查询服务实现: 对应 Java 侧 EmployeeQueryServiceImpl + EmployeeQueryMapper.xml
/// <para>Java 的 XML 里每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>Java 用 LEFT JOIN Department 取 DepartmentCode/DepartmentName; 这里同样左连接, 先把连接结果投影成
/// <see cref="EmployeeJoinShape"/>, 再由 EmployeeMappingProfile 摊平成 <see cref="EmployeeDto"/>。</para>
/// <para>过滤与条件判断用 Snow 的 <c>WhereIf</c> 扩展(命名空间 <c>System.Linq</c>)。</para>
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public class EmployeeQueryService : IEmployeeQueryService
{
    private readonly IReadOnlyRepository<Employee> _employeeRepository;
    private readonly IReadOnlyRepository<Department> _departmentRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="employeeRepository">员工仓储: 查询侧只依赖只读契约</param>
    /// <param name="departmentRepository">部门仓储: 只用于补部门代码/名称</param>
    public EmployeeQueryService(
        IReadOnlyRepository<Employee> employeeRepository,
        IReadOnlyRepository<Department> departmentRepository)
    {
        _employeeRepository = employeeRepository;
        _departmentRepository = departmentRepository;
    }

    /// <inheritdoc />
    public async Task<EmployeeDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<Employee> queryable = await _employeeRepository.GetQueryableAsync();
        IQueryable<Department> departments = await _departmentRepository.GetQueryableAsync();

        return await BuildQuery(queryable.Where(x => x.Id == id), departments)
            .ProjectToType<EmployeeDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    /// <remarks>
    /// Java 侧 getList 的 SQL 没有 ORDER BY, 这里也保持不加排序。
    /// </remarks>
    public async Task<List<EmployeeDto>> GetListAsync(GetEmployeesQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<Employee> queryable = await _employeeRepository.GetQueryableAsync();
        IQueryable<Department> departments = await _departmentRepository.GetQueryableAsync();

        return await BuildQuery(queryable, departments)
            .ProjectToType<EmployeeDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<EmployeeDto>> GetPageAsync(GetPageEmployeesQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<Employee> queryable = await _employeeRepository.GetQueryableAsync();
        IQueryable<Department> departments = await _departmentRepository.GetQueryableAsync();

        // WhereIf: 条件不成立时原样返回, 避免为每个可选过滤写一个分支
        queryable = queryable
            .WhereIf(query.DepartmentId.HasValue && query.DepartmentId!.Value > 0, x => x.DepartmentId == query.DepartmentId!.Value)
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Name.Contains(query.Name!))
            .WhereIf(!query.Number.IsNullOrWhiteSpace(), x => x.Number.Contains(query.Number!))
            .WhereIf(!query.BarCode.IsNullOrWhiteSpace(), x => x.BarCode.Contains(query.BarCode!))
            .WhereIf(query.IsEnable.HasValue, x => x.IsEnable == query.IsEnable!.Value);

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<EmployeeDto> list = await BuildQuery(queryable, departments)
            .OrderByDescending(x => x.Employee.CreationTime)
            .PageBy(query)
            .ProjectToType<EmployeeDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<EmployeeDto>(totalCount, list);
    }

    /// <summary>
    /// 组装「员工左连接部门」的中间投影
    /// </summary>
    /// <param name="queryable">员工查询</param>
    /// <param name="departments">部门查询</param>
    /// <returns>带部门实体的中间形状</returns>
    private static IQueryable<EmployeeJoinShape> BuildQuery(IQueryable<Employee> queryable, IQueryable<Department> departments)
    {
        return from employee in queryable
               join department in departments on employee.DepartmentId equals department.Id into departmentJoin
               from department in departmentJoin.DefaultIfEmpty()
               select new EmployeeJoinShape
               {
                   Employee = employee,
                   Department = department,
               };
    }
}
