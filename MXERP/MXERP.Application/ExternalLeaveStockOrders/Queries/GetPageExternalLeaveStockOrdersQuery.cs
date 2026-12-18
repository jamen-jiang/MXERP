using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.ExternalLeaveStockOrders.Queries;

/// <summary>
/// 分页查询外部出库单(对应 Java GetPageExternalLeaveStockOrdersQuery)
/// </summary>
public sealed class GetPageExternalLeaveStockOrdersQuery : PagedResultRequestDto, IQuery<PagedResultDto<ExternalLeaveStockOrderDto>>
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string? ProductType { get; set; }

    /// <summary>
    /// 单号
    /// </summary>
    public string? Number { get; set; }

    /// <summary>
    /// 客户单号
    /// </summary>
    public string? CustomerOrderNumber { get; set; }

    /// <summary>
    /// 客户PO号
    /// </summary>
    public string? CustomerPONumber { get; set; }

    /// <summary>
    /// 门店Id
    /// </summary>
    public long? StoreId { get; set; }

    /// <summary>
    /// 客户分组Id
    /// </summary>
    public long? CustomerGroupId { get; set; }

    /// <summary>
    /// 销售产品代码(等值匹配)
    /// </summary>
    public string? SalesSpuCode { get; set; }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long? SpuId { get; set; }

    /// <summary>
    /// 未录入的工序Id
    /// </summary>
    public long? NoInputWorkStepId { get; set; }

    /// <summary>
    /// 已录入的工序Id
    /// </summary>
    public long? InputWorkStepId { get; set; }

    /// <summary>
    /// 订单时间起
    /// </summary>
    public DateTime? OrderOnStart { get; set; }

    /// <summary>
    /// 订单时间止
    /// </summary>
    public DateTime? OrderOnEnd { get; set; }

    /// <summary>
    /// 预出货时间起
    /// </summary>
    public DateTime? DeliveryOnStart { get; set; }

    /// <summary>
    /// 预出货时间止
    /// </summary>
    public DateTime? DeliveryOnEnd { get; set; }

    /// <summary>
    /// 创建人
    /// </summary>
    public string? Creator { get; set; }

    /// <summary>
    /// 创建时间起
    /// </summary>
    public DateTime? CreationTimeStart { get; set; }

    /// <summary>
    /// 创建时间止
    /// </summary>
    public DateTime? CreationTimeEnd { get; set; }

    /// <summary>
    /// 完成时间起
    /// </summary>
    public DateTime? FinishedTimeStart { get; set; }

    /// <summary>
    /// 完成时间止
    /// </summary>
    public DateTime? FinishedTimeEnd { get; set; }

    /// <summary>
    /// 状态(为空时排除已取消)
    /// </summary>
    public string? Status { get; set; }
}

/// <summary>
/// 分页查询外部出库单处理器
/// </summary>
[TransientService]
public sealed class GetPageExternalLeaveStockOrdersQueryHandler : IQueryHandler<GetPageExternalLeaveStockOrdersQuery, PagedResultDto<ExternalLeaveStockOrderDto>>
{
    private readonly IExternalLeaveStockOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">外部出库单查询服务</param>
    public GetPageExternalLeaveStockOrdersQueryHandler(IExternalLeaveStockOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<ExternalLeaveStockOrderDto>> HandleAsync(GetPageExternalLeaveStockOrdersQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
