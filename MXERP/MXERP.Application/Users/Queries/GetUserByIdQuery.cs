using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Users.Queries;

/// <summary>
/// 按Id查询用户(对应 Java 的 GetUserByIdQuery)
/// </summary>
public sealed class GetUserByIdQuery : IQuery<UserDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">用户Id</param>
    public GetUserByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 用户Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id查询用户处理器
/// </summary>
[TransientService]
public sealed class GetUserByIdQueryHandler : IQueryHandler<GetUserByIdQuery, UserDto>
{
    private readonly IUserQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">用户查询服务</param>
    public GetUserByIdQueryHandler(IUserQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<UserDto> HandleAsync(GetUserByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken) ?? throw new UserFriendlyException("用户不存在!");
    }
}
