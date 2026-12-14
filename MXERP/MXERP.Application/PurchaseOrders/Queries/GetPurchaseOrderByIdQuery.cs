using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.PurchaseOrders.Queries;

/// <summary>
/// 按Id查询采购单: 对应 Java 侧 GetPurchaseOrderByIdQuery
/// </summary>
public sealed class GetPurchaseOrderByIdQuery : IQuery<PurchaseOrderDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">采购单Id</param>
    public GetPurchaseOrderByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 采购单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id查询采购单处理器
/// </summary>
[TransientService]
public sealed class GetPurchaseOrderByIdQueryHandler : IQueryHandler<GetPurchaseOrderByIdQuery, PurchaseOrderDto>
{
    private readonly IPurchaseOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">采购单查询服务</param>
    public GetPurchaseOrderByIdQueryHandler(IPurchaseOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<PurchaseOrderDto> HandleAsync(GetPurchaseOrderByIdQuery query, CancellationToken cancellationToken = default)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("采购单不存在!");
    }
}
