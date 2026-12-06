using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Posts.Queries;
using MXERP.Application.Roles.Queries;
using MXERP.Application.Users.Queries;
using MXERP.Domain.Companies;
using MXERP.Domain.Departments;
using MXERP.Domain.Posts;
using MXERP.Domain.Ranks;
using MXERP.Domain.Roles;
using MXERP.Domain.Users;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.Users;

/// <summary>
/// 用户查询服务实现: 对应 Java 侧 UserQueryServiceImpl + UserQueryMapper.xml
/// <para>Java 的 XML 里每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>Java 用 MyBatis 嵌套 select 拉角色与岗位; 这里在主表取出后一次性按 UserId 批量取回再回填, 避免 N+1。</para>
/// <para>岗位详情(公司/部门/职级)复用 <see cref="PostJoinShape"/> 与 PostMappingProfile, 与岗位查询服务保持一致。</para>
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public sealed class UserQueryService : IUserQueryService
{
    private readonly IReadOnlyRepository<User> _userRepository;
    private readonly IReadOnlyRepository<UserRole> _userRoleRepository;
    private readonly IReadOnlyRepository<UserPost> _userPostRepository;
    private readonly IReadOnlyRepository<Role> _roleRepository;
    private readonly IReadOnlyRepository<Post> _postRepository;
    private readonly IReadOnlyRepository<PostRole> _postRoleRepository;
    private readonly IReadOnlyRepository<Department> _departmentRepository;
    private readonly IReadOnlyRepository<Company> _companyRepository;
    private readonly IReadOnlyRepository<Rank> _rankRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="userRepository">用户仓储: 查询侧只依赖只读契约, 拿不到写方法</param>
    /// <param name="userRoleRepository">用户角色关联仓储</param>
    /// <param name="userPostRepository">用户岗位关联仓储</param>
    /// <param name="roleRepository">角色仓储</param>
    /// <param name="postRepository">岗位仓储</param>
    /// <param name="postRoleRepository">岗位角色关联仓储</param>
    /// <param name="departmentRepository">部门仓储</param>
    /// <param name="companyRepository">公司仓储</param>
    /// <param name="rankRepository">职级仓储</param>
    public UserQueryService(
        IReadOnlyRepository<User> userRepository,
        IReadOnlyRepository<UserRole> userRoleRepository,
        IReadOnlyRepository<UserPost> userPostRepository,
        IReadOnlyRepository<Role> roleRepository,
        IReadOnlyRepository<Post> postRepository,
        IReadOnlyRepository<PostRole> postRoleRepository,
        IReadOnlyRepository<Department> departmentRepository,
        IReadOnlyRepository<Company> companyRepository,
        IReadOnlyRepository<Rank> rankRepository)
    {
        _userRepository = userRepository;
        _userRoleRepository = userRoleRepository;
        _userPostRepository = userPostRepository;
        _roleRepository = roleRepository;
        _postRepository = postRepository;
        _postRoleRepository = postRoleRepository;
        _departmentRepository = departmentRepository;
        _companyRepository = companyRepository;
        _rankRepository = rankRepository;
    }

    /// <inheritdoc />
    public async Task<UserDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        IQueryable<User> queryable = await _userRepository.GetQueryableAsync();

        UserDto? dto = await queryable
            .Where(x => x.Id == id)
            .ProjectToType<UserDto>()
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
        {
            return null;
        }

        await FillDetailsAsync(new List<UserDto> { dto }, cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    public async Task<UserDto?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default)
    {
        IQueryable<User> queryable = await _userRepository.GetQueryableAsync();

        UserDto? dto = await queryable
            .Where(x => x.UserName == userName)
            .ProjectToType<UserDto>()
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
        {
            return null;
        }

        await FillDetailsAsync(new List<UserDto> { dto }, cancellationToken);
        return dto;
    }

    /// <inheritdoc />
    /// <remarks>
    /// 公司/部门/职级过滤对齐 Java 的 EXISTS 写法: 用户 -> User_Post -> Post -> Department 逐层关联,
    /// 这里先算出满足条件的岗位Id集合, 再用 UserPosts.Any 表达同一个 EXISTS。
    /// </remarks>
    public async Task<PagedResultDto<UserDto>> GetPageAsync(GetPageUsersQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<User> queryable = await _userRepository.GetQueryableAsync();

        queryable = queryable
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Name.Contains(query.Name!))
            .WhereIf(!query.UserName.IsNullOrWhiteSpace(), x => x.UserName.Contains(query.UserName!))
            .WhereIf(!query.Email.IsNullOrWhiteSpace(), x => x.Email != null && x.Email.Contains(query.Email!))
            .WhereIf(query.PostId is > 0, x => x.UserPosts.Any(post => post.PostId == query.PostId!.Value));

        if (query.CompanyId is > 0 || query.DepartmentId is > 0 || query.RankId is > 0)
        {
            IQueryable<long> matchedPostIds = await BuildMatchedPostIdsAsync(query, cancellationToken);
            queryable = queryable.Where(x => x.UserPosts.Any(post => matchedPostIds.Contains(post.PostId)));
        }

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // Java 侧 getPage 是 ORDER BY u.CreatedOn DESC
        List<UserDto> list = await queryable
            .OrderByDescending(x => x.CreationTime)
            .PageBy(query)
            .ProjectToType<UserDto>()
            .ToListAsync(cancellationToken);

        await FillDetailsAsync(list, cancellationToken);
        return new PagedResultDto<UserDto>(totalCount, list);
    }

    /// <summary>
    /// 按公司/部门/职级过滤出岗位Id集合(对应 Java 的 EXISTS 子查询里那层 INNER JOIN)
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>岗位Id查询</returns>
    private async Task<IQueryable<long>> BuildMatchedPostIdsAsync(GetPageUsersQuery query, CancellationToken cancellationToken)
    {
        _ = cancellationToken;

        IQueryable<Post> posts = await _postRepository.GetQueryableAsync();
        IQueryable<Department> departments = await _departmentRepository.GetQueryableAsync();

        return from post in posts
               join department in departments on post.DepartmentId equals department.Id
               where (query.CompanyId == null || query.CompanyId <= 0 || department.CompanyId == query.CompanyId.Value)
                     && (query.DepartmentId == null || query.DepartmentId <= 0 || post.DepartmentId == query.DepartmentId.Value)
                     && (query.RankId == null || query.RankId <= 0 || post.RankId == query.RankId.Value)
               select post.Id;
    }

    /// <summary>
    /// 批量回填角色与岗位
    /// </summary>
    /// <param name="list">用户列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillDetailsAsync(List<UserDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> userIds = list.Select(x => x.Id).ToList();

        List<RoleDto> roles = await GetRolesAsync(userIds, cancellationToken);
        List<(long UserId, long RoleId)> roleLinks = await GetRoleLinksAsync(userIds, cancellationToken);

        List<PostDto> posts = await GetPostsAsync(userIds, cancellationToken);
        List<(long UserId, long PostId)> postLinks = await GetPostLinksAsync(userIds, cancellationToken);

        ILookup<long, RoleDto> roleLookup = roles.ToLookup(x => x.Id);
        ILookup<long, PostDto> postLookup = posts.ToLookup(x => x.Id);

        foreach (UserDto dto in list)
        {
            dto.Roles = roleLinks
                .Where(x => x.UserId == dto.Id)
                .Select(x => roleLookup[x.RoleId].FirstOrDefault())
                .Where(x => x is not null)
                .Select(x => x!)
                .ToList();

            dto.Posts = postLinks
                .Where(x => x.UserId == dto.Id)
                .Select(x => postLookup[x.PostId].FirstOrDefault())
                .Where(x => x is not null)
                .Select(x => x!)
                .ToList();
        }
    }

    /// <summary>
    /// 按用户Id集合取角色(Java: RoleQueryMapper.getListByUserId, ORDER BY r.CreatedOn DESC)
    /// </summary>
    /// <param name="userIds">用户Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>角色列表</returns>
    private async Task<List<RoleDto>> GetRolesAsync(List<long> userIds, CancellationToken cancellationToken)
    {
        IQueryable<UserRole> userRoles = await _userRoleRepository.GetQueryableAsync();
        IQueryable<Role> roles = await _roleRepository.GetQueryableAsync();

        return await (from userRole in userRoles
                      join role in roles on userRole.RoleId equals role.Id
                      where userRole.UserId != null && userIds.Contains(userRole.UserId.Value)
                      orderby role.CreationTime descending
                      select role)
            .ProjectToType<RoleDto>()
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 按用户Id集合取「用户 -> 角色」关联, 顺序与 <see cref="GetRolesAsync"/> 一致
    /// </summary>
    /// <param name="userIds">用户Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>关联行</returns>
    private async Task<List<(long UserId, long RoleId)>> GetRoleLinksAsync(List<long> userIds, CancellationToken cancellationToken)
    {
        IQueryable<UserRole> userRoles = await _userRoleRepository.GetQueryableAsync();
        IQueryable<Role> roles = await _roleRepository.GetQueryableAsync();

        var rows = await (from userRole in userRoles
                          join role in roles on userRole.RoleId equals role.Id
                          where userRole.UserId != null && userIds.Contains(userRole.UserId.Value)
                          orderby role.CreationTime descending
                          select new { UserId = userRole.UserId!.Value, userRole.RoleId })
            .ToListAsync(cancellationToken);

        return rows.Select(x => (x.UserId, x.RoleId)).ToList();
    }

    /// <summary>
    /// 按用户Id集合取岗位详情(Java: PostQueryMapper.getListByUserId, 无 ORDER BY)
    /// </summary>
    /// <param name="userIds">用户Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>岗位列表</returns>
    private async Task<List<PostDto>> GetPostsAsync(List<long> userIds, CancellationToken cancellationToken)
    {
        List<(long UserId, long PostId)> links = await GetPostLinksAsync(userIds, cancellationToken);
        List<long> postIds = links.Select(x => x.PostId).Distinct().ToList();
        if (postIds.Count == 0)
        {
            return new List<PostDto>();
        }

        IQueryable<Post> posts = await _postRepository.GetQueryableAsync();
        IQueryable<Department> departments = await _departmentRepository.GetQueryableAsync();
        IQueryable<Company> companies = await _companyRepository.GetQueryableAsync();
        IQueryable<Rank> ranks = await _rankRepository.GetQueryableAsync();

        IQueryable<PostJoinShape> shapes = from post in posts
                                           join department in departments on post.DepartmentId equals department.Id into departmentJoined
                                           from department in departmentJoined.DefaultIfEmpty()
                                           join company in companies on (long?)department!.CompanyId equals company.Id into companyJoined
                                           from company in companyJoined.DefaultIfEmpty()
                                           join rank in ranks on post.RankId equals rank.Id into rankJoined
                                           from rank in rankJoined.DefaultIfEmpty()
                                           where postIds.Contains(post.Id)
                                           select new PostJoinShape
                                           {
                                               Post = post,
                                               Department = department,
                                               Company = company,
                                               Rank = rank,
                                           };

        List<PostDto> list = await shapes
            .ProjectToType<PostDto>()
            .ToListAsync(cancellationToken);

        await FillPostRolesAsync(list, cancellationToken);
        return list;
    }

    /// <summary>
    /// 按用户Id集合取「用户 -> 岗位」关联(顺序与 Java 一致: 不排序)
    /// </summary>
    /// <param name="userIds">用户Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>关联行</returns>
    private async Task<List<(long UserId, long PostId)>> GetPostLinksAsync(List<long> userIds, CancellationToken cancellationToken)
    {
        IQueryable<UserPost> userPosts = await _userPostRepository.GetQueryableAsync();

        var rows = await (from userPost in userPosts
                          where userPost.UserId != null && userIds.Contains(userPost.UserId.Value)
                          select new { UserId = userPost.UserId!.Value, userPost.PostId })
            .ToListAsync(cancellationToken);

        return rows.Select(x => (x.UserId, x.PostId)).ToList();
    }

    /// <summary>
    /// 批量回填岗位的角色列表(Java: PostResultMap 的 roles 嵌套 select)
    /// </summary>
    /// <param name="list">岗位列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillPostRolesAsync(List<PostDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> postIds = list.Select(x => x.Id).ToList();

        IQueryable<PostRole> postRoles = await _postRoleRepository.GetQueryableAsync();
        IQueryable<Role> roles = await _roleRepository.GetQueryableAsync();

        var rows = await (from postRole in postRoles
                          join role in roles on postRole.RoleId equals role.Id
                          where postRole.PostId != null && postIds.Contains(postRole.PostId.Value)
                          orderby role.CreationTime descending
                          select new { PostId = postRole.PostId!.Value, role.Id })
            .ToListAsync(cancellationToken);

        List<long> roleIds = rows.Select(x => x.Id).Distinct().ToList();
        ILookup<long, RoleDto> roleLookup = (await roles
            .Where(x => roleIds.Contains(x.Id))
            .ProjectToType<RoleDto>()
            .ToListAsync(cancellationToken))
            .ToLookup(x => x.Id);

        ILookup<long, long> roleIdLookup = rows.ToLookup(x => x.PostId, x => x.Id);

        foreach (PostDto dto in list)
        {
            dto.Roles = roleIdLookup[dto.Id]
                .Select(roleId => roleLookup[roleId].FirstOrDefault())
                .Where(role => role is not null)
                .Select(role => role!)
                .ToList();
        }
    }
}
