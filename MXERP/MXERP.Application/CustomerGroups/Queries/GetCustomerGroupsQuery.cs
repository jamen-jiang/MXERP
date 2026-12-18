using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.CustomerGroups.Queries;

/// <summary>
/// 全部客户分组查询(下拉框用)
/// </summary>
public sealed class GetCustomerGroupsQuery : IQuery<List<CustomerGroupDto>>
{
}

/// <summary>
/// 全部客户分组查询处理器
/// </summary>
[TransientService]
public sealed class GetCustomerGroupsQueryHandler : IQueryHandler<GetCustomerGroupsQuery, List<CustomerGroupDto>>
{
    private readonly ICustomerGroupQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">客户分组查询服务</param>
    public GetCustomerGroupsQueryHandler(ICustomerGroupQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<CustomerGroupDto>> HandleAsync(GetCustomerGroupsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(cancellationToken);
    }
}
