using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SerialNumbers.Queries;

/// <summary>
/// 分页查询流水号: 分页字段来自 <see cref="PagedResultRequestDto"/>(对应 Java 的 GetPageSerialNumbersQuery)
/// </summary>
public sealed class GetPageSerialNumbersQuery : PagedResultRequestDto, IQuery<PagedResultDto<SerialNumberDto>>
{
    /// <summary>
    /// 类型(可空, 精确匹配)
    /// </summary>
    public string? Type { get; set; }
}

/// <summary>
/// 分页查询流水号处理器
/// </summary>
[TransientService]
public sealed class GetPageSerialNumbersQueryHandler : IQueryHandler<GetPageSerialNumbersQuery, PagedResultDto<SerialNumberDto>>
{
    private readonly ISerialNumberQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">流水号查询服务</param>
    public GetPageSerialNumbersQueryHandler(ISerialNumberQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<SerialNumberDto>> HandleAsync(GetPageSerialNumbersQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}

