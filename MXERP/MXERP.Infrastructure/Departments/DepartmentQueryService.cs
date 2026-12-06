using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Departments.Queries;
using MXERP.Domain.Companies;
using MXERP.Domain.Departments;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Departments;

/// <summary>
/// 部门查询服务实现: 对应 Java 侧 DepartmentQueryServiceImpl + DepartmentQueryMapper.xml
/// <para>Java 的 XML 是 Department LEFT JOIN Company LEFT JOIN Department(自连接取父级), C# 用 LINQ 的 join ... into + DefaultIfEmpty 表达同一语义。</para>
/// <para>Java 的 XML 里每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>缓存只在控制器动作上(对应 Java 侧 @Cacheable/@CacheEvict 的位置), 这一层不缓存也不读缓存。</para>
/// <para>连接结果先投影成具名的 <see cref="DepartmentJoinShape"/>, 再由 DepartmentMappingProfile 摊平成
/// <see cref="DepartmentDto"/>(把 Company.Code / Parent.Name 摊平成 CompanyCode / ParentName 这一步放在映射里)。</para>
/// <para>过滤与条件判断用 Snow 的 <c>WhereIf</c> 扩展(命名空间 <c>System.Linq</c>)。</para>
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public class DepartmentQueryService : IDepartmentQueryService
{
    private readonly IReadOnlyRepository<Department> _departmentRepository;
    private readonly IReadOnlyRepository<Company> _companyRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="departmentRepository">部门仓储: 查询侧只依赖只读契约, 拿不到写方法</param>
    /// <param name="companyRepository">公司仓储: 只用于补公司代码/名称</param>
    public DepartmentQueryService(
        IReadOnlyRepository<Department> departmentRepository,
        IReadOnlyRepository<Company> companyRepository)
    {
        _departmentRepository = departmentRepository;
        _companyRepository = companyRepository;
    }

    /// <inheritdoc />
    public async Task<DepartmentDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<Department> departments = await _departmentRepository.GetQueryableAsync();
        IQueryable<Company> companies = await _companyRepository.GetQueryableAsync();

        return await BuildQuery(departments, companies)
            .Where(x => x.Department.Id == id)
            .ProjectToType<DepartmentDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<DepartmentDto>> GetListAsync(GetDepartmentsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<Department> departments = await _departmentRepository.GetQueryableAsync();
        IQueryable<Company> companies = await _companyRepository.GetQueryableAsync();

        // 与 Java 侧 Mapper 的判断一致: 公司Id 大于 0 才过滤, 父Id 非空才过滤
        return await BuildQuery(departments, companies)
            .WhereIf(query.CompanyId is > 0, x => x.Department.CompanyId == query.CompanyId!.Value)
            .WhereIf(query.ParentId is not null, x => x.Department.ParentId == query.ParentId)
            .OrderBy(x => x.Department.Sort)
            .ThenBy(x => x.Department.Id)
            .ProjectToType<DepartmentDto>()
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 组装「部门左连接公司、再左连接父部门」的中间投影
    /// </summary>
    /// <param name="departments">部门查询</param>
    /// <param name="companies">公司查询</param>
    /// <returns>带公司与父部门实体的中间形状</returns>
    private static IQueryable<DepartmentJoinShape> BuildQuery(IQueryable<Department> departments, IQueryable<Company> companies)
    {
        return from department in departments
               join company in companies on department.CompanyId equals company.Id into companyJoin
               from company in companyJoin.DefaultIfEmpty()
               join parent in departments on department.ParentId equals (long?)parent.Id into parentJoin
               from parent in parentJoin.DefaultIfEmpty()
               select new DepartmentJoinShape
               {
                   Department = department,
                   Company = company,
                   Parent = parent,
               };
    }
}
