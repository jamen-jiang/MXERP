using MXERP.Application.Common.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SalesSpus.Queries;

/// <summary>
/// 获取销售产品下拉框项(code 去重, 按 code 升序)
/// </summary>
public sealed class GetSalesSpuComboBoxItemsQuery : IQuery<List<ComboBoxItemDto>>
{
}

/// <summary>
/// 获取销售产品下拉框项处理器
/// </summary>
[TransientService]
public sealed class GetSalesSpuComboBoxItemsQueryHandler : IQueryHandler<GetSalesSpuComboBoxItemsQuery, List<ComboBoxItemDto>>
{
    private readonly ISalesSpuQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">销售产品查询服务</param>
    public GetSalesSpuComboBoxItemsQueryHandler(ISalesSpuQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<ComboBoxItemDto>> HandleAsync(GetSalesSpuComboBoxItemsQuery query, CancellationToken cancellationToken = default)
    {
        return _queryService.GetComboBoxItemsAsync(cancellationToken);
    }
}
