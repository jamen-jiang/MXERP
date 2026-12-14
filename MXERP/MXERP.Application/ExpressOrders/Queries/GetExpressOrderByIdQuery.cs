using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.ExpressOrders.Queries;

/// <summary>
/// 按Id获取快递单
/// </summary>
public sealed class GetExpressOrderByIdQuery : IQuery<ExpressOrderDto>
{
    /// <summary>
    /// 无参构造
    /// </summary>
    public GetExpressOrderByIdQuery()
    {
    }

    /// <summary>
    /// 有参构造
    /// </summary>
    /// <param name="id">快递单Id</param>
    public GetExpressOrderByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 快递单Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 按Id获取快递单查询处理器
/// </summary>
[TransientService]
public sealed class GetExpressOrderByIdQueryHandler : IQueryHandler<GetExpressOrderByIdQuery, ExpressOrderDto>
{
    private readonly IExpressOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">快递单查询服务</param>
    public GetExpressOrderByIdQueryHandler(IExpressOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<ExpressOrderDto> HandleAsync(GetExpressOrderByIdQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        ExpressOrderDto? dto = await _queryService.GetByIdAsync(query.Id, cancellationToken);
        if (dto is null)
        {
            throw new UserFriendlyException("快递单不存在!");
        }

        return dto;
    }
}
