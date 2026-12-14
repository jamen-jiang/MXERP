using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Stores.Queries;

/// <summary>
/// 按Id取门店
/// </summary>
public sealed class GetStoreByIdQuery : IQuery<StoreDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">门店Id</param>
    public GetStoreByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 门店Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id取门店查询处理器
/// </summary>
[TransientService]
public sealed class GetStoreByIdQueryHandler : IQueryHandler<GetStoreByIdQuery, StoreDto>
{
    private readonly IStoreQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">门店查询服务</param>
    public GetStoreByIdQueryHandler(IStoreQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<StoreDto> HandleAsync(GetStoreByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("门店不存在!");
    }
}
