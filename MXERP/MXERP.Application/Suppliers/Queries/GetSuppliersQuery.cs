using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Suppliers.Queries;

/// <summary>
/// 查询供应商列表(下拉框用): 对应 Java 的 GetSuppliersQuery, 本身没有任何查询条件
/// </summary>
public sealed class GetSuppliersQuery : IQuery<List<SupplierDto>>
{
}

/// <summary>
/// 查询供应商列表处理器
/// </summary>
[TransientService]
public sealed class GetSuppliersQueryHandler : IQueryHandler<GetSuppliersQuery, List<SupplierDto>>
{
    private readonly ISupplierQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">供应商查询服务</param>
    public GetSuppliersQueryHandler(ISupplierQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public Task<List<SupplierDto>> HandleAsync(GetSuppliersQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetListAsync(query, cancellationToken);
    }
}
