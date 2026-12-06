using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Posts.Queries;
using MXERP.Application.Roles.Queries;
using MXERP.Domain.Companies;
using MXERP.Domain.Departments;
using MXERP.Domain.Posts;
using MXERP.Domain.Ranks;
using MXERP.Domain.Roles;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Posts;

/// <summary>
/// 岗位查询服务实现: 对应 Java 侧 PostQueryServiceImpl + PostQueryMapper.xml
/// <para>Java 的 XML 里每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>Java 用 LEFT JOIN Department, 再 LEFT JOIN Company(通过 Department.CompanyId), 再 LEFT JOIN Rank;
/// 这里同样左连接, 先把连接结果投影成 <see cref="PostJoinShape"/>, 再由 PostMappingProfile 摊平成 <see cref="PostDto"/>。</para>
/// <para>Java 用 MyBatis 嵌套 select 拉角色列表; 这里在主表取出后一次性按 PostId 批量取角色再回填, 避免 N+1。</para>
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public sealed class PostQueryService : IPostQueryService
{
    private readonly IReadOnlyRepository<Post> _postRepository;
    private readonly IReadOnlyRepository<Department> _departmentRepository;
    private readonly IReadOnlyRepository<Company> _companyRepository;
    private readonly IReadOnlyRepository<Rank> _rankRepository;
    private readonly IReadOnlyRepository<PostRole> _postRoleRepository;
    private readonly IReadOnlyRepository<Role> _roleRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="postRepository">岗位仓储: 查询侧只依赖只读契约, 拿不到写方法</param>
    /// <param name="departmentRepository">部门仓储</param>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="rankRepository">职级仓储</param>
    /// <param name="postRoleRepository">岗位角色关联仓储</param>
    /// <param name="roleRepository">角色仓储</param>
    public PostQueryService(
        IReadOnlyRepository<Post> postRepository,
        IReadOnlyRepository<Department> departmentRepository,
        IReadOnlyRepository<Company> companyRepository,
        IReadOnlyRepository<Rank> rankRepository,
        IReadOnlyRepository<PostRole> postRoleRepository,
        IReadOnlyRepository<Role> roleRepository)
    {
        _postRepository = postRepository;
        _departmentRepository = departmentRepository;
        _companyRepository = companyRepository;
        _rankRepository = rankRepository;
        _postRoleRepository = postRoleRepository;
        _roleRepository = roleRepository;
    }

    /// <inheritdoc />
    public async Task<PostDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<Post> queryable = await _postRepository.GetQueryableAsync();
        IQueryable<PostJoinShape> projected = await ProjectAsync(queryable.Where(x => x.Id == id));

        PostDto? dto = await projected
            .ProjectToType<PostDto>()
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
        {
            return null;
        }

        dto.Roles = await GetRolesAsync(new List<long> { dto.Id }, cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    /// <remarks>
    /// 与 Java 的 getList 一致: 不带 ORDER BY。
    /// </remarks>
    public async Task<List<PostDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        IQueryable<Post> queryable = await _postRepository.GetQueryableAsync();
        IQueryable<PostJoinShape> projected = await ProjectAsync(queryable);

        List<PostDto> list = await projected
            .ProjectToType<PostDto>()
            .ToListAsync(cancellationToken);

        await FillRolesAsync(list, cancellationToken);
        return list;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<PostDto>> GetPageAsync(GetPagePostsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<Post> queryable = await _postRepository.GetQueryableAsync();
        IQueryable<PostJoinShape> projected = await ProjectAsync(queryable);

        // Java: companyId > 0 时按 d.CompanyId 过滤(公司来自部门), departmentId / rankId 同理
        projected = projected
            .WhereIf(query.CompanyId is > 0, x => x.Department != null && x.Department.CompanyId == query.CompanyId!.Value)
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Post.Name.Contains(query.Name!))
            .WhereIf(query.DepartmentId is > 0, x => x.Post.DepartmentId == query.DepartmentId!.Value)
            .WhereIf(query.RankId is > 0, x => x.Post.RankId == query.RankId!.Value);

        // 总数要在分页之前取
        int totalCount = await projected.CountAsync(cancellationToken);

        // Java 侧 getPage 是 ORDER BY p.CreatedOn DESC
        List<PostDto> list = await projected
            .OrderByDescending(x => x.Post.CreationTime)
            .PageBy(query)
            .ProjectToType<PostDto>()
            .ToListAsync(cancellationToken);

        await FillRolesAsync(list, cancellationToken);
        return new PagedResultDto<PostDto>(totalCount, list);
    }

    /// <summary>
    /// 中间形状: 岗位左连接部门, 部门左连接公司, 岗位左连接职级
    /// </summary>
    /// <param name="queryable">岗位查询</param>
    /// <returns>中间形状查询</returns>
    private async Task<IQueryable<PostJoinShape>> ProjectAsync(IQueryable<Post> queryable)
    {
        IQueryable<Department> departments = await _departmentRepository.GetQueryableAsync();
        IQueryable<Company> companies = await _companyRepository.GetQueryableAsync();
        IQueryable<Rank> ranks = await _rankRepository.GetQueryableAsync();

        return from post in queryable
               join department in departments on post.DepartmentId equals department.Id into departmentJoined
               from department in departmentJoined.DefaultIfEmpty()
               join company in companies on (long?)department!.CompanyId equals company.Id into companyJoined
               from company in companyJoined.DefaultIfEmpty()
               join rank in ranks on post.RankId equals rank.Id into rankJoined
               from rank in rankJoined.DefaultIfEmpty()
               select new PostJoinShape
               {
                   Post = post,
                   Department = department,
                   Company = company,
                   Rank = rank,
               };
    }

    /// <summary>
    /// 批量回填角色列表
    /// </summary>
    /// <param name="list">岗位列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillRolesAsync(List<PostDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> postIds = list.Select(x => x.Id).ToList();
        List<RoleDto> roles = await GetRolesAsync(postIds, cancellationToken);

        // 一次取出全部关联行, 再按 PostId 分组, 避免每个岗位都查一次
        IQueryable<PostRole> postRoles = await _postRoleRepository.GetQueryableAsync();
        ILookup<long, long> roleIdLookup = postRoles
            .Where(x => x.PostId != null && postIds.Contains(x.PostId.Value))
            .Select(x => new { PostId = x.PostId!.Value, x.RoleId })
            .ToLookup(x => x.PostId, x => x.RoleId);

        ILookup<long, RoleDto> roleLookup = roles.ToLookup(x => x.Id);

        foreach (PostDto dto in list)
        {
            dto.Roles = roleIdLookup[dto.Id]
                .Select(roleId => roleLookup[roleId].FirstOrDefault())
                .Where(role => role is not null)
                .Select(role => role!)
                .ToList();
        }
    }

    /// <summary>
    /// 按岗位Id集合取角色(Java: RoleQueryMapper.getListByPostId, ORDER BY r.CreatedOn DESC)
    /// </summary>
    /// <param name="postIds">岗位Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>角色列表</returns>
    private async Task<List<RoleDto>> GetRolesAsync(List<long> postIds, CancellationToken cancellationToken)
    {
        IQueryable<PostRole> postRoles = await _postRoleRepository.GetQueryableAsync();
        IQueryable<Role> roles = await _roleRepository.GetQueryableAsync();

        return await (from postRole in postRoles
                      join role in roles on postRole.RoleId equals role.Id
                      where postRole.PostId != null && postIds.Contains(postRole.PostId.Value)
                      orderby role.CreationTime descending
                      select role)
            .ProjectToType<RoleDto>()
            .ToListAsync(cancellationToken);
    }
}
