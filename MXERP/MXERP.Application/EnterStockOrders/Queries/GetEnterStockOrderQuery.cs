using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.EnterStockOrders.Queries;

/// <summary>
/// 按Id或单号获取入库单(对应 Java GetEnterStockOrderQuery)
/// </summary>
public sealed class GetEnterStockOrderQuery : IQuery<EnterStockOrderDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">入库单Id(可空)</param>
    /// <param name="number">入库单号(可空)</param>
    public GetEnterStockOrderQuery(long? id, string? number)
    {
        Id = id;
        Number = number;
    }

    /// <summary>
    /// 入库单Id(可空)
    /// </summary>
    public long? Id { get; private set; }

    /// <summary>
    /// 入库单号(可空)
    /// </summary>
    public string? Number { get; private set; }
}

/// <summary>
/// 按Id或单号获取入库单处理器
/// </summary>
[TransientService]
public sealed class GetEnterStockOrderQueryHandler
    : IQueryHandler<GetEnterStockOrderQuery, EnterStockOrderDto>
{
    private readonly IEnterStockOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">入库单查询服务</param>
    public GetEnterStockOrderQueryHandler(IEnterStockOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<EnterStockOrderDto> HandleAsync(
        GetEnterStockOrderQuery query,
        CancellationToken cancellationToken
    )
    {
        return await _queryService.GetByIdOrNumberAsync(query.Id, query.Number, cancellationToken)
            ?? throw new UserFriendlyException("入库单不存在!");
    }
}
