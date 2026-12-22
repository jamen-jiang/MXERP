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
public sealed class GetPurchaseRequisitionOrderQuery : IQuery<PurchaseRequisitionOrderDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">申购单Id</param>
    /// <param name="number">申购单号(可空)</param>
    public GetPurchaseRequisitionOrderQuery(long? id, string? number)
    {
        Id = id;
        Number = number;
    }

    /// <summary>
    /// 申购单Id(可空)
    /// </summary>
    public long? Id { get; private set; }

    /// <summary>
    /// 申购单号(可空)
    /// </summary>
    public string? Number { get; private set; }
}

/// <summary>
/// 按Id查询申购单处理器
/// </summary>
[TransientService]
public sealed class GetPurchaseRequisitionOrderByIdQueryHandler
    : IQueryHandler<GetPurchaseRequisitionOrderQuery, PurchaseRequisitionOrderDto>
{
    private readonly IPurchaseRequisitionOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">申购单查询服务</param>
    public GetPurchaseRequisitionOrderByIdQueryHandler(
        IPurchaseRequisitionOrderQueryService queryService
    )
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<PurchaseRequisitionOrderDto> HandleAsync(
        GetPurchaseRequisitionOrderQuery query,
        CancellationToken cancellationToken
    )
    {
        PurchaseRequisitionOrderDto? model = await _queryService.GetByIdOrNumberAsync(
            query.Id,
            query.Number,
            cancellationToken
        );

        return model ?? throw new UserFriendlyException("申购单不存在!");
    }
}
