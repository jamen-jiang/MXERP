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
/// <para>投影这里没有用 Mapster 的 ProjectToType: 关联查询要把 Company.Code / Parent.Name 摊平成 CompanyCode / ParentName,
/// 中间形状一旦是匿名类型或私有类, ProjectToType 生成的二次投影 EF 就翻译不了, 所以直接 Select 到 <see cref="DepartmentDto"/>。</para>
/// <para>过滤与条件判断用 Snow 的 <c>WhereIf</c> 扩展(命名空间 <c>System.Linq</c>)。</para>
/// </summary>
[ScopedService]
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

        return await (
                from department in departments
                join company in companies on department.CompanyId equals company.Id into companyJoin
                from company in companyJoin.DefaultIfEmpty()
                join parent in departments on department.ParentId equals (long?)parent.Id into parentJoin
                from parent in parentJoin.DefaultIfEmpty()
                where department.Id == id
                select new DepartmentDto
                {
                    Id = department.Id,
                    CompanyId = department.CompanyId,
                    CompanyCode = company == null ? string.Empty : company.Code,
                    CompanyName = company == null ? string.Empty : company.Name,
                    Level = department.Level,
                    ParentId = department.ParentId,
                    ParentCode = parent == null ? null : parent.Code,
                    ParentName = parent == null ? null : parent.Name,
                    Code = department.Code,
                    Name = department.Name,
                    NumberCode = department.NumberCode,
                    Telephone = department.Telephone,
                    Fax = department.Fax,
                    Email = department.Email,
                    Sort = department.Sort,
                    Address = department.Address,
                    Remark = department.Remark,
                    CreatorId = department.CreatorId,
                    Creator = department.Creator,
                    CreationTime = department.CreationTime,
                    LastModifierId = department.LastModifierId,
                    LastModifier = department.LastModifier,
                    LastModificationTime = department.LastModificationTime,
                })
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<DepartmentDto>> GetListAsync(GetDepartmentsQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<Department> departments = await _departmentRepository.GetQueryableAsync();
        IQueryable<Company> companies = await _companyRepository.GetQueryableAsync();

        return await (
                from department in departments
                join company in companies on department.CompanyId equals company.Id into companyJoin
                from company in companyJoin.DefaultIfEmpty()
                join parent in departments on department.ParentId equals (long?)parent.Id into parentJoin
                from parent in parentJoin.DefaultIfEmpty()
                // 与 Java 侧 Mapper 的判断一致: 公司Id 大于 0 才过滤, 父Id 非空才过滤
                select new
                {
                    Department = department,
                    Company = company,
                    Parent = parent,
                })
            .WhereIf(query.CompanyId is > 0, x => x.Department.CompanyId == query.CompanyId!.Value)
            .WhereIf(query.ParentId is not null, x => x.Department.ParentId == query.ParentId)
            .OrderBy(x => x.Department.Sort)
            .ThenBy(x => x.Department.Id)
            .Select(x => new DepartmentDto
            {
                Id = x.Department.Id,
                CompanyId = x.Department.CompanyId,
                CompanyCode = x.Company == null ? string.Empty : x.Company.Code,
                CompanyName = x.Company == null ? string.Empty : x.Company.Name,
                Level = x.Department.Level,
                ParentId = x.Department.ParentId,
                ParentCode = x.Parent == null ? null : x.Parent.Code,
                ParentName = x.Parent == null ? null : x.Parent.Name,
                Code = x.Department.Code,
                Name = x.Department.Name,
                NumberCode = x.Department.NumberCode,
                Telephone = x.Department.Telephone,
                Fax = x.Department.Fax,
                Email = x.Department.Email,
                Sort = x.Department.Sort,
                Address = x.Department.Address,
                Remark = x.Department.Remark,
                CreatorId = x.Department.CreatorId,
                Creator = x.Department.Creator,
                CreationTime = x.Department.CreationTime,
                LastModifierId = x.Department.LastModifierId,
                LastModifier = x.Department.LastModifier,
                LastModificationTime = x.Department.LastModificationTime,
            })
            .ToListAsync(cancellationToken);
    }
}
