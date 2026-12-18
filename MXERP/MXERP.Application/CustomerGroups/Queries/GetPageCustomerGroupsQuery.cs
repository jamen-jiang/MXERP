using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.CustomerGroups.Queries;

/// <summary>
/// 分页查询客户分组: 分页字段来自 <see cref="PagedResultRequestDto"/>(pageIndex / pageSize, 页码从 1 开始)
/// </summary>
public sealed class GetPageCustomerGroupsQuery : PagedResultRequestDto, IQuery<PagedResultDto<CustomerGroupDto>>
{
    /// <summary>
    /// 客户分组代码(可空, 模糊匹配)
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// 客户分组名称(可空, 模糊匹配)
    /// </summary>
    public string? Name { get; set; }
}

/// <summary>
/// 分页查询客户分组处理器
/// </summary>
[TransientService]
public sealed class GetPageCustomerGroupsQueryHandler : IQueryHandler<GetPageCustomerGroupsQuery, PagedResultDto<CustomerGroupDto>>
{
    private readonly ICustomerGroupQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">客户分组查询服务</param>
    public GetPageCustomerGroupsQueryHandler(ICustomerGroupQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<CustomerGroupDto>> HandleAsync(GetPageCustomerGroupsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
