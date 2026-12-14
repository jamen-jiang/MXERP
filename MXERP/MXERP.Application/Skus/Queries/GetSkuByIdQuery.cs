using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Skus.Queries;

/// <summary>
/// 按Id获取SKU
/// </summary>
public sealed class GetSkuByIdQuery : IQuery<SkuDto>
{
    /// <summary>
    /// 无参构造
    /// </summary>
    public GetSkuByIdQuery()
    {
    }

    /// <summary>
    /// 有参构造
    /// </summary>
    /// <param name="id">SKU Id</param>
    public GetSkuByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// SKU Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 按Id获取SKU查询处理器
/// </summary>
[TransientService]
public sealed class GetSkuByIdQueryHandler : IQueryHandler<GetSkuByIdQuery, SkuDto>
{
    private readonly ISkuQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">SKU查询服务</param>
    public GetSkuByIdQueryHandler(ISkuQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<SkuDto> HandleAsync(GetSkuByIdQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        SkuDto? dto = await _queryService.GetByIdAsync(query.Id, cancellationToken);
        if (dto is null)
        {
            throw new UserFriendlyException("Sku不存在!");
        }

        return dto;
    }
}
