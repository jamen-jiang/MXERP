using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Users.Queries;
using MXERP.Application.Summarys;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Users;

/// <summary>
/// 用户查询服务实现: 对应 Java 侧 UserQueryServiceImpl + UserQueryMapper.xml
/// <para>Java 的 XML 里每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>岗位与角色由 UserSummary 的集合投影直接映射, 避免主表取出后逐条回填。</para>
/// </summary>
[ScopedService]
public sealed class UserQueryService : IUserQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public UserQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<UserDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.UserSummary
            .Where(x => x.User.Id == id)
            .ProjectToType<UserDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<UserDto?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default)
    {
        return await _context.UserSummary
            .Where(x => x.User.UserName == userName)
            .ProjectToType<UserDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    /// <remarks>
    /// 公司/部门/职级过滤对齐 Java 的 EXISTS 写法: 用户 -> User_Post -> Post -> Department 逐层关联,
    /// 这里先算出满足条件的岗位Id集合, 再用 UserPosts.Any 表达同一个 EXISTS。
    /// </remarks>
    public async Task<PagedResultDto<UserDto>> GetPageAsync(GetPageUsersQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<UserSummary> queryable = _context.UserSummary;

        queryable = queryable
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.User.Name.Contains(query.Name!))
            .WhereIf(!query.UserName.IsNullOrWhiteSpace(), x => x.User.UserName.Contains(query.UserName!))
            .WhereIf(!query.Email.IsNullOrWhiteSpace(), x => x.User.Email != null && x.User.Email.Contains(query.Email!))
            .WhereIf(query.PostId is > 0, x => x.User.UserPosts.Any(post => post.PostId == query.PostId!.Value));

        if (query.CompanyId is > 0 || query.DepartmentId is > 0 || query.RankId is > 0)
        {
            IQueryable<long> matchedPostIds = await BuildMatchedPostIdsAsync(query, cancellationToken);
            queryable = queryable.Where(x => x.User.UserPosts.Any(post => matchedPostIds.Contains(post.PostId)));
        }

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // Java 侧 getPage 是 ORDER BY u.CreationTime DESC
        List<UserDto> list = await queryable
            .OrderByDescending(x => x.User.CreationTime)
            .PageBy(query)
            .ProjectToType<UserDto>()
            .ToListAsync(cancellationToken);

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

        return from post in _context.Post
               join department in _context.Department on post.DepartmentId equals department.Id
               where (query.CompanyId == null || query.CompanyId <= 0 || department.CompanyId == query.CompanyId.Value)
                     && (query.DepartmentId == null || query.DepartmentId <= 0 || post.DepartmentId == query.DepartmentId.Value)
                     && (query.RankId == null || query.RankId <= 0 || post.RankId == query.RankId.Value)
               select post.Id;
    }
}
