using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockBatches.Queries;

/// <summary>
/// 按关联查询出库批次列表
/// </summary>
public sealed class GetLeaveStockBatchsByRelationQuery : IQuery<List<LeaveStockBatchDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="relationType">关联类型</param>
    /// <param name="relationId">关联Id</param>
    /// <param name="relationItemId">关联项Id(可空)</param>
    public GetLeaveStockBatchsByRelationQuery(string relationType, long relationId, long? relationItemId)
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
/// 按关联查询出库批次列表处理器
/// </summary>
[TransientService]
public sealed class GetLeaveStockBatchsByRelationQueryHandler : IQueryHandler<GetLeaveStockBatchsByRelationQuery, List<LeaveStockBatchDto>>
{
    private readonly ILeaveStockBatchQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出库批次查询服务</param>
    public GetLeaveStockBatchsByRelationQueryHandler(ILeaveStockBatchQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<LeaveStockBatchDto>> HandleAsync(GetLeaveStockBatchsByRelationQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListByRelationAsync(query.RelationType, query.RelationId, query.RelationItemId, cancellationToken);
    }
}
