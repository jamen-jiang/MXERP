using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SalesForecasts.Queries;

/// <summary>
/// 销售预测查询服务
/// </summary>
public interface ISalesForecastQueryService
{
    Task<SalesForecastDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<PagedResultDto<SalesForecastDto>> GetPageAsync(GetPageSalesForecastsQuery query, CancellationToken cancellationToken = default);
}

/// <summary>
/// 分页查询销售预测
/// </summary>
public sealed class GetPageSalesForecastsQuery : PagedResultRequestDto, IQuery<PagedResultDto<SalesForecastDto>>
{
    public string? Number { get; set; }
    public long? CustomerId { get; set; }
    public string? ProjectName { get; set; }
    public string? SalesRegion { get; set; }
    public string? Salesperson { get; set; }
    public string? Status { get; set; }
    public string? SalesCode { get; set; }
    public DateTime? LaunchDateStart { get; set; }
    public DateTime? LaunchDateEnd { get; set; }
    public DateTime? CreationTimeStart { get; set; }
    public DateTime? CreationTimeEnd { get; set; }
}

/// <summary>
/// 分页查询销售预测处理器
/// </summary>
[TransientService]
public sealed class GetPageSalesForecastsQueryHandler : IQueryHandler<GetPageSalesForecastsQuery, PagedResultDto<SalesForecastDto>>
{
    private readonly ISalesForecastQueryService _queryService;
    public GetPageSalesForecastsQueryHandler(ISalesForecastQueryService queryService) => _queryService = queryService;
    public Task<PagedResultDto<SalesForecastDto>> HandleAsync(GetPageSalesForecastsQuery query, CancellationToken cancellationToken)
        => _queryService.GetPageAsync(query, cancellationToken);
}

/// <summary>
/// 按Id查询销售预测
/// </summary>
public sealed record GetSalesForecastByIdQuery(long Id) : IQuery<SalesForecastDto?>;

/// <summary>
/// 按Id查询销售预测处理器
/// </summary>
[TransientService]
public sealed class GetSalesForecastByIdQueryHandler : IQueryHandler<GetSalesForecastByIdQuery, SalesForecastDto?>
{
    private readonly ISalesForecastQueryService _queryService;
    public GetSalesForecastByIdQueryHandler(ISalesForecastQueryService queryService) => _queryService = queryService;
    public Task<SalesForecastDto?> HandleAsync(GetSalesForecastByIdQuery query, CancellationToken cancellationToken)
        => _queryService.GetByIdAsync(query.Id, cancellationToken);
}