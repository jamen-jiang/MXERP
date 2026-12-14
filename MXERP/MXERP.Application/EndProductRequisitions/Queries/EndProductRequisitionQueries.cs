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

/// <summary>
/// 分页查询成品备货申请
/// </summary>
public sealed class GetPageEndProductRequisitionsQuery : PagedResultRequestDto, IQuery<PagedResultDto<EndProductRequisitionDto>>
{
    public string? Number { get; set; }
    public long? CustomerId { get; set; }
    public string? Applicant { get; set; }
    public string? ApplicationDepartment { get; set; }
    public string? StorageRegion { get; set; }
    public string? Status { get; set; }
    public DateTime? RequestDeliveryDateStart { get; set; }
    public DateTime? RequestDeliveryDateEnd { get; set; }
    public DateTime? CreationTimeStart { get; set; }
    public DateTime? CreationTimeEnd { get; set; }
}

/// <summary>
/// 分页查询成品备货申请处理器
/// </summary>
[TransientService]
public sealed class GetPageEndProductRequisitionsQueryHandler : IQueryHandler<GetPageEndProductRequisitionsQuery, PagedResultDto<EndProductRequisitionDto>>
{
    private readonly IEndProductRequisitionQueryService _queryService;
    public GetPageEndProductRequisitionsQueryHandler(IEndProductRequisitionQueryService queryService) => _queryService = queryService;
    public Task<PagedResultDto<EndProductRequisitionDto>> HandleAsync(GetPageEndProductRequisitionsQuery query, CancellationToken cancellationToken)
        => _queryService.GetPageAsync(query, cancellationToken);
}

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
    public GetEndProductRequisitionByIdQueryHandler(IEndProductRequisitionQueryService queryService) => _queryService = queryService;
    public Task<EndProductRequisitionDto?> HandleAsync(GetEndProductRequisitionByIdQuery query, CancellationToken cancellationToken)
        => _queryService.GetByIdAsync(query.Id, cancellationToken);
}