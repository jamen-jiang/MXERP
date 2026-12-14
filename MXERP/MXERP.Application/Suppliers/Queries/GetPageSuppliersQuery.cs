using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Suppliers.Queries;

/// <summary>
/// 分页查询供应商: 分页字段来自 <see cref="PagedResultRequestDto"/>(pageIndex / pageSize, 页码从 1 开始)
/// </summary>
public sealed class GetPageSuppliersQuery : PagedResultRequestDto, IQuery<PagedResultDto<SupplierDto>>
{
    /// <summary>
    /// 供应商代码(可空, 模糊匹配)
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// 供应商名称(可空, 模糊匹配)
    /// </summary>
    public string? Name { get; set; }
}

/// <summary>
/// 分页查询供应商处理器
/// </summary>
[TransientService]
public sealed class GetPageSuppliersQueryHandler : IQueryHandler<GetPageSuppliersQuery, PagedResultDto<SupplierDto>>
{
    private readonly ISupplierQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">供应商查询服务</param>
    public GetPageSuppliersQueryHandler(ISupplierQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<PagedResultDto<SupplierDto>> HandleAsync(GetPageSuppliersQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
