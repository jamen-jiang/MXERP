using MXERP.Application.Common.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SpuStockActionLogStatistics.Queries;

/// <summary>
/// 获取出入库统计 SKU 明细(钻取)
/// </summary>
/// <remarks>
/// type 可能是 Opening / Ending / 业务类型 / 客户代码, 与 Java 一致。
/// </remarks>
public sealed class GetSpuStockActionLogStatisticsSkuInfosQuery : IQuery<List<SkuInfoDto>>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public GetSpuStockActionLogStatisticsSkuInfosQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="type">类型</param>
    /// <param name="spuId">产品Id</param>
    /// <param name="warehouseId">仓库Id</param>
    /// <param name="finishedTimeStart">开始时间</param>
    /// <param name="finishedTimeEnd">结束时间</param>
    public GetSpuStockActionLogStatisticsSkuInfosQuery(
        string productType,
        string? type,
        long? spuId,
        long? warehouseId,
        DateTime? finishedTimeStart,
        DateTime? finishedTimeEnd)
    {
        ProductType = productType;
        Type = type;
        SpuId = spuId;
        WarehouseId = warehouseId;
        FinishedTimeStart = finishedTimeStart;
        FinishedTimeEnd = finishedTimeEnd;
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 类型(可空)
    /// </summary>
    public string? Type { get; set; }

    /// <summary>
    /// 产品Id(可空)
    /// </summary>
    public long? SpuId { get; set; }

    /// <summary>
    /// 仓库Id(可空)
    /// </summary>
    public long? WarehouseId { get; set; }

    /// <summary>
    /// 开始时间(可空)
    /// </summary>
    public DateTime? FinishedTimeStart { get; set; }

    /// <summary>
    /// 结束时间(可空)
    /// </summary>
    public DateTime? FinishedTimeEnd { get; set; }
}

/// <summary>
/// 获取出入库统计 SKU 明细处理器
/// </summary>
[TransientService]
public sealed class GetSpuStockActionLogStatisticsSkuInfosQueryHandler
    : IQueryHandler<GetSpuStockActionLogStatisticsSkuInfosQuery, List<SkuInfoDto>>
{
    private readonly ISpuStockActionLogStatisticsQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">查询服务</param>
    public GetSpuStockActionLogStatisticsSkuInfosQueryHandler(ISpuStockActionLogStatisticsQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <summary>
    /// 处理
    /// </summary>
    public Task<List<SkuInfoDto>> HandleAsync(
        GetSpuStockActionLogStatisticsSkuInfosQuery query,
        CancellationToken cancellationToken = default)
    {
        return _queryService.GetSkuInfosAsync(query, cancellationToken);
    }
}
