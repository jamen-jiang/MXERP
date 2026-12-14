using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.PurchaseBatches.Queries;

/// <summary>
/// 采购批次分页查询: 对应 Java 侧 GetPagePurchaseBatchsQuery
/// </summary>
public sealed class GetPagePurchaseBatchsQuery : PagedResultRequestDto, IQuery<PagedResultDto<PurchaseBatchDto>>
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string? ProductType { get; set; }

    /// <summary>
    /// 单号(模糊)
    /// </summary>
    public string? Number { get; set; }

    /// <summary>
    /// 采购单号(模糊)
    /// </summary>
    public string? PurchaseOrderNumber { get; set; }

    /// <summary>
    /// 关联类型
    /// </summary>
    public string? RelationType { get; set; }

    /// <summary>
    /// 关联Id
    /// </summary>
    public long? RelationId { get; set; }

    /// <summary>
    /// 关联项Id
    /// </summary>
    public long? RelationItemId { get; set; }

    /// <summary>
    /// 关联单号(模糊)
    /// </summary>
    public string? RelationNumber { get; set; }

    /// <summary>
    /// 关联客户订单号(模糊)
    /// </summary>
    public string? RelationCustomerOrderNumber { get; set; }

    /// <summary>
    /// 关联客户采购单号(模糊)
    /// </summary>
    public string? RelationCustomerPONumber { get; set; }

    /// <summary>
    /// 关联订单参考号(模糊)
    /// </summary>
    public string? RelationOrderRef { get; set; }

    /// <summary>
    /// 门店Id
    /// </summary>
    public long? StoreId { get; set; }

    /// <summary>
    /// 公司Id
    /// </summary>
    public long? CompanyId { get; set; }

    /// <summary>
    /// 销售产品代码
    /// </summary>
    public string? SalesSpuCode { get; set; }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long? SpuId { get; set; }

    /// <summary>
    /// 供应商Id
    /// </summary>
    public long? SupplierId { get; set; }

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long? WarehouseId { get; set; }

    /// <summary>
    /// 创建人名称(模糊)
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
    /// 状态(不传默认排除已取消)
    /// </summary>
    public string? Status { get; set; }
}

/// <summary>
/// 采购批次分页查询处理器
/// </summary>
[TransientService]
public sealed class GetPagePurchaseBatchsQueryHandler : IQueryHandler<GetPagePurchaseBatchsQuery, PagedResultDto<PurchaseBatchDto>>
{
    private readonly IPurchaseBatchQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">采购批次查询服务</param>
    public GetPagePurchaseBatchsQueryHandler(IPurchaseBatchQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<PurchaseBatchDto>> HandleAsync(GetPagePurchaseBatchsQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}

