using Snow.Application.Dtos;
using Snow.Messaging;

namespace MXERP.Application.Currencies.Queries;

/// <summary>
/// 分页查询币种: 分页字段来自 <see cref="PagedResultRequestDto"/>(pageIndex / pageSize, 页码从 1 开始)
/// </summary>
public sealed class GetPageCurrenciesQuery : PagedResultRequestDto, IQuery<PagedResultDto<CurrencyDto>>
{
    /// <summary>
    /// 币种代码(可空, 模糊匹配)
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// 币种名称(可空, 模糊匹配)
    /// </summary>
    public string? Name { get; set; }
}

/// <summary>
/// 分页查询币种处理器
/// </summary>
public sealed class GetPageCurrenciesQueryHandler : IQueryHandler<GetPageCurrenciesQuery, PagedResultDto<CurrencyDto>>
{
    private readonly ICurrencyQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">币种查询服务</param>
    public GetPageCurrenciesQueryHandler(ICurrencyQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<CurrencyDto>> HandleAsync(GetPageCurrenciesQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
