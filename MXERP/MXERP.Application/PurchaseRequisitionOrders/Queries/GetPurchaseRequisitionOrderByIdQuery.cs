using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.PurchaseRequisitionOrders.Queries;

/// <summary>
/// 按Id查询申购单
/// </summary>
/// <remarks>
/// 对应 Java 侧 GetPurchaseRequisitionOrderByIdQuery。
/// </remarks>
public sealed class GetPurchaseRequisitionOrderByIdQuery : IQuery<PurchaseRequisitionOrderDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">申购单Id</param>
    public GetPurchaseRequisitionOrderByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 申购单Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id查询申购单处理器
/// </summary>
[TransientService]
public sealed class GetPurchaseRequisitionOrderByIdQueryHandler
    : IQueryHandler<GetPurchaseRequisitionOrderByIdQuery, PurchaseRequisitionOrderDto>
{
    private readonly IPurchaseRequisitionOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">申购单查询服务</param>
    public GetPurchaseRequisitionOrderByIdQueryHandler(IPurchaseRequisitionOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<PurchaseRequisitionOrderDto> HandleAsync(GetPurchaseRequisitionOrderByIdQuery query, CancellationToken cancellationToken)
    {
        PurchaseRequisitionOrderDto? model = await _queryService.GetByIdAsync(query.Id, cancellationToken);

        return model ?? throw new UserFriendlyException("申购单不存在!");
    }
}
