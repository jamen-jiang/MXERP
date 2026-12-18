using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.CustomerGroups.Queries;

/// <summary>
/// 按Id取客户分组
/// </summary>
public sealed class GetCustomerGroupByIdQuery : IQuery<CustomerGroupDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">客户分组Id</param>
    public GetCustomerGroupByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 客户分组Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id取客户分组查询处理器
/// </summary>
[TransientService]
public sealed class GetCustomerGroupByIdQueryHandler : IQueryHandler<GetCustomerGroupByIdQuery, CustomerGroupDto>
{
    private readonly ICustomerGroupQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">客户分组查询服务</param>
    public GetCustomerGroupByIdQueryHandler(ICustomerGroupQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<CustomerGroupDto> HandleAsync(GetCustomerGroupByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("客户分组不存在!");
    }
}
