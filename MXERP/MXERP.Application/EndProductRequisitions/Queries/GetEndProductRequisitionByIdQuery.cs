using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.EndProductRequisitions.Queries;

/// <summary>
/// 按Id查询成品备货申请
/// </summary>
public sealed record GetEndProductRequisitionByIdQuery(long Id) : IQuery<EndProductRequisitionDto?>;
/// <summary>
/// 按Id查询成品备货申请处理器
/// </summary>
[TransientService]
public sealed class GetEndProductRequisitionByIdQueryHandler : IQueryHandler<GetEndProductRequisitionByIdQuery, EndProductRequisitionDto?>
{
    private readonly IEndProductRequisitionQueryService _queryService;
    public GetEndProductRequisitionByIdQueryHandler(IEndProductRequisitionQueryService queryService)
    {
        _queryService = queryService;
    }
    public Task<EndProductRequisitionDto?> HandleAsync(GetEndProductRequisitionByIdQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetByIdAsync(query.Id, cancellationToken);
    }
}
