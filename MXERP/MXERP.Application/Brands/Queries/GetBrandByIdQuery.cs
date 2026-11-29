using MXERP.Common.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Brands.Queries;

/// <summary>
/// 按Id取品牌
/// </summary>
public sealed class GetBrandByIdQuery : IQuery<BrandDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">品牌Id</param>
    public GetBrandByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 品牌Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id取品牌查询处理器
/// </summary>
public sealed class GetBrandByIdQueryHandler : IQueryHandler<GetBrandByIdQuery, BrandDto>
{
    private readonly IBrandQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">品牌查询服务</param>
    public GetBrandByIdQueryHandler(IBrandQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<BrandDto> HandleAsync(GetBrandByIdQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new ApiException("品牌不存在!");
    }
}
