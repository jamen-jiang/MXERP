using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.PurchaseOrders.Queries;

/// <summary>
/// 分页查询采购单: 对应 Java 侧 GetPagePurchaseOrdersQuery
/// </summary>
/// <remarks>
/// Java 侧有五个 transient 字段(serialCompanyNumberCode/serialPositionCode/serialYear/serialMonth/serialSeq)
/// 由查询服务解析 SerialNumber 后回填, 这里不暴露, 解析逻辑直接放在 Infrastructure 的查询服务里。
/// </remarks>
public sealed class GetPagePurchaseOrdersQuery : PagedResultRequestDto, IQuery<PagedResultDto<PurchaseOrderDto>>
{
    /// <summary>
    /// 产品类型(可空)
    /// </summary>
    public string? ProductType { get; set; }

    /// <summary>
    /// 单号(可空)
    /// </summary>
    public string? Number { get; set; }

    /// <summary>
    /// 流水号(可空, 精确匹配, 不支持模糊)
    /// </summary>
    public string? SerialNumber { get; set; }

    /// <summary>
    /// 关联类型(可空)
    /// </summary>
    public string? RelationType { get; set; }

    /// <summary>
    /// 关联单号(可空)
    /// </summary>
    public string? RelationNumber { get; set; }

    /// <summary>
    /// 公司Id(可空)
    /// </summary>
    public long? CompanyId { get; set; }

    /// <summary>
    /// 供应商Id(可空)
    /// </summary>
    public long? SupplierId { get; set; }

    /// <summary>
    /// 产品Id(可空)
    /// </summary>
    public long? SpuId { get; set; }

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
    /// 状态(可空)
    /// </summary>
    public string? Status { get; set; }
}

/// <summary>
/// 分页查询采购单处理器
/// </summary>
[TransientService]
public sealed class GetPagePurchaseOrdersQueryHandler : IQueryHandler<GetPagePurchaseOrdersQuery, PagedResultDto<PurchaseOrderDto>>
{
    private readonly IPurchaseOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">采购单查询服务</param>
    public GetPagePurchaseOrdersQueryHandler(IPurchaseOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<PurchaseOrderDto>> HandleAsync(GetPagePurchaseOrdersQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
