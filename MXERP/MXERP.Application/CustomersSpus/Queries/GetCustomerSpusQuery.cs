using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.CustomersSpus.Queries;

/// <summary>
/// 查询客人产品基础资料列表(对应 Java GetCustomerSpusQuery, 下拉框用)
/// </summary>
public sealed class GetCustomerSpusQuery : IQuery<List<CustomerSpuDto>>
{
}

/// <summary>
/// 查询客人产品基础资料列表处理器
/// </summary>
[TransientService]
public sealed class GetCustomerSpusQueryHandler : IQueryHandler<GetCustomerSpusQuery, List<CustomerSpuDto>>
{
    private readonly ICustomerSpuQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">客人产品查询服务</param>
    public GetCustomerSpusQueryHandler(ICustomerSpuQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<CustomerSpuDto>> HandleAsync(GetCustomerSpusQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
