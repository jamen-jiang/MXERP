using MXERP.Application.Companies.Queries;
using Snow.Application.Dtos;

namespace MXERP.Application.OrderEvents.Queries;

/// <summary>
/// 订单事件项响应: 与 Java 侧 OrderEventItemResponse 字段一致
/// </summary>
public sealed class OrderEventItemDto : EntityDto
{
    /// <summary>
    /// 订单事件Id
    /// </summary>
    public long OrderEventId { get; set; }

    /// <summary>
    /// 指定收件人
    /// </summary>
    public string? To { get; set; }

    /// <summary>
    /// 指定抄送人
    /// </summary>
    public string? Cc { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 公司列表
    /// </summary>
    public List<CompanyDto> Companies { get; set; } = [];

    /// <summary>
    /// 公司Id列表: 对齐 Java 侧派生的 getCompanyIds()
    /// </summary>
    public List<long> CompanyIds => Companies.Select(x => x.Id).ToList();
}
