using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SemiProductRequisitions.Queries;

/// <summary>
/// 半成品备货申请查询服务
/// </summary>
public interface ISemiProductRequisitionQueryService
{
    Task<SemiProductRequisitionDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<PagedResultDto<SemiProductRequisitionDto>> GetPageAsync(GetPageSemiProductRequisitionsQuery query, CancellationToken cancellationToken = default);
}
