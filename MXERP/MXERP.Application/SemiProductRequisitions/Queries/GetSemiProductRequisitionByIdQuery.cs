using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SemiProductRequisitions.Queries;

/// <summary>
/// 按Id查询半成品备货申请
/// </summary>
public sealed record GetSemiProductRequisitionByIdQuery(long Id) : IQuery<SemiProductRequisitionDto?>;
/// <summary>
/// 按Id查询半成品备货申请处理器
/// </summary>
[TransientService]
public sealed class GetSemiProductRequisitionByIdQueryHandler : IQueryHandler<GetSemiProductRequisitionByIdQuery, SemiProductRequisitionDto?>
{
    private readonly ISemiProductRequisitionQueryService _queryService;
    public GetSemiProductRequisitionByIdQueryHandler(ISemiProductRequisitionQueryService queryService)
    {
        _queryService = queryService;
    }
    public Task<SemiProductRequisitionDto?> HandleAsync(GetSemiProductRequisitionByIdQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetByIdAsync(query.Id, cancellationToken);
    }
}
