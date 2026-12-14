using MXERP.Application.Stocks.Queries;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Statistics.Queries;

/// <summary>
/// 获取半成品每日库存统计
/// </summary>
public sealed class GetSemiProductStockQuery : IQuery<List<EveryDayStockDto>>
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = nameof(ProductTypeEnum.SemiProduct);
}

/// <summary>
/// 获取半成品每日库存统计处理器
/// </summary>
[TransientService]
public sealed class GetSemiProductStockQueryHandler : IQueryHandler<GetSemiProductStockQuery, List<EveryDayStockDto>>
{
    private readonly IStockQueryService _stockQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="stockQueryService">库存查询服务</param>
    public GetSemiProductStockQueryHandler(IStockQueryService stockQueryService)
    {
        _stockQueryService = stockQueryService;
    }

    /// <summary>
    /// 处理
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    public Task<List<EveryDayStockDto>> HandleAsync(GetSemiProductStockQuery query, CancellationToken cancellationToken = default)
    {
        return _stockQueryService.GetEveryDayStockAsync(nameof(ProductTypeEnum.SemiProduct), cancellationToken);
    }
}
