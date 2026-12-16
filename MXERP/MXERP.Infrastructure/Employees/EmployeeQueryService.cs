using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Employees.Queries;
using MXERP.Application.Summarys;
using MXERP.Common.Responses;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;

namespace MXERP.Infrastructure.Employees;

/// <summary>
/// 员工查询服务实现: 对应 Java 侧 EmployeeQueryServiceImpl + EmployeeQueryMapper.xml
/// <para>Java 的 XML 里每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>Java 用 LEFT JOIN Department 取 DepartmentCode/DepartmentName, 这里直接使用
/// <see cref="MXERPReadOnlyDbContext.EmployeeSummary"/>。</para>
/// <para>过滤与条件判断用 Snow 的 <c>WhereIf</c> 扩展(命名空间 <c>System.Linq</c>)。</para>
/// </summary>
[ScopedService]
public class EmployeeQueryService : IEmployeeQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    public EmployeeQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<EmployeeDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.EmployeeSummary
            .Where(x => x.Employee.Id == id)
            .ProjectToType<EmployeeDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    /// <remarks>
    /// Java 侧 getList 的 SQL 没有 ORDER BY, 这里也保持不加排序。
    /// </remarks>
    public async Task<List<EmployeeDto>> GetListAsync(GetEmployeesQuery query, CancellationToken cancellationToken = default)
    {
        return await _context.EmployeeSummary
            .ProjectToType<EmployeeDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<EmployeeDto>> GetPageAsync(GetPageEmployeesQuery query, CancellationToken cancellationToken = default)
    {
        // WhereIf: 条件不成立时原样返回, 避免为每个可选过滤写一个分支
        IQueryable<EmployeeSummary> queryable = _context.EmployeeSummary
            .WhereIf(query.DepartmentId.HasValue && query.DepartmentId!.Value > 0, x => x.Employee.DepartmentId == query.DepartmentId!.Value)
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Employee.Name.Contains(query.Name!))
            .WhereIf(!query.Number.IsNullOrWhiteSpace(), x => x.Employee.Number.Contains(query.Number!))
            .WhereIf(!query.BarCode.IsNullOrWhiteSpace(), x => x.Employee.BarCode.Contains(query.BarCode!))
            .WhereIf(query.IsEnable.HasValue, x => x.Employee.IsEnable == query.IsEnable!.Value);

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        List<EmployeeDto> list = await queryable
            .OrderByDescending(x => x.Employee.CreationTime)
            .PageBy(query)
            .ProjectToType<EmployeeDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<EmployeeDto>(totalCount, list);
    }
}
