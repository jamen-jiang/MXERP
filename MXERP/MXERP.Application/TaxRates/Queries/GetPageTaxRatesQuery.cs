using Snow.Application.Dtos;
using Snow.Messaging;

namespace MXERP.Application.TaxRates.Queries;

/// <summary>
/// 分页查询税率: 分页字段来自 <see cref="PagedResultRequestDto"/>(pageIndex / pageSize, 页码从 1 开始)
/// </summary>
public sealed class GetPageTaxRatesQuery : PagedResultRequestDto, IQuery<PagedResultDto<TaxRateDto>>
{
    /// <summary>
    /// 代码(可空, 模糊匹配)
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// 名称(可空, 模糊匹配)
    /// </summary>
    public string? Name { get; set; }
}

/// <summary>
/// 分页查询税率处理器
/// </summary>
public sealed class GetPageTaxRatesQueryHandler : IQueryHandler<GetPageTaxRatesQuery, PagedResultDto<TaxRateDto>>
{
    private readonly ITaxRateQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">税率查询服务</param>
    public GetPageTaxRatesQueryHandler(ITaxRateQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<TaxRateDto>> HandleAsync(GetPageTaxRatesQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
