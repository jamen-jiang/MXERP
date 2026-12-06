using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Roles.Queries;
using MXERP.Domain.Roles;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Roles;

/// <summary>
/// 角色查询服务实现: 对应 Java 侧 RoleQueryServiceImpl
/// </summary>
/// <remarks>
/// 只依赖只读仓储 <see cref="IReadOnlyRepository{TEntity}"/>, 拿不到写方法;
/// 投影用 Mapster 的 ProjectToType 下推到 SQL, 不在内存里映射。
/// <para>Java 侧 RoleQueryMapper.xml 的 From 只有 <c>FROM Role r</c>, 没有任何关联,
/// 所以这里不需要 JoinShape; 成员名与聚合对齐, 映射规则见 <see cref="MXERP.Application.Roles.RoleMappingProfile"/>。</para>
/// </remarks>
[Dependency(ServiceLifetime.Scoped)]
public class RoleQueryService : IRoleQueryService
{
    private readonly IReadOnlyRepository<Role> _roleRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="roleRepository">角色只读仓储</param>
    public RoleQueryService(IReadOnlyRepository<Role> roleRepository)
    {
        _roleRepository = roleRepository;
    }

    /// <inheritdoc />
    public async Task<RoleDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<Role> queryable = await _roleRepository.GetQueryableAsync();

        return await queryable
            .Where(x => x.Id == id)
            .ProjectToType<RoleDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    /// <remarks>
    /// 与 Java 的 getList 一致: 不带 ORDER BY。
    /// </remarks>
    public async Task<List<RoleDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<Role> queryable = await _roleRepository.GetQueryableAsync();

        return await queryable
            .ProjectToType<RoleDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<RoleDto>> GetPageAsync(GetPageRolesQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<Role> queryable = await _roleRepository.GetQueryableAsync();

        // WhereIf: 条件不成立时原样返回, 避免为每个可选过滤写一个分支
        queryable = queryable.WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Name.Contains(query.Name!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // Java 侧 getPage 是 ORDER BY r.CreatedOn DESC
        List<RoleDto> list = await queryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ProjectToType<RoleDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<RoleDto>(totalCount, list);
    }
}
