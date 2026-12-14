using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.CustomersSpus.Queries;

/// <summary>
/// 按Id查询客人产品(对应 Java GetCustomerSpuByIdQuery)
/// </summary>
public sealed class GetCustomerSpuByIdQuery : IQuery<CustomerSpuDto>
{
    /// <summary>
    /// 构造器(供模型绑定使用)
    /// </summary>
    public GetCustomerSpuByIdQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">客人产品Id</param>
    public GetCustomerSpuByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 客人产品Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 按Id查询客人产品处理器
/// </summary>
[TransientService]
public sealed class GetCustomerSpuByIdQueryHandler : IQueryHandler<GetCustomerSpuByIdQuery, CustomerSpuDto>
{
    private readonly ICustomerSpuQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">客人产品查询服务</param>
    public GetCustomerSpuByIdQueryHandler(ICustomerSpuQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<CustomerSpuDto> HandleAsync(GetCustomerSpuByIdQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);

        CustomerSpuDto? dto = await _queryService.GetByIdAsync(query.Id, cancellationToken);
        if (dto is null)
        {
            throw new UserFriendlyException("客人产品不存在!");
        }

        return dto;
    }
}
