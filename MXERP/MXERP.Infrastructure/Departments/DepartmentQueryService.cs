using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Departments.Queries;
using MXERP.Application.Summarys;
using MXERP.Infrastructure.EFCore;
using Snow.DependencyInjection;

namespace MXERP.Infrastructure.Departments;

/// <summary>
/// 部门查询服务实现: 对应 Java 侧 DepartmentQueryServiceImpl + DepartmentQueryMapper.xml
/// <para>Java 的 XML 是 Department LEFT JOIN Company LEFT JOIN Department(自连接取父级), 这里直接使用
/// <see cref="MXERPReadOnlyDbContext.DepartmentSummary"/>。</para>
/// <para>Java 的 XML 里每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>缓存只在控制器动作上(对应 Java 侧 @Cacheable/@CacheEvict 的位置), 这一层不缓存也不读缓存。</para>
/// <para>过滤与条件判断用 Snow 的 <c>WhereIf</c> 扩展(命名空间 <c>System.Linq</c>)。</para>
/// </summary>
[ScopedService]
public class DepartmentQueryService : IDepartmentQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    public DepartmentQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<DepartmentDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.DepartmentSummary
            .Where(x => x.Department.Id == id)
            .ProjectToType<DepartmentDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<DepartmentDto>> GetListAsync(GetDepartmentsQuery query, CancellationToken cancellationToken = default)
    {
        // 与 Java 侧 Mapper 的判断一致: 公司Id 大于 0 才过滤, 父Id 非空才过滤
        return await _context.DepartmentSummary
            .WhereIf(query.CompanyId is > 0, x => x.Department.CompanyId == query.CompanyId!.Value)
            .WhereIf(query.ParentId is not null, x => x.Department.ParentId == query.ParentId)
            .OrderBy(x => x.Department.Sort)
            .ThenBy(x => x.Department.Id)
            .ProjectToType<DepartmentDto>()
            .ToListAsync(cancellationToken);
    }
}
