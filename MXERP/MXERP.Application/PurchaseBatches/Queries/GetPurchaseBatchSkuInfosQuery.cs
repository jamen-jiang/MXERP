using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.PurchaseBatches.Queries;

/// <summary>
/// 查询采购批次产品明细: 对应 Java 侧 GetPurchaseBatchSkuInfosQuery
/// </summary>
public sealed class GetPurchaseBatchSkuInfosQuery : IQuery<List<PurchaseBatchItemDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">采购批次Id</param>
    public GetPurchaseBatchSkuInfosQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 采购批次Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 查询采购批次产品明细处理器
/// </summary>
[TransientService]
public sealed class GetPurchaseBatchSkuInfosQueryHandler : IQueryHandler<GetPurchaseBatchSkuInfosQuery, List<PurchaseBatchItemDto>>
{
    private readonly IPurchaseBatchQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">采购批次查询服务</param>
    public GetPurchaseBatchSkuInfosQueryHandler(IPurchaseBatchQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<PurchaseBatchItemDto>> HandleAsync(GetPurchaseBatchSkuInfosQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetItemListAsync(query.Id, cancellationToken);
    }
}

