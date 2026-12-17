using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.EndProductRequisitions.Queries;

/// <summary>
/// 成品备货申请查询服务
/// </summary>
public interface IEndProductRequisitionQueryService
{
    Task<EndProductRequisitionDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<PagedResultDto<EndProductRequisitionDto>> GetPageAsync(GetPageEndProductRequisitionsQuery query, CancellationToken cancellationToken = default);
}
