using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.BulkOrders.Queries;

/// <summary>
/// 分页查询批量订单
/// </summary>
/// <remarks>
/// 对应 Java 侧 GetPageBulkOrdersQuery, 过滤条件语义见 BulkOrderQueryMapper.xml 的 getPage。
/// </remarks>
public sealed class GetPageBulkOrdersQuery : PagedResultRequestDto, IQuery<PagedResultDto<BulkOrderDto>>
{
    /// <summary>
    /// 产品类型(可空)
    /// </summary>
    public string? ProductType { get; set; }
    /// <summary>
    /// 是否已确认(可空)
    /// </summary>
    public bool? IsConfirm { get; set; }
    /// <summary>
    /// 公司分组(可空)
    /// </summary>
    public string? Group { get; set; }
    /// <summary>
    /// 单号(可空)
    /// </summary>
    public string? Number { get; set; }
    /// <summary>
    /// 客户单号(可空)
    /// </summary>
    public string? CustomerOrderNumber { get; set; }
    /// <summary>
    /// 客户PO号(可空)
    /// </summary>
    public string? CustomerPONumber { get; set; }
    /// <summary>
    /// 公司订单编号(可空)
    /// </summary>
    public string? OrderRef { get; set; }
    /// <summary>
    /// 客户流水号(可空)
    /// </summary>
    public string? CustomerSerialNumber { get; set; }
    /// <summary>
    /// 门店Id(可空)
    /// </summary>
    public long? StoreId { get; set; }
    /// <summary>
    /// 客户分组Id(可空)
    /// </summary>
    public long? CustomerGroupId { get; set; }
    /// <summary>
    /// 销售产品代码(可空)
    /// </summary>
    public string? SalesSpuCode { get; set; }
    /// <summary>
    /// 客人产品代码(可空)
    /// </summary>
    public string? CustomerSpuCode { get; set; }
    /// <summary>
    /// 客人产品镜袋编号(可空)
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
    /// 创建人名称(可空)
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
    /// 状态(可空)
    /// </summary>
    public string? Status { get; set; }
}

/// <summary>
/// 分页查询批量订单处理器
/// </summary>
[TransientService]
public sealed class GetPageBulkOrdersQueryHandler : IQueryHandler<GetPageBulkOrdersQuery, PagedResultDto<BulkOrderDto>>
{
    private readonly IBulkOrderQueryService _bulkOrderQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderQueryService">批量订单查询服务</param>
    public GetPageBulkOrdersQueryHandler(IBulkOrderQueryService bulkOrderQueryService)
    {
        _bulkOrderQueryService = bulkOrderQueryService;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<BulkOrderDto>> HandleAsync(GetPageBulkOrdersQuery query, CancellationToken cancellationToken = default)
    {
        return await _bulkOrderQueryService.GetPageAsync(query, cancellationToken);
    }
}
