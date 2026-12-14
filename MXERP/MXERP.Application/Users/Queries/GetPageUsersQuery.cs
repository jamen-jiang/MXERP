using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Users.Queries;

/// <summary>
/// 分页查询用户列表(对应 Java 的 GetPageUsersQuery)
/// <para>公司/部门/职级不是用户上的字段, Java 侧通过 EXISTS 关联到 User_Post -> Post -> Department 上过滤, 这里同样处理。</para>
/// </summary>
public sealed class GetPageUsersQuery : PagedResultRequestDto, IQuery<PagedResultDto<UserDto>>
{
    /// <summary>
    /// 公司Id
    /// </summary>
    public long? CompanyId { get; set; }

    /// <summary>
    /// 部门Id
    /// </summary>
    public long? DepartmentId { get; set; }

    /// <summary>
    /// 岗位Id
    /// </summary>
    public long? PostId { get; set; }

    /// <summary>
    /// 职级Id
    /// </summary>
    public long? RankId { get; set; }

    /// <summary>
    /// 用户名称
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 账号
    /// </summary>
    public string? UserName { get; set; }

    /// <summary>
    /// 邮箱
    /// </summary>
    public string? Email { get; set; }
}

/// <summary>
/// 分页查询用户列表处理器
/// </summary>
[TransientService]
public sealed class GetPageUsersQueryHandler : IQueryHandler<GetPageUsersQuery, PagedResultDto<UserDto>>
{
    private readonly IUserQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">用户查询服务</param>
    public GetPageUsersQueryHandler(IUserQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<UserDto>> HandleAsync(GetPageUsersQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
