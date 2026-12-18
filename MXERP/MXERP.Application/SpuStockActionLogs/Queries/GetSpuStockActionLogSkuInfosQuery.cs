using MXERP.Application.StockActionLogs.Queries;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SpuStockActionLogs.Queries;

/// <summary>
/// 按单据取产品出入库明细查询
/// </summary>
/// <remarks>
/// 对应 Java 侧 GetSpuStockActionLogSkuInfosQuery: 前三个条件与产品/仓库是必填,
/// 关联类型/门店/公司为可选(为空时按 IS NULL 匹配, 与 Java mapper 的 choose 分支一致)。
/// </remarks>
public sealed class GetSpuStockActionLogSkuInfosQuery : IQuery<List<StockActionLogDto>>
{
    /// <summary>
    /// 构造器(供反序列化使用)
    /// </summary>
    public GetSpuStockActionLogSkuInfosQuery() { }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="stockActionOrderType">出入库单据类型</param>
    /// <param name="stockActionOrderId">出入库单据Id</param>
    /// <param name="relationType">关联类型(可空)</param>
    /// <param name="storeId">门店Id(可空)</param>
    /// <param name="customerGroupId">客户组Id(可空)</param>
    /// <param name="spuId">产品Id</param>
    /// <param name="warehouseId">仓库Id</param>
    public GetSpuStockActionLogSkuInfosQuery(
        string productType,
        string stockActionOrderType,
        long stockActionOrderId,
        string? relationType,
        long? storeId,
        long? customerGroupId,
        long spuId,
        long warehouseId
    )
    {
        ProductType = productType;
        StockActionOrderType = stockActionOrderType;
        StockActionOrderId = stockActionOrderId;
        RelationType = relationType;
        StoreId = storeId;
        CustomerGroupId = customerGroupId;
        SpuId = spuId;
        WarehouseId = warehouseId;
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 出入库单据类型
    /// </summary>
    public string StockActionOrderType { get; set; } = string.Empty;

    /// <summary>
    /// 出入库单据Id
    /// </summary>
    public long StockActionOrderId { get; set; }

    /// <summary>
    /// 关联类型(可空)
    /// </summary>
    public string? RelationType { get; set; }

    /// <summary>
    /// 门店Id(可空)
    /// </summary>
    public long? StoreId { get; set; }

    /// <summary>
    /// 客户组Id(可空)
    /// </summary>
    public long? CustomerGroupId { get; set; }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long SpuId { get; set; }

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long WarehouseId { get; set; }
}

/// <summary>
/// 按单据取产品出入库明细查询处理器
/// </summary>
[TransientService]
public sealed class GetSpuStockActionLogSkuInfosQueryHandler
    : IQueryHandler<GetSpuStockActionLogSkuInfosQuery, List<StockActionLogDto>>
{
    private readonly IStockActionLogQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出入库记录查询服务</param>
    public GetSpuStockActionLogSkuInfosQueryHandler(IStockActionLogQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <summary>
    /// 处理
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出入库记录列表</returns>
    public Task<List<StockActionLogDto>> HandleAsync(
        GetSpuStockActionLogSkuInfosQuery query,
        CancellationToken cancellationToken
    )
    {
        return _queryService.GetListAsync(query, cancellationToken);
    }
}
