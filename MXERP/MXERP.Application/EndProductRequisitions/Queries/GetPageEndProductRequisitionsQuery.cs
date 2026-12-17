using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.EndProductRequisitions.Queries;

/// <summary>
/// 分页查询成品备货申请
/// </summary>
public sealed class GetPageEndProductRequisitionsQuery : PagedResultRequestDto, IQuery<PagedResultDto<EndProductRequisitionDto>>
{
    /// <summary>
    /// 申请单号
    /// </summary>
    public string? Number { get; set; }
    /// <summary>
    /// 客户Id
    /// </summary>
    public long? CustomerId { get; set; }
    /// <summary>
    /// 申请部门
    /// </summary>
    public string? ApplicationDepartment { get; set; }
    /// <summary>
    /// 存货地区
    /// </summary>
    public string? StorageRegion { get; set; }
    /// <summary>
    /// 状态
    /// </summary>
    public string? Status { get; set; }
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
/// 分页查询成品备货申请处理器
/// </summary>
[TransientService]
public sealed class GetPageEndProductRequisitionsQueryHandler : IQueryHandler<GetPageEndProductRequisitionsQuery, PagedResultDto<EndProductRequisitionDto>>
{
    private readonly IEndProductRequisitionQueryService _queryService;
    public GetPageEndProductRequisitionsQueryHandler(IEndProductRequisitionQueryService queryService)
    {
        _queryService = queryService;
    }
    public Task<PagedResultDto<EndProductRequisitionDto>> HandleAsync(GetPageEndProductRequisitionsQuery query, CancellationToken cancellationToken)
    {
        return _queryService.GetPageAsync(query, cancellationToken);
    }
}
