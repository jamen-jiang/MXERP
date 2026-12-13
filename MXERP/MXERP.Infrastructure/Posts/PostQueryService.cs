using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.Posts.Queries;
using MXERP.Application.Views;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Posts;

/// <summary>
/// 岗位查询服务实现: 对应 Java 侧 PostQueryServiceImpl + PostQueryMapper.xml
/// <para>Java 的 XML 里每个查询都手写 AND IsDeleted = 0, C# 由全局软删过滤器负责, 这里不再重复。</para>
/// <para>岗位视图 PostSummary 已包含部门/公司/职级/角色, 直接投影为 <see cref="PostDto"/>。</para>
/// </summary>
[ScopedService]
public sealed class PostQueryService : IPostQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public PostQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<PostDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.PostSummary
            .Where(x => x.Post.Id == id)
            .ProjectToType<PostDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    /// <remarks>
    /// 与 Java 的 getList 一致: 不带 ORDER BY。
    /// </remarks>
    public async Task<List<PostDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        return await _context.PostSummary
            .ProjectToType<PostDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<PostDto>> GetPageAsync(GetPagePostsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<PostSummary> queryable = _context.PostSummary;

        // Java: companyId > 0 时按 d.CompanyId 过滤(公司来自部门), departmentId / rankId 同理
        queryable = queryable
            .WhereIf(query.CompanyId is > 0, x => x.DepartmentSummary != null && x.DepartmentSummary.Company != null && x.DepartmentSummary.Company.Id == query.CompanyId!.Value)
            .WhereIf(!query.Name.IsNullOrWhiteSpace(), x => x.Post.Name.Contains(query.Name!))
            .WhereIf(query.DepartmentId is > 0, x => x.Post.DepartmentId == query.DepartmentId!.Value)
            .WhereIf(query.RankId is > 0, x => x.Post.RankId == query.RankId!.Value);

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // Java 侧 getPage 是 ORDER BY p.CreationTime DESC
        List<PostDto> list = await queryable
            .OrderByDescending(x => x.Post.CreationTime)
            .PageBy(query)
            .ProjectToType<PostDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<PostDto>(totalCount, list);
    }
}