using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.InventoryOrders.Queries;

/// <summary>
/// 按Id获取盘点单(对应 Java GetInventoryOrderByIdQuery)
/// </summary>
public sealed class GetInventoryOrderByIdQuery : IQuery<InventoryOrderDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">盘点单Id</param>
    public GetInventoryOrderByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 盘点单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id获取盘点单处理器
/// </summary>
/// <remarks>
/// 与 Java 一致: 查不到返回 null, 不抛异常。
/// </remarks>
[TransientService]
public sealed class GetInventoryOrderByIdQueryHandler
    : IQueryHandler<GetInventoryOrderByIdQuery, InventoryOrderDto>
{
    private readonly IInventoryOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">盘点单查询服务</param>
    public GetInventoryOrderByIdQueryHandler(IInventoryOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<InventoryOrderDto> HandleAsync(
        GetInventoryOrderByIdQuery query,
        CancellationToken cancellationToken
    )
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("盘点单不存在!");
    }
}
