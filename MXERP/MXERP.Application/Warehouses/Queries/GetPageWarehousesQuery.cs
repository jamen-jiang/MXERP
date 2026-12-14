using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Warehouses.Queries;

/// <summary>
/// 分页查询仓库: 分页字段来自 <see cref="PagedResultRequestDto"/>
/// </summary>
public sealed class GetPageWarehousesQuery : PagedResultRequestDto, IQuery<PagedResultDto<WarehouseDto>>
{
    /// <summary>
    /// 仓库代码(可空, 模糊匹配)
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// 仓库名称(可空, 模糊匹配)
    /// </summary>
    public string? Name { get; set; }
}

/// <summary>
/// 分页查询仓库处理器
/// </summary>
[TransientService]
public sealed class GetPageWarehousesQueryHandler : IQueryHandler<GetPageWarehousesQuery, PagedResultDto<WarehouseDto>>
{
    private readonly IWarehouseQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">仓库查询服务</param>
    public GetPageWarehousesQueryHandler(IWarehouseQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<WarehouseDto>> HandleAsync(GetPageWarehousesQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
