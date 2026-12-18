using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SalesSpus.Queries;

/// <summary>
/// 分页获取销售产品列表
/// </summary>
public sealed class GetPageSalesSpusQuery : PagedResultRequestDto, IQuery<PagedResultDto<SalesSpuDto>>
{
    /// <summary>
    /// 产品类型(可空)
    /// </summary>
    public string? ProductType { get; set; }

    /// <summary>
    /// 客户分组Id(可空)
    /// </summary>
    public long? CustomerGroupId { get; set; }

    /// <summary>
    /// 销售产品代码(可空, 模糊匹配)
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// 产品Id(可空, 按分配项存在性过滤)
    /// </summary>
    public long? SpuId { get; set; }

    /// <summary>
    /// 仓库Id(可空, 按分配项存在性过滤)
    /// </summary>
    public long? WarehouseId { get; set; }
}

/// <summary>
/// 分页获取销售产品列表处理器
/// </summary>
[TransientService]
public sealed class GetPageSalesSpusQueryHandler : IQueryHandler<GetPageSalesSpusQuery, PagedResultDto<SalesSpuDto>>
{
    private readonly ISalesSpuQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">销售产品查询服务</param>
    public GetPageSalesSpusQueryHandler(ISalesSpuQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<SalesSpuDto>> HandleAsync(GetPageSalesSpusQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
