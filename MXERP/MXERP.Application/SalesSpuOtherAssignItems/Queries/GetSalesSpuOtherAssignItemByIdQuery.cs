using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SalesSpuOtherAssignItems.Queries;

/// <summary>
/// 按Id获取销售产品其他分配项
/// </summary>
public sealed class GetSalesSpuOtherAssignItemByIdQuery : IQuery<SalesSpuOtherAssignItemDto>
{
    /// <summary>
    /// 无参构造
    /// </summary>
    public GetSalesSpuOtherAssignItemByIdQuery()
    {
    }

    /// <summary>
    /// 有参构造
    /// </summary>
    /// <param name="id">Id</param>
    public GetSalesSpuOtherAssignItemByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 按Id获取销售产品其他分配项查询处理器
/// </summary>
[TransientService]
public sealed class GetSalesSpuOtherAssignItemByIdQueryHandler : IQueryHandler<GetSalesSpuOtherAssignItemByIdQuery, SalesSpuOtherAssignItemDto>
{
    private readonly ISalesSpuOtherAssignItemQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">查询服务</param>
    public GetSalesSpuOtherAssignItemByIdQueryHandler(ISalesSpuOtherAssignItemQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<SalesSpuOtherAssignItemDto> HandleAsync(GetSalesSpuOtherAssignItemByIdQuery query, CancellationToken cancellationToken = default)
    {
        SalesSpuOtherAssignItemDto? dto = await _queryService.GetByIdAsync(query.Id, cancellationToken);
        if (dto == null)
        {
            throw new UserFriendlyException("销售产品其他分配项不存在!");
        }

        return dto;
    }
}
