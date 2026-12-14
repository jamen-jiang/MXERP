using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SpuStocks.Queries;

/// <summary>
/// 分页获取产品库存列表: 对应 Java 侧 GetPageSpuStocksQuery(继承 PageRequestWithUnique&lt;String&gt;)
/// </summary>
/// <remarks>
/// <para>Java 的 SpuStockQueryMapper.getPage 只消费 productType / group / spuId / supplierId / warehouseId /
/// isGreaterThanZero / isFreezeQtyGreaterThanZero; dosage、baseNumber 与 uniqueValues 仅为对齐请求契约而保留。</para>
/// <para>group 过滤时 Java 还额外排除 16 号仓(A008), 这里保持一致。</para>
/// </remarks>
public sealed class GetPageSpuStocksQuery : PagedResultRequestDto, IQuery<PagedResultDto<SpuStockDto>>
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string? ProductType { get; set; }

    /// <summary>
    /// 组别(可空)
    /// </summary>
    public string? Group { get; set; }

    /// <summary>
    /// 数量类型(可空)
    /// </summary>
    public string? QtyType { get; set; }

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
    /// 库存是否大于0(可空)
    /// </summary>
    public bool? IsGreaterThanZero { get; set; }

    /// <summary>
    /// 冻结库存是否大于0(可空)
    /// </summary>
    public bool? IsFreezeQtyGreaterThanZero { get; set; }

    /// <summary>
    /// 用量(保留字段, 与 Java 一致不参与过滤)
    /// </summary>
    public int? Dosage { get; set; }

    /// <summary>
    /// 基数(保留字段, 与 Java 一致不参与过滤)
    /// </summary>
    public double? BaseNumber { get; set; }

    /// <summary>
    /// 唯一值集合(保留字段, 与 Java 一致不参与过滤)
    /// </summary>
    public List<string>? UniqueValues { get; set; }
}

/// <summary>
/// 分页获取产品库存列表处理器
/// </summary>
[TransientService]
public sealed class GetPageSpuStocksQueryHandler : IQueryHandler<GetPageSpuStocksQuery, PagedResultDto<SpuStockDto>>
{
    private readonly ISpuStockQueryService _spuStockQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="spuStockQueryService">产品库存查询服务</param>
    public GetPageSpuStocksQueryHandler(ISpuStockQueryService spuStockQueryService)
    {
        _spuStockQueryService = spuStockQueryService;
    }

    /// <summary>
    /// 处理分页获取产品库存列表
    /// </summary>
    /// <param name="query">分页查询</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页响应</returns>
    public Task<PagedResultDto<SpuStockDto>> HandleAsync(GetPageSpuStocksQuery query, CancellationToken cancellationToken = default)
    {
        return _spuStockQueryService.GetPageAsync(query, cancellationToken);
    }
}
