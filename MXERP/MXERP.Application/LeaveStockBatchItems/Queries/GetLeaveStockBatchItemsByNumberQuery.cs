using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockBatchItems.Queries;

/// <summary>
/// 按单号查询可开单的出库批次项列表
/// </summary>
public sealed class GetLeaveStockBatchItemsByNumberQuery
    : IQuery<List<LeaveStockBatchItemExpandedDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="number">出库批次号或散镜订单号</param>
    public GetLeaveStockBatchItemsByNumberQuery(string number)
    {
        Number = number;
    }

    /// <summary>
    /// 出库批次号或散镜订单号
    /// </summary>
    public string Number { get; private set; }
}

/// <summary>
/// 按单号查询可开单的出库批次项列表处理器
/// </summary>
[TransientService]
public sealed class GetLeaveStockBatchItemsByNumberQueryHandler
    : IQueryHandler<GetLeaveStockBatchItemsByNumberQuery, List<LeaveStockBatchItemExpandedDto>>
{
    private readonly ILeaveStockBatchItemQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出库批次项查询服务</param>
    public GetLeaveStockBatchItemsByNumberQueryHandler(ILeaveStockBatchItemQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<LeaveStockBatchItemExpandedDto>> HandleAsync(
        GetLeaveStockBatchItemsByNumberQuery query,
        CancellationToken cancellationToken
    )
    {
        return _queryService.GetByNumberAsync(query.Number, cancellationToken);
    }
}
