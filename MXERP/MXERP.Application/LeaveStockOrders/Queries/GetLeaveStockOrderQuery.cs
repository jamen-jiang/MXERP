using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockOrders.Queries;

/// <summary>
/// 按Id或单号获取出库单(对应 Java GetLeaveStockOrderQuery)
/// </summary>
public sealed class GetLeaveStockOrderQuery : IQuery<LeaveStockOrderDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">出库单Id(可空)</param>
    /// <param name="number">出库单号(可空)</param>
    public GetLeaveStockOrderQuery(long? id, string? number)
    {
        Id = id;
        Number = number;
    }

    /// <summary>
    /// 出库单Id(可空)
    /// </summary>
    public long? Id { get; private set; }

    /// <summary>
    /// 出库单号(可空)
    /// </summary>
    public string? Number { get; private set; }
}

/// <summary>
/// 按Id或单号获取出库单处理器
/// </summary>
[TransientService]
public sealed class GetLeaveStockOrderQueryHandler
    : IQueryHandler<GetLeaveStockOrderQuery, LeaveStockOrderDto>
{
    private readonly ILeaveStockOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出库单查询服务</param>
    public GetLeaveStockOrderQueryHandler(ILeaveStockOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<LeaveStockOrderDto> HandleAsync(
        GetLeaveStockOrderQuery query,
        CancellationToken cancellationToken
    )
    {
        return await _queryService.GetByIdOrNumberAsync(query.Id, query.Number, cancellationToken)
            ?? throw new UserFriendlyException("出库单不存在!");
    }
}
