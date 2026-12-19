using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.SemiProductRequisitions.Queries;

/// <summary>
/// 分页查询半成品备货申请
/// </summary>
public sealed class GetPageSemiProductRequisitionsQuery : PagedResultRequestDto, IQuery<PagedResultDto<SemiProductRequisitionDto>>
{
    /// <summary>
    /// 申请单号
    /// </summary>
    public string? Number { get; set; }
    /// <summary>
    /// 销售预估Id
    /// </summary>
    public long? SalesForecastId { get; set; }
    /// <summary>
    /// 销售预估单号
    /// </summary>
    public string? SalesForecastNumber { get; set; }
    /// <summary>
    /// 客户组Id
    /// </summary>
    public long? CustomerId { get; set; }
    /// <summary>
    /// 申请部门Id
    /// </summary>
    public long? ApplicationDepartmentId { get; set; }
    /// <summary>
    /// 申请人Id
    /// </summary>
    public long? ApplicantId { get; set; }
    /// <summary>
    /// 申请人
    /// </summary>
    public string? Applicant { get; set; }
    /// <summary>
    /// 存货地区
    /// </summary>
    public string? StorageRegion { get; set; }
    /// <summary>
    /// 状态
    /// </summary>
    public string? Status { get; set; }
    /// <summary>
    /// 申请时间开始
    /// </summary>
    public DateTime? ApplicationTimeStart { get; set; }
    /// <summary>
    /// 申请时间结束
    /// </summary>
    public DateTime? ApplicationTimeEnd { get; set; }
    /// <summary>
    /// 交货时间开始
    /// </summary>
    public DateTime? DeliveryTimeStart { get; set; }
    /// <summary>
    /// 交货时间结束
    /// </summary>
    public DateTime? DeliveryTimeEnd { get; set; }
    /// <summary>
    /// 创建时间开始
    /// </summary>
    public DateTime? CreationTimeStart { get; set; }
    /// <summary>
    /// 创建时间结束
    /// </summary>
    public DateTime? CreationTimeEnd { get; set; }
}
/// <summary>
/// 分页查询半成品备货申请处理器
/// </summary>
[TransientService]
public sealed class GetPageSemiProductRequisitionsQueryHandler : IQueryHandler<GetPageSemiProductRequisitionsQuery, PagedResultDto<SemiProductRequisitionDto>>
{
    private readonly ISemiProductRequisitionQueryService _queryService;
    public GetPageSemiProductRequisitionsQueryHandler(ISemiProductRequisitionQueryService queryService)
    {
        _queryService = queryService;
    }
    public Task<PagedResultDto<SemiProductRequisitionDto>> HandleAsync(GetPageSemiProductRequisitionsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
