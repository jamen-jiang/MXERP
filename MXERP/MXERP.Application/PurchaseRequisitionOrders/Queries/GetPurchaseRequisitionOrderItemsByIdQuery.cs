using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.PurchaseRequisitionOrders.Queries;

/// <summary>
/// 查询申购单项列表
/// </summary>
/// <remarks>
/// 对应 Java 侧 GetPurchaseRequisitionOrderItemsByIdQuery。
/// </remarks>
public sealed class GetPurchaseRequisitionOrderItemsByIdQuery : IQuery<List<PurchaseRequisitionOrderItemDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">申购单Id</param>
    public GetPurchaseRequisitionOrderItemsByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 申购单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 查询申购单项列表处理器
/// </summary>
[TransientService]
public sealed class GetPurchaseRequisitionOrderItemsByIdQueryHandler
    : IQueryHandler<GetPurchaseRequisitionOrderItemsByIdQuery, List<PurchaseRequisitionOrderItemDto>>
{
    private readonly IPurchaseRequisitionOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">申购单查询服务</param>
    public GetPurchaseRequisitionOrderItemsByIdQueryHandler(IPurchaseRequisitionOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<PurchaseRequisitionOrderItemDto>> HandleAsync(
        GetPurchaseRequisitionOrderItemsByIdQuery query,
        CancellationToken cancellationToken)
    {
        return _queryService.GetItemListAsync(query.Id, cancellationToken);
    }
}
