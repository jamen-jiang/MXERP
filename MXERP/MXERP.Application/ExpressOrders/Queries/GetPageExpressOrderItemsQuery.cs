using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.ExpressOrders.Queries;

/// <summary>
/// 分页获取快递单项列表: 分页字段来自 <see cref="PagedResultRequestDto"/>(pageIndex / pageSize, 页码从 1 开始)
/// </summary>
public sealed class GetPageExpressOrderItemsQuery : PagedResultRequestDto, IQuery<PagedResultDto<ExpressOrderItemQueryDto>>
{
    /// <summary>
    /// 快递单号(可空, 模糊匹配)
    /// </summary>
    public string? Number { get; set; }

    /// <summary>
    /// 客户代码(可空, 模糊匹配)
    /// </summary>
    public string? CustomerCode { get; set; }

    /// <summary>
    /// 格口(可空, 模糊匹配)
    /// </summary>
    public string? Grid { get; set; }

    /// <summary>
    /// 订单号(可空, 模糊匹配)
    /// </summary>
    public string? OrderNumber { get; set; }

    /// <summary>
    /// 客户PO号(可空, 模糊匹配)
    /// </summary>
    public string? CustomerPONumber { get; set; }

    /// <summary>
    /// 镜种名称(可空, 模糊匹配)
    /// </summary>
    public string? LensName { get; set; }
}

/// <summary>
/// 分页获取快递单项列表查询处理器
/// </summary>
[TransientService]
public sealed class GetPageExpressOrderItemsQueryHandler : IQueryHandler<GetPageExpressOrderItemsQuery, PagedResultDto<ExpressOrderItemQueryDto>>
{
    private readonly IExpressOrderQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">快递单查询服务</param>
    public GetPageExpressOrderItemsQueryHandler(IExpressOrderQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<ExpressOrderItemQueryDto>> HandleAsync(GetPageExpressOrderItemsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageItemsAsync(query, cancellationToken);
    }
}
