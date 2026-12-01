using Snow.Application.Dtos;

namespace MXERP.Application.SalesSpus.Queries;

/// <summary>
/// 销售产品响应(对应 Java SalesSpuResponse)
/// <para>公司/币种由查询服务左连接填充; 分配项/工序/路线按主表Id批量回填。</para>
/// </summary>
public sealed class SalesSpuDto : AuditedEntityDto
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 公司Id
    /// </summary>
    public long CompanyId { get; set; }

    /// <summary>
    /// 公司代码
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司名称
    /// </summary>
    public string CompanyName { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品描述
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 批量订单包装信息
    /// </summary>
    public string? BulkOrderPacketInfo { get; set; }

    /// <summary>
    /// 散镜订单包装信息
    /// </summary>
    public string? RetailOrderPacketInfo { get; set; }

    /// <summary>
    /// 价格
    /// </summary>
    public decimal? Price { get; set; }

    /// <summary>
    /// 币种代码(取公司的币种)
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 属性值
    /// </summary>
    public SortedDictionary<string, object?>? Attributes { get; set; }

    /// <summary>
    /// 分配项列表
    /// </summary>
    public List<SalesSpuAssignItemDto> SalesSpuAssignItems { get; set; } = [];

    /// <summary>
    /// 工序列表
    /// </summary>
    public List<SalesSpuWorkStepDto> SalesSpuWorkSteps { get; set; } = [];

    /// <summary>
    /// 路线列表
    /// </summary>
    public List<SalesSpuRoutingDto> SalesSpuRoutings { get; set; } = [];

    /// <summary>
    /// 附件Id集合
    /// </summary>
    public List<long>? AttachmentIds { get; set; }

    /// <summary>
    /// 打标附件Id集合
    /// </summary>
    public List<long>? MarkingAttachmentIds { get; set; }

    /// <summary>
    /// 工序代码串(逗号分隔): 对应 Java SalesSpuResponse.getWorkStepCodes()
    /// </summary>
    public string WorkStepCodes => string.Join(",", SalesSpuWorkSteps.Select(x => x.WorkStepCode));

    /// <summary>
    /// 工序Id集合: 对应 Java SalesSpuResponse.getWorkStepIds()
    /// </summary>
    public List<long> WorkStepIds => SalesSpuWorkSteps.Select(x => x.WorkStepId).ToList();
}
