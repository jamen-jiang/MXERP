using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.OperationLogs.Queries;

/// <summary>
/// 按Id查询操作日志
/// </summary>
public sealed class GetOperationLogByIdQuery : IQuery<OperationLogDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">操作日志Id</param>
    public GetOperationLogByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 操作日志Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id查询操作日志查询处理器
/// </summary>
[TransientService]
public sealed class GetOperationLogByIdQueryHandler : IQueryHandler<GetOperationLogByIdQuery, OperationLogDto>
{
    private readonly IOperationLogQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">操作日志查询服务</param>
    public GetOperationLogByIdQueryHandler(IOperationLogQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<OperationLogDto> HandleAsync(GetOperationLogByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("操作日志不存在!");
    }
}

