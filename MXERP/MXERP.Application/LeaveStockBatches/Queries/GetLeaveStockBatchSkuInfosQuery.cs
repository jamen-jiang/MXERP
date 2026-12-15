using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockBatches.Queries;

/// <summary>
/// 查询出库批次产品明细
/// </summary>
public sealed class GetLeaveStockBatchSpusQuery : IQuery<List<LeaveStockBatchSpuDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetLeaveStockBatchSpusQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">出库批次Id</param>
    public GetLeaveStockBatchSpusQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 出库批次Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 查询出库批次产品明细处理器
/// </summary>
[TransientService]
public sealed class GetLeaveStockBatchSpusQueryHandler
    : IQueryHandler<GetLeaveStockBatchSpusQuery, List<LeaveStockBatchSpuDto>>
{
    private readonly ILeaveStockBatchQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出库批次查询服务</param>
    public GetLeaveStockBatchSpusQueryHandler(ILeaveStockBatchQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<LeaveStockBatchSpuDto>> HandleAsync(
        GetLeaveStockBatchSpusQuery query,
        CancellationToken cancellationToken
    )
    {
        return _queryService.GetSpuListAsync(query.Id, cancellationToken);
    }
}
