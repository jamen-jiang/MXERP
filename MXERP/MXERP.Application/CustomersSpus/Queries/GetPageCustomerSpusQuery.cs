using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.CustomersSpus.Queries;

/// <summary>
/// 分页查询客人产品列表(对应 Java GetPageCustomerSpusQuery)
/// </summary>
public sealed class GetPageCustomerSpusQuery : PagedResultRequestDto, IQuery<PagedResultDto<CustomerSpuDto>>
{
    /// <summary>
    /// 产品类型(必填)
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 客户分组Id(可空, 大于 0 才生效, 与 Java XML 的 query.customerGroupId > 0 一致)
    /// </summary>
    public long? CustomerGroupId { get; set; }

    /// <summary>
    /// 销售产品代码(模糊)
    /// </summary>
    public string? SalesSpuCode { get; set; }

    /// <summary>
    /// 代码(模糊)
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// 名称(模糊)
    /// </summary>
    public string? Name { get; set; }
}

/// <summary>
/// 分页查询客人产品列表处理器
/// </summary>
[TransientService]
public sealed class GetPageCustomerSpusQueryHandler : IQueryHandler<GetPageCustomerSpusQuery, PagedResultDto<CustomerSpuDto>>
{
    private readonly ICustomerSpuQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">客人产品查询服务</param>
    public GetPageCustomerSpusQueryHandler(ICustomerSpuQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<CustomerSpuDto>> HandleAsync(GetPageCustomerSpusQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
