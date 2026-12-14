using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SalesSkus.Queries;

/// <summary>
/// 按Id获取销售SKU
/// </summary>
public sealed class GetSalesSkuByIdQuery : IQuery<SalesSkuDto>
{
    /// <summary>
    /// 无参构造
    /// </summary>
    public GetSalesSkuByIdQuery()
    {
    }

    /// <summary>
    /// 有参构造
    /// </summary>
    /// <param name="id">销售SKU Id</param>
    public GetSalesSkuByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 销售SKU Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 按Id获取销售SKU查询处理器
/// </summary>
[TransientService]
public sealed class GetSalesSkuByIdQueryHandler : IQueryHandler<GetSalesSkuByIdQuery, SalesSkuDto>
{
    private readonly ISalesSkuQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">销售SKU查询服务</param>
    public GetSalesSkuByIdQueryHandler(ISalesSkuQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<SalesSkuDto> HandleAsync(GetSalesSkuByIdQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        SalesSkuDto? dto = await _queryService.GetByIdAsync(query.Id, cancellationToken);
        if (dto is null)
        {
            throw new UserFriendlyException("销售Sku不存在!");
        }

        return dto;
    }
}
