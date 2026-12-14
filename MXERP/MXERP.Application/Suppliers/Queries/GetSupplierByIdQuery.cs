using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Suppliers.Queries;

/// <summary>
/// 按Id取供应商
/// </summary>
public sealed class GetSupplierByIdQuery : IQuery<SupplierDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">供应商Id</param>
    public GetSupplierByIdQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 供应商Id
    /// </summary>
    public long Id { get; private set; }
}

/// <summary>
/// 按Id取供应商查询处理器
/// </summary>
[TransientService]
public sealed class GetSupplierByIdQueryHandler : IQueryHandler<GetSupplierByIdQuery, SupplierDto>
{
    private readonly ISupplierQueryService _queryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">供应商查询服务</param>
    public GetSupplierByIdQueryHandler(ISupplierQueryService queryService)
    {
        _queryService = queryService;
    }

    /// <inheritdoc />
    public async Task<SupplierDto> HandleAsync(GetSupplierByIdQuery query, CancellationToken cancellationToken)
    {
        return await _queryService.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new UserFriendlyException("供应商不存在!");
    }
}
