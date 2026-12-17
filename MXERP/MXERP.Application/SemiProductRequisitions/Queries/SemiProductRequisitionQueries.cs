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

/// <summary>
/// 分页查询半成品备货申请
/// </summary>
public sealed class GetPageSemiProductRequisitionsQuery : PagedResultRequestDto, IQuery<PagedResultDto<SemiProductRequisitionDto>>
{
    public string? Number { get; set; }
    public long? SalesForecastId { get; set; }
    public string? SalesForecastNumber { get; set; }
    public long? CustomerId { get; set; }
    public string? Applicant { get; set; }
    public string? ApplicationRegion { get; set; }
    public string? StorageRegion { get; set; }
    public string? Status { get; set; }
    public DateTime? ApplicationTimeStart { get; set; }
    public DateTime? ApplicationTimeEnd { get; set; }
    public DateTime? DeliveryTimeStart { get; set; }
    public DateTime? DeliveryTimeEnd { get; set; }
    public DateTime? CreationTimeStart { get; set; }
    public DateTime? CreationTimeEnd { get; set; }
}

/// <summary>
/// 分页查询半成品备货申请处理器
/// </summary>
[TransientService]
public sealed class GetPageSemiProductRequisitionsQueryHandler : IQueryHandler<GetPageSemiProductRequisitionsQuery, PagedResultDto<SemiProductRequisitionDto>>
{
    private readonly ISemiProductRequisitionQueryService _queryService;
    public GetPageSemiProductRequisitionsQueryHandler(ISemiProductRequisitionQueryService queryService) => _queryService = queryService;
    public Task<PagedResultDto<SemiProductRequisitionDto>> HandleAsync(GetPageSemiProductRequisitionsQuery query, CancellationToken cancellationToken)
        => _queryService.GetPageAsync(query, cancellationToken);
}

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
    public GetSemiProductRequisitionByIdQueryHandler(ISemiProductRequisitionQueryService queryService) => _queryService = queryService;
    public Task<SemiProductRequisitionDto?> HandleAsync(GetSemiProductRequisitionByIdQuery query, CancellationToken cancellationToken)
        => _queryService.GetByIdAsync(query.Id, cancellationToken);
}