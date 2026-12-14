using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.PurchaseBatches.Queries;

/// <summary>
/// 按关联单查询采购批次列表: 对应 Java 侧 GetPurchaseBatchsByRelationQuery
/// </summary>
public sealed class GetPurchaseBatchsByRelationQuery : IQuery<List<PurchaseBatchDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="relationType">关联类型</param>
    /// <param name="relationId">关联Id</param>
    /// <param name="relationItemId">关联项Id(可空)</param>
    public GetPurchaseBatchsByRelationQuery(string relationType, long relationId, long? relationItemId)
    {
        RelationType = relationType;
        RelationId = relationId;
        RelationItemId = relationItemId;
    }

    /// <summary>
    /// 关联类型
    /// </summary>
    public string RelationType { get; private set; }

    /// <summary>
    /// 关联Id
    /// </summary>
    public long RelationId { get; private set; }

    /// <summary>
    /// 关联项Id(可空)
    /// </summary>
    public long? RelationItemId { get; private set; }
}

/// <summary>
/// 按关联单查询采购批次列表处理器
/// </summary>
[TransientService]
public sealed class GetPurchaseBatchsByRelationQueryHandler : IQueryHandler<GetPurchaseBatchsByRelationQuery, List<PurchaseBatchDto>>
{
    private readonly IPurchaseBatchQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">采购批次查询服务</param>
    public GetPurchaseBatchsByRelationQueryHandler(IPurchaseBatchQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<PurchaseBatchDto>> HandleAsync(GetPurchaseBatchsByRelationQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetListByRelationAsync(query.RelationType, query.RelationId, query.RelationItemId, cancellationToken);
    }
}

