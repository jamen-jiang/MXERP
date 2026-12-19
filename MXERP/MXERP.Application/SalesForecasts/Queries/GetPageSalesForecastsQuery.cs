using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SalesForecasts.Queries;

/// <summary>
/// 分页查询销售预估
/// </summary>
public sealed class GetPageSalesForecastsQuery : PagedResultRequestDto, IQuery<PagedResultDto<SalesForecastDto>>
{
    /// <summary>
    /// 销售预估单号
    /// </summary>
    public string? Number { get; set; }
    /// <summary>
    /// 部门Id
    /// </summary>
    public long? DepartmentId { get; set; }
    /// <summary>
    /// 客户组Id
    /// </summary>
    public long? CustomerId { get; set; }
    /// <summary>
    /// 项目名称
    /// </summary>
    public string? ProjectName { get; set; }
    /// <summary>
    /// 销售地区
    /// </summary>
    public string? SalesRegion { get; set; }
    /// <summary>
    /// 状态
    /// </summary>
    public string? Status { get; set; }
    /// <summary>
    /// 销售代码
    /// </summary>
    public string? SalesCode { get; set; }
    /// <summary>
    /// 销售时间开始
    /// </summary>
    public DateTime? LaunchTimeStart { get; set; }
    /// <summary>
    /// 销售时间结束
    /// </summary>
    public DateTime? LaunchTimeEnd { get; set; }
    /// <summary>
    /// 创建时间开始
    /// </summary>
    public DateTime? CreationTimeStart { get; set; }
    /// <summary>
    /// 创建时间结束
    /// </summary>
    public DateTime? CreationTimeEnd { get; set; }
}

/// <summary>
/// 分页查询销售预估处理器
/// </summary>
[TransientService]
public sealed class GetPageSalesForecastsQueryHandler : IQueryHandler<GetPageSalesForecastsQuery, PagedResultDto<SalesForecastDto>>
{
    private readonly ISalesForecastQueryService _queryService;
    public GetPageSalesForecastsQueryHandler(ISalesForecastQueryService queryService)
    {
        _queryService = queryService;
    }
    public Task<PagedResultDto<SalesForecastDto>> HandleAsync(GetPageSalesForecastsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
