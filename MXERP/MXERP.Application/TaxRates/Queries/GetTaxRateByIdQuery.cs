using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.TaxRates.Queries;

/// <summary>
/// 按Id取税率
/// </summary>
public sealed class GetTaxRateByIdQuery : IQuery<TaxRateDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">税率Id</param>
    public GetTaxRateByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 税率Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id取税率查询处理器
/// </summary>
[TransientService]
public sealed class GetTaxRateByIdQueryHandler : IQueryHandler<GetTaxRateByIdQuery, TaxRateDto>
{
    private readonly ITaxRateQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">税率查询服务</param>
    public GetTaxRateByIdQueryHandler(ITaxRateQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<TaxRateDto> HandleAsync(GetTaxRateByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("税率不存在!");
    }
}
