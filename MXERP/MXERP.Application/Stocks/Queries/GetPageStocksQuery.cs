using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Stocks.Queries;

/// <summary>
/// 分页获取库存
/// </summary>
public sealed class GetPageStocksQuery : PagedResultRequestDto, IQuery<PagedResultDto<StockDto>>
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string? ProductType { get; set; }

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
    /// 库存大于0
    /// </summary>
    public bool? IsGreaterThanZero { get; set; }

    /// <summary>
    /// 冻结库存大于0
    /// </summary>
    public bool? IsFreezeQtyGreaterThanZero { get; set; }

    /// <summary>
    /// 度数(保留字段,与 Java 一致不参与过滤)
    /// </summary>
    public int? Dosage { get; set; }

    /// <summary>
    /// 基弧(保留字段,与 Java 一致不参与过滤)
    /// </summary>
    public double? BaseNumber { get; set; }

    /// <summary>
    /// Sku属性过滤
    /// </summary>
    public Dictionary<string, string?>? SpecAttributes { get; set; }

    /// <summary>
    /// 非关键属性过滤
    /// </summary>
    public Dictionary<string, string?>? Attributes { get; set; }
}

/// <summary>
/// 分页获取库存处理器
/// </summary>
[TransientService]
public sealed class GetPageStocksQueryHandler : IQueryHandler<GetPageStocksQuery, PagedResultDto<StockDto>>
{
    private readonly IStockQueryService _stockQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    public GetPageStocksQueryHandler(IStockQueryService stockQueryService)
    {
        _stockQueryService = stockQueryService;
    }

    /// <summary>
    /// 处理
    /// </summary>
    public Task<PagedResultDto<StockDto>> HandleAsync(GetPageStocksQuery query, CancellationToken cancellationToken = default)
    {
        return _stockQueryService.GetPageAsync(query, cancellationToken);
    }
}
