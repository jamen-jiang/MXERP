using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.InventoryOrders.Queries;

/// <summary>
/// 分页获取盘点单列表(对应 Java GetPageInventoryOrdersQuery)
/// </summary>
public sealed class GetPageInventoryOrdersQuery : PagedResultRequestDto, IQuery<PagedResultDto<InventoryOrderDto>>
{
    /// <summary>
    /// 产品类型(可空)
    /// </summary>
    public string? ProductType { get; set; }

    /// <summary>
    /// 盘点单号(可空)
    /// </summary>
    public string? Number { get; set; }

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
    /// 创建人(可空)
    /// </summary>
    public string? Creator { get; set; }

    /// <summary>
    /// 创建开始时间(可空)
    /// </summary>
    public DateTime? CreationTimeStart { get; set; }

    /// <summary>
    /// 创建结束时间(可空)
    /// </summary>
    public DateTime? CreationTimeEnd { get; set; }

    /// <summary>
    /// 状态(可空; 不传时默认排除 Canceled)
    /// </summary>
    public string? Status { get; set; }
}

/// <summary>
/// 分页获取盘点单列表处理器
/// </summary>
[TransientService]
public sealed class GetPageInventoryOrdersQueryHandler : IQueryHandler<GetPageInventoryOrdersQuery, PagedResultDto<InventoryOrderDto>>
{
    private readonly IInventoryOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">盘点单查询服务</param>
    public GetPageInventoryOrdersQueryHandler(IInventoryOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<InventoryOrderDto>> HandleAsync(GetPageInventoryOrdersQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
