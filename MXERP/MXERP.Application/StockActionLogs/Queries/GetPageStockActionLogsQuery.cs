using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.StockActionLogs.Queries;

/// <summary>
/// 出入库记录分页查询
/// </summary>
/// <remarks>
/// 对应 Java 侧 GetPageStockActionLogsQuery。
/// </remarks>
public sealed class GetPageStockActionLogsQuery : PagedResultRequestDto, IQuery<PagedResultDto<StockActionLogDto>>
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
    /// Sku属性过滤(键值精确匹配)
    /// </summary>
    public Dictionary<string, string?>? SpecAttributes { get; set; }

    /// <summary>
    /// 非关键属性过滤(键值精确匹配)
    /// </summary>
    public Dictionary<string, string?>? Attributes { get; set; }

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
/// 出入库记录分页查询处理器
/// </summary>
[TransientService]
public sealed class GetPageStockActionLogsQueryHandler : IQueryHandler<GetPageStockActionLogsQuery, PagedResultDto<StockActionLogDto>>
{
    private readonly IStockActionLogQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出入库记录查询服务</param>
    public GetPageStockActionLogsQueryHandler(IStockActionLogQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <summary>
    /// 处理
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    public Task<PagedResultDto<StockActionLogDto>> HandleAsync(GetPageStockActionLogsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
