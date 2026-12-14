using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockBatches.Queries;

/// <summary>
/// 按单号查询出库批次可开单列表
/// </summary>
public sealed class GetLeaveStockBatchBillsByNumberQuery : IQuery<List<LeaveStockBatchBillDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="number">单号</param>
    public GetLeaveStockBatchBillsByNumberQuery(string number)
    {
        Number = number;
    }

    /// <summary>
    /// 单号
    /// </summary>
    public string Number { get; private set; }
}

/// <summary>
/// 按单号查询出库批次可开单列表处理器
/// </summary>
[TransientService]
public sealed class GetLeaveStockBatchBillsByNumberQueryHandler : IQueryHandler<GetLeaveStockBatchBillsByNumberQuery, List<LeaveStockBatchBillDto>>
{
    private readonly ILeaveStockBatchQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出库批次查询服务</param>
    public GetLeaveStockBatchBillsByNumberQueryHandler(ILeaveStockBatchQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<LeaveStockBatchBillDto>> HandleAsync(GetLeaveStockBatchBillsByNumberQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetBillsByNumberAsync(query.Number, cancellationToken);
    }
}
