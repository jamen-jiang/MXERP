using Snow.Messaging;

namespace MXERP.Application.LeaveStockOrders.Queries;

/// <summary>
/// 按波次号取分拣数据(对应 Java GetSortingDataByWaveCodeQuery)
/// </summary>
public sealed class GetSortingDataByWaveCodeQuery : IQuery<List<SortingDataDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="code">波次号/客户代码/快递单号/出库批次号</param>
    public GetSortingDataByWaveCodeQuery(string code)
    {
        Code = code;
    }

    /// <summary>
    /// 波次号/客户代码/快递单号/出库批次号
    /// </summary>
    public string Code { get; private set; }
}

/// <summary>
/// 按波次号取分拣数据处理器
/// </summary>
public sealed class GetSortingDataByWaveCodeQueryHandler : IQueryHandler<GetSortingDataByWaveCodeQuery, List<SortingDataDto>>
{
    private readonly ILeaveStockOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出库单查询服务</param>
    public GetSortingDataByWaveCodeQueryHandler(ILeaveStockOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<SortingDataDto>> HandleAsync(GetSortingDataByWaveCodeQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetSortingDataAsync(query.Code, cancellationToken);
    }
}
