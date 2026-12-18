using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// 分页查询散镜订单(对应 Java GetPageRetailOrdersQuery)
/// </summary>
public sealed class GetPageRetailOrdersQuery : PagedResultRequestDto, IQuery<PagedResultDto<RetailOrderDto>>
{
    /// <summary>
    /// 散镜订单号(可空, 模糊)
    /// </summary>
    public string? Number { get; set; }

    /// <summary>
    /// 公司组别(可空, Other 表示非海外非东南亚)
    /// </summary>
    public string? Group { get; set; }

    /// <summary>
    /// 传出区(可空)
    /// </summary>
    public string? OutArea { get; set; }

    /// <summary>
    /// 客户单号(可空, 模糊)
    /// </summary>
    public string? CustomerOrderNumber { get; set; }

    /// <summary>
    /// 客户PO号(可空, 模糊)
    /// </summary>
    public string? CustomerPONumber { get; set; }

    /// <summary>
    /// 跟单条码(可空, 模糊)
    /// </summary>
    public string? DocumentaryBarCode { get; set; }

    /// <summary>
    /// 门店Id(可空)
    /// </summary>
    public long? StoreId { get; set; }

    /// <summary>
    /// 门店区号(可空)
    /// </summary>
    public string? StoreCityCode { get; set; }

    /// <summary>
    /// 客户分组Id(可空)
    /// </summary>
    public long? CustomerGroupId { get; set; }

    /// <summary>
    /// 销售产品代码(R)(可空)
    /// </summary>
    public string? SalesSpuCodeR { get; set; }

    /// <summary>
    /// 客人产品代码(R)(可空, 模糊)
    /// </summary>
    public string? CustomerSpuCodeR { get; set; }

    /// <summary>
    /// 客人产品镜袋编号(R)(可空, 模糊)
    /// </summary>
    public string? CustomerSpuBagNumberR { get; set; }

    /// <summary>
    /// 产品Id(R)(可空)
    /// </summary>
    public long? SpuIdR { get; set; }

    /// <summary>
    /// 供应商Id(R)(可空)
    /// </summary>
    public long? SupplierIdR { get; set; }

    /// <summary>
    /// 仓库Id(R)(可空)
    /// </summary>
    public long? WarehouseIdR { get; set; }

    /// <summary>
    /// 销售产品代码(L)(可空)
    /// </summary>
    public string? SalesSpuCodeL { get; set; }

    /// <summary>
    /// 客人产品代码(L)(可空, 模糊)
    /// </summary>
    public string? CustomerSpuCodeL { get; set; }

    /// <summary>
    /// 客人产品镜袋编号(L)(可空, 模糊)
    /// </summary>
    public string? CustomerSpuBagNumberL { get; set; }

    /// <summary>
    /// 产品Id(L)(可空)
    /// </summary>
    public long? SpuIdL { get; set; }

    /// <summary>
    /// 供应商Id(L)(可空)
    /// </summary>
    public long? SupplierIdL { get; set; }

    /// <summary>
    /// 仓库Id(L)(可空)
    /// </summary>
    public long? WarehouseIdL { get; set; }

    /// <summary>
    /// 未录入工序Id(可空)
    /// </summary>
    public long? NoInputWorkStepId { get; set; }

    /// <summary>
    /// 已录入工序Id(可空)
    /// </summary>
    public long? InputWorkStepId { get; set; }

    /// <summary>
    /// 创建人(可空, 模糊)
    /// </summary>
    public string? Creator { get; set; }

    /// <summary>
    /// 创建时间起(可空)
    /// </summary>
    public DateTime? CreationTimeStart { get; set; }

    /// <summary>
    /// 创建时间止(可空)
    /// </summary>
    public DateTime? CreationTimeEnd { get; set; }

    /// <summary>
    /// 状态(可空, 不传默认排除已取消)
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// 完成时间起(可空)
    /// </summary>
    public DateTime? FinishedTimeStart { get; set; }

    /// <summary>
    /// 完成时间止(可空)
    /// </summary>
    public DateTime? FinishedTimeEnd { get; set; }

    /// <summary>
    /// 是否打印(可空)
    /// </summary>
    public bool? IsPrinted { get; set; }

    /// <summary>
    /// 是否已开单(可空)
    /// </summary>
    public bool? IsBilling { get; set; }

    /// <summary>
    /// 最新跟踪原因(可空)
    /// </summary>
    public string? Reason { get; set; }

    /// <summary>
    /// 焗色(可空)
    /// </summary>
    public string? Coating { get; set; }

    /// <summary>
    /// 排除的散镜订单Id集合
    /// </summary>
    public List<long> NotInIds { get; set; } = [];
}

/// <summary>
/// 分页查询散镜订单处理器
/// </summary>
[TransientService]
public sealed class GetPageRetailOrdersQueryHandler : IQueryHandler<GetPageRetailOrdersQuery, PagedResultDto<RetailOrderDto>>
{
    private readonly IRetailOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    public GetPageRetailOrdersQueryHandler(IRetailOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <summary>
    /// 处理分页查询散镜订单
    /// </summary>
    public Task<PagedResultDto<RetailOrderDto>> HandleAsync(GetPageRetailOrdersQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
