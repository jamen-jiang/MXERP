using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockBatches.Queries;

/// <summary>
/// 按单号查询出库批次列表
/// </summary>
public sealed class GetLeaveStockBatchsByNumberQuery : IQuery<List<LeaveStockBatchDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="number">单号</param>
    public GetLeaveStockBatchsByNumberQuery(string number)
    {
        Number = number;
    }

    /// <summary>
    /// 单号
    /// </summary>
    public string Number { get; private set; }
}

/// <summary>
/// 按单号查询出库批次列表处理器
/// </summary>
[TransientService]
public sealed class GetLeaveStockBatchsByNumberQueryHandler : IQueryHandler<GetLeaveStockBatchsByNumberQuery, List<LeaveStockBatchDto>>
{
    private readonly ILeaveStockBatchQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出库批次查询服务</param>
    public GetLeaveStockBatchsByNumberQueryHandler(ILeaveStockBatchQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<LeaveStockBatchDto>> HandleAsync(GetLeaveStockBatchsByNumberQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListByNumberAsync(query.Number, cancellationToken);
    }
}
