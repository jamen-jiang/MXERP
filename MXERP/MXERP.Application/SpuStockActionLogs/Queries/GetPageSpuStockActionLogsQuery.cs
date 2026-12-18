using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SpuStockActionLogs.Queries;

/// <summary>
/// 产品出入库记录分页查询
/// </summary>
/// <remarks>
/// 对应 Java 侧 GetPageSpuStockActionLogsQuery。
/// </remarks>
public sealed class GetPageSpuStockActionLogsQuery
    : PagedResultRequestDto,
        IQuery<PagedResultDto<SpuStockActionLogDto>>
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string? ProductType { get; set; }

    /// <summary>
    /// 出入库单据类型
    /// </summary>
    public string? StockActionOrderType { get; set; }

    /// <summary>
    /// 出入库单据编号(模糊)
    /// </summary>
    public string? StockActionOrderNumber { get; set; }

    /// <summary>
    /// 关联类型
    /// </summary>
    public string? RelationType { get; set; }

    /// <summary>
    /// 业务类型
    /// </summary>
    public string? BusinessType { get; set; }

    /// <summary>
    /// 门店Id
    /// </summary>
    public long? StoreId { get; set; }

    /// <summary>
    /// 客户组Id
    /// </summary>
    public long? CustomerGroupId { get; set; }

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
    /// 完成人名称(模糊)
    /// </summary>
    public string? Creator { get; set; }

    /// <summary>
    /// 完成时间起
    /// </summary>
    public DateTime? FinishedTimeStart { get; set; }

    /// <summary>
    /// 完成时间止
    /// </summary>
    public DateTime? FinishedTimeEnd { get; set; }
}

/// <summary>
/// 产品出入库记录分页查询处理器
/// </summary>
[TransientService]
public sealed class GetPageSpuStockActionLogsQueryHandler
    : IQueryHandler<GetPageSpuStockActionLogsQuery, PagedResultDto<SpuStockActionLogDto>>
{
    private readonly ISpuStockActionLogQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">产品出入库记录查询服务</param>
    public GetPageSpuStockActionLogsQueryHandler(ISpuStockActionLogQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <summary>
    /// 处理
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    public Task<PagedResultDto<SpuStockActionLogDto>> HandleAsync(
        GetPageSpuStockActionLogsQuery query,
        CancellationToken cancellationToken
    )
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
