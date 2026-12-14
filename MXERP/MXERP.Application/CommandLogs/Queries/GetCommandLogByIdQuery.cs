using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.CommandLogs.Queries;

/// <summary>
/// 按Id查询命令日志
/// </summary>
public sealed class GetCommandLogByIdQuery : IQuery<CommandLogDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">命令日志Id</param>
    public GetCommandLogByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 命令日志Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id查询命令日志查询处理器
/// </summary>
[TransientService]
public sealed class GetCommandLogByIdQueryHandler : IQueryHandler<GetCommandLogByIdQuery, CommandLogDto>
{
    private readonly ICommandLogQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">命令日志查询服务</param>
    public GetCommandLogByIdQueryHandler(ICommandLogQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<CommandLogDto> HandleAsync(GetCommandLogByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("命令日志不存在!");
    }
}
