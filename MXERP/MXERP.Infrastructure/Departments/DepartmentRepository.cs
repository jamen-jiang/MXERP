using Microsoft.EntityFrameworkCore;
using MXERP.Domain.Departments;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Departments;

/// <summary>
/// 部门仓储实现(对应 Java DepartmentRepository), 复用框架 EfRepository
/// </summary>
[ScopedService]
public class DepartmentRepository : EfRepository<MXERPDbContext, Department>, IDepartmentRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public DepartmentRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<List<Department>> GetListByIdsAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        return await (await GetQueryableAsync()).Where(x => ids.Contains(x.Id)).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<Department>> GetListByIdsOrDescendantsAsync(IReadOnlyCollection<long> ids, CancellationToken cancellationToken = default)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        long[] values = ids.Distinct().ToArray();
        List<string> patterns = values.Select(x => x.ToString()).ToList();

        IQueryable<Department> query = await GetQueryableAsync();
        List<Department> all = await query.ToListAsync(cancellationToken);

        return all.Where(x => IsSelfOrDescendant(x, values)).ToList();
    }

    /// <inheritdoc />
    public async Task<Department?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).FirstOrDefaultAsync(x => x.Code == code, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<Department>> GetWithChildrenAsync(long id, CancellationToken cancellationToken = default)
    {
        string idStr = id.ToString();
        return await (await GetQueryableAsync())
            .Where(x => x.Id == id
                || (x.Level != null && (x.Level == idStr || x.Level.StartsWith(idStr + ",") || x.Level.EndsWith("," + idStr) || x.Level.Contains("," + idStr + ","))))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<Department>> GetListByParentIdAsync(long parentId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).Where(x => x.ParentId == parentId).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByCodeAndCompanyIdExcludeIdAsync(string code, long companyId, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.Code == code && x.CompanyId == companyId && x.Id != id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByNameAndCompanyIdExcludeIdAsync(string name, long companyId, long? id = null, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.Name == name && x.CompanyId == companyId && x.Id != id, cancellationToken);
    }

    /// <summary>
    /// 判断部门是否属于给定Id集合或其后代
    /// <para>Level 是逗号分隔的祖先路径串, 命中任意一个祖先即视为后代。</para>
    /// </summary>
    /// <param name="department">部门</param>
    /// <param name="ids">祖先Id集合</param>
    /// <returns>命中返回 true</returns>
    private static bool IsSelfOrDescendant(Department department, long[] ids)
    {
        if (ids.Contains(department.Id))
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(department.Level))
        {
            return false;
        }

        HashSet<string> segments = department.Level.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToHashSet();
        return ids.Any(x => segments.Contains(x.ToString()));
    }
}
