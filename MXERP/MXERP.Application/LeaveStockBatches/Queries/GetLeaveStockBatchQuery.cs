using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockBatches.Queries;

/// <summary>
/// 查询出库批次详情
/// </summary>
public sealed class GetLeaveStockBatchQuery : IQuery<LeaveStockBatchDto?>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetLeaveStockBatchQuery()
    {
    }

    /// <summary>
    /// 构造器(按Id)
    /// </summary>
    /// <param name="id">出库批次Id</param>
    public GetLeaveStockBatchQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 构造器(按单号)
    /// </summary>
    /// <param name="number">出库批次号</param>
    public GetLeaveStockBatchQuery(string number)
    {
        Number = number;
    }

    /// <summary>
    /// 构造器(按Id或单号)
    /// </summary>
    /// <param name="id">出库批次Id(可空)</param>
    /// <param name="number">出库批次号(可空)</param>
    public GetLeaveStockBatchQuery(long? id, string? number)
    {
        Id = id;
        Number = number;
    }

    /// <summary>
    /// 出库批次Id(可空)
    /// </summary>
    public long? Id { get; private set; }

    /// <summary>
    /// 出库批次号(可空)
    /// </summary>
    public string? Number { get; private set; }
}

/// <summary>
/// 查询出库批次详情处理器
/// </summary>
[TransientService]
public sealed class GetLeaveStockBatchQueryHandler : IQueryHandler<GetLeaveStockBatchQuery, LeaveStockBatchDto?>
{
    private readonly ILeaveStockBatchQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出库批次查询服务</param>
    public GetLeaveStockBatchQueryHandler(ILeaveStockBatchQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<LeaveStockBatchDto?> HandleAsync(GetLeaveStockBatchQuery query, CancellationToken cancellationToken)
    {
        if (query.Id is > 0)
        {
            return await _queryService.GetByIdAsync(query.Id.Value, cancellationToken);
        }

        if (!query.Number.IsNullOrWhiteSpace())
        {
            return await _queryService.GetByNumberAsync(query.Number, cancellationToken);
        }

        return null;
    }
}
