using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Positions.Queries;

/// <summary>
/// 按Id查询仓位(对应 Java 的 GetPositionByIdQuery)
/// </summary>
public sealed class GetPositionByIdQuery : IQuery<PositionDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">仓位Id</param>
    public GetPositionByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 仓位Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id查询仓位处理器
/// </summary>
[TransientService]
public sealed class GetPositionByIdQueryHandler : IQueryHandler<GetPositionByIdQuery, PositionDto>
{
    private readonly IPositionQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">仓位查询服务</param>
    public GetPositionByIdQueryHandler(IPositionQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<PositionDto> HandleAsync(GetPositionByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("仓位不存在!");
    }
}
