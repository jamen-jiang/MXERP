using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Currencies.Queries;

/// <summary>
/// 按Id取币种
/// </summary>
public sealed class GetCurrencyByIdQuery : IQuery<CurrencyDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">币种Id</param>
    public GetCurrencyByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 币种Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id取币种查询处理器
/// </summary>
[TransientService]
public sealed class GetCurrencyByIdQueryHandler : IQueryHandler<GetCurrencyByIdQuery, CurrencyDto>
{
    private readonly ICurrencyQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">币种查询服务</param>
    public GetCurrencyByIdQueryHandler(ICurrencyQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<CurrencyDto> HandleAsync(GetCurrencyByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("币种不存在!");
    }
}
