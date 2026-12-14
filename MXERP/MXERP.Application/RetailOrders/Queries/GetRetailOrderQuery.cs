using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// 查询散镜订单详情(对应 Java GetRetailOrderQuery)
/// </summary>
public sealed class GetRetailOrderQuery : IQuery<RetailOrderDto?>
{
    /// <summary>
    /// 构造器(无参: 都查不到返回 null)
    /// </summary>
    public GetRetailOrderQuery()
    {
    }

    /// <summary>
    /// 构造器(按Id)
    /// </summary>
    /// <param name="id">散镜订单Id</param>
    public GetRetailOrderQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 构造器(按单号)
    /// </summary>
    /// <param name="number">散镜订单号</param>
    public GetRetailOrderQuery(string number)
    {
        Number = number;
    }

    /// <summary>
    /// 构造器(按Id或单号)
    /// </summary>
    /// <param name="id">散镜订单Id(可空)</param>
    /// <param name="number">散镜订单号(可空)</param>
    public GetRetailOrderQuery(long? id, string? number)
    {
        Id = id;
        Number = number;
    }

    /// <summary>
    /// 散镜订单Id(可空)
    /// </summary>
    public long? Id { get; }

    /// <summary>
    /// 散镜订单号(可空)
    /// </summary>
    public string? Number { get; }
}

/// <summary>
/// 查询散镜订单详情处理器
/// </summary>
[TransientService]
public sealed class GetRetailOrderQueryHandler : IQueryHandler<GetRetailOrderQuery, RetailOrderDto?>
{
    private readonly IRetailOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    public GetRetailOrderQueryHandler(IRetailOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <summary>
    /// 处理查询散镜订单详情
    /// </summary>
    public async Task<RetailOrderDto?> HandleAsync(GetRetailOrderQuery query, CancellationToken cancellationToken = default)
    {
        if (query.Id is > 0)
        {
            return await _queryService.GetByIdAsync(query.Id.Value, cancellationToken);
        }

        if (!query.Number.IsNullOrWhiteSpace())
        {
            return await _queryService.GetByNumberAsync(query.Number, cancellationToken);
        }

        return null;
    }
}
