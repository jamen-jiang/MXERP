using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SalesSpus.Queries;

/// <summary>
/// 按Id获取销售产品
/// </summary>
public sealed class GetSalesSpuByIdQuery : IQuery<SalesSpuDto>
{
    /// <summary>
    /// 供模型绑定使用的无参构造器
    /// </summary>
    public GetSalesSpuByIdQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">销售产品Id</param>
    public GetSalesSpuByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 按Id获取销售产品处理器
/// </summary>
[TransientService]
public sealed class GetSalesSpuByIdQueryHandler : IQueryHandler<GetSalesSpuByIdQuery, SalesSpuDto>
{
    private readonly ISalesSpuQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">销售产品查询服务</param>
    public GetSalesSpuByIdQueryHandler(ISalesSpuQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<SalesSpuDto> HandleAsync(GetSalesSpuByIdQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        SalesSpuDto? dto = await _queryService.GetByIdAsync(query.Id, cancellationToken);
        return dto ?? throw new UserFriendlyException("销售产品不存在!");
    }
}
