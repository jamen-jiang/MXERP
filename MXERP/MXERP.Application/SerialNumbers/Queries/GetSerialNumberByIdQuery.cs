using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SerialNumbers.Queries;

/// <summary>
/// 按Id查询流水号(对应 Java 的 GetSerialNumberByIdQuery)
/// </summary>
public sealed class GetSerialNumberByIdQuery : IQuery<SerialNumberDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">流水号Id</param>
    public GetSerialNumberByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 流水号Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id查询流水号处理器
/// </summary>
[TransientService]
public sealed class GetSerialNumberByIdQueryHandler : IQueryHandler<GetSerialNumberByIdQuery, SerialNumberDto>
{
    private readonly ISerialNumberQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">流水号查询服务</param>
    public GetSerialNumberByIdQueryHandler(ISerialNumberQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<SerialNumberDto> HandleAsync(GetSerialNumberByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken) ?? throw new UserFriendlyException("流水号不存在!");
    }
}

