using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Warehouses.Queries;

/// <summary>
/// 查询仓库列表(下拉框用): 对应 Java 的 GetWarehousesQuery, 本身没有任何查询条件
/// </summary>
public sealed class GetWarehousesQuery : IQuery<List<WarehouseDto>>
{
}

/// <summary>
/// 查询仓库列表处理器
/// </summary>
[TransientService]
public sealed class GetWarehousesQueryHandler : IQueryHandler<GetWarehousesQuery, List<WarehouseDto>>
{
    private readonly IWarehouseQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">仓库查询服务</param>
    public GetWarehousesQueryHandler(IWarehouseQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<WarehouseDto>> HandleAsync(GetWarehousesQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(query, cancellationToken);
    }
}
