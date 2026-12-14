using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Warehouses.Queries;

/// <summary>
/// 按Id取仓库
/// </summary>
public sealed class GetWarehouseByIdQuery : IQuery<WarehouseDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">仓库Id</param>
    public GetWarehouseByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 仓库Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id取仓库查询处理器
/// </summary>
[TransientService]
public sealed class GetWarehouseByIdQueryHandler : IQueryHandler<GetWarehouseByIdQuery, WarehouseDto>
{
    private readonly IWarehouseQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">仓库查询服务</param>
    public GetWarehouseByIdQueryHandler(IWarehouseQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<WarehouseDto> HandleAsync(GetWarehouseByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("仓库不存在!");
    }
}
