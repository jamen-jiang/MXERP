using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockBatches.Queries;

/// <summary>
/// 查询出库批次产品明细
/// </summary>
public sealed class GetLeaveStockBatchSkuInfosQuery : IQuery<List<LeaveStockBatchItemDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">出库批次Id</param>
    public GetLeaveStockBatchSkuInfosQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 出库批次Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 查询出库批次产品明细处理器
/// </summary>
[TransientService]
public sealed class GetLeaveStockBatchSkuInfosQueryHandler : IQueryHandler<GetLeaveStockBatchSkuInfosQuery, List<LeaveStockBatchItemDto>>
{
    private readonly ILeaveStockBatchQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出库批次查询服务</param>
    public GetLeaveStockBatchSkuInfosQueryHandler(ILeaveStockBatchQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<LeaveStockBatchItemDto>> HandleAsync(GetLeaveStockBatchSkuInfosQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetItemListAsync(query.Id, cancellationToken);
    }
}
