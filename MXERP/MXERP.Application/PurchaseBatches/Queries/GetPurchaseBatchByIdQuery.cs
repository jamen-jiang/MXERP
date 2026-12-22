using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.PurchaseBatches.Queries;

/// <summary>
/// 按Id查询采购批次: 对应 Java 侧 GetPurchaseBatchByIdQuery
/// </summary>
public sealed class GetPurchaseBatchByIdQuery : IQuery<PurchaseBatchDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">采购批次Id</param>
    public GetPurchaseBatchByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 采购批次Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id查询采购批次处理器
/// </summary>
[TransientService]
public sealed class GetPurchaseBatchByIdQueryHandler
    : IQueryHandler<GetPurchaseBatchByIdQuery, PurchaseBatchDto>
{
    private readonly IPurchaseBatchQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">采购批次查询服务</param>
    public GetPurchaseBatchByIdQueryHandler(IPurchaseBatchQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<PurchaseBatchDto> HandleAsync(
        GetPurchaseBatchByIdQuery query,
        CancellationToken cancellationToken = default
    )
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("采购批次不存在!");
    }
}
