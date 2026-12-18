using MXERP.Application.BulkOrders.Queries;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.BulkOrderItems.Queries;

/// <summary>
/// 批量订单项分页查询(对应 Java GetPageBulkOrderItemsQuery)
/// </summary>
public sealed class GetPageBulkOrderItemsQuery : PagedResultRequestDto, IQuery<PagedResultDto<BulkOrderItemExpandedDto>>
{
    /// <summary>
    /// 批量订单项Id(可空)
    /// </summary>
    public long? Id { get; set; }

    /// <summary>
    /// 是否已确认(可空)
    /// </summary>
    public bool? IsConfirm { get; set; }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string? ProductType { get; set; }

    /// <summary>
    /// 批量订单号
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
    /// 公司订单编号
    /// </summary>
    public string? OrderRef { get; set; }

    /// <summary>
    /// 客户流水号
    /// </summary>
    public string? CustomerSerialNumber { get; set; }

    /// <summary>
    /// 门店Id(可空)
    /// </summary>
    public long? StoreId { get; set; }

    /// <summary>
    /// 公司Id(可空)
    /// </summary>
    public long? CustomerGroupId { get; set; }

    /// <summary>
    /// 销售产品代码
    /// </summary>
    public string? SalesSpuCode { get; set; }

    /// <summary>
    /// 客人产品代码
    /// </summary>
    public string? CustomerSpuCode { get; set; }

    /// <summary>
    /// 客人产品镜袋编号
    /// </summary>
    public string? CustomerSpuBagNumber { get; set; }

    /// <summary>
    /// 产品Id(可空)
    /// </summary>
    public long? SpuId { get; set; }

    /// <summary>
    /// 供应商Id(可空)
    /// </summary>
    public long? SupplierId { get; set; }

    /// <summary>
    /// 仓库Id(可空)
    /// </summary>
    public long? WarehouseId { get; set; }

    /// <summary>
    /// 创建人名称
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
    /// 预出货时间起(可空)
    /// </summary>
    public DateTime? DeliveryOnStart { get; set; }

    /// <summary>
    /// 预出货时间止(可空)
    /// </summary>
    public DateTime? DeliveryOnEnd { get; set; }

    /// <summary>
    /// 状态: 不传默认排除已作废
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// 批量订单Id过滤(可空, 内部使用)
    /// </summary>
    public long? BulkOrderId { get; set; }
}

/// <summary>
/// 批量订单项分页查询处理器
/// </summary>
[TransientService]
public sealed class GetPageBulkOrderItemsQueryHandler : IQueryHandler<GetPageBulkOrderItemsQuery, PagedResultDto<BulkOrderItemExpandedDto>>
{
    private readonly IBulkOrderItemQueryService _bulkOrderItemQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderItemQueryService">批量订单项查询服务</param>
    public GetPageBulkOrderItemsQueryHandler(IBulkOrderItemQueryService bulkOrderItemQueryService)
    {
        _bulkOrderItemQueryService = bulkOrderItemQueryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<BulkOrderItemExpandedDto>> HandleAsync(GetPageBulkOrderItemsQuery query, CancellationToken cancellationToken)
    {
        return _bulkOrderItemQueryService.GetPageAsync(query, cancellationToken);
    }
}
