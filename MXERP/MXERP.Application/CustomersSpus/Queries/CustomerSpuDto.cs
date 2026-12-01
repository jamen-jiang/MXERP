using Snow.Application.Dtos;

namespace MXERP.Application.CustomersSpus.Queries;

/// <summary>
/// 客人产品响应(对应 Java CustomerSpuResponse)
/// <para>公司信息来自销售产品所属公司(Java 侧 LEFT JOIN Company c ON c.Id = s.CompanyId), 不是客人产品自己的字段。</para>
/// </summary>
public sealed class CustomerSpuDto : AuditedEntityDto
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 镜袋编号(可空)
    /// </summary>
    public string? BagNumber { get; set; }

    /// <summary>
    /// 公司Id(取自销售产品)
    /// </summary>
    public long? CompanyId { get; set; }

    /// <summary>
    /// 公司代码
    /// </summary>
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司名称
    /// </summary>
    public string CompanyName { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long SalesSpuId { get; set; }

    /// <summary>
    /// 销售产品代码
    /// </summary>
    public string SalesSpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品名称
    /// </summary>
    public string SalesSpuName { get; set; } = string.Empty;

    /// <summary>
    /// 品牌Id
    /// </summary>
    public long BrandId { get; set; }

    /// <summary>
    /// 品牌代码(可空)
    /// </summary>
    public string? BrandCode { get; set; }

    /// <summary>
    /// 品牌名称(可空)
    /// </summary>
    public string? BrandName { get; set; }

    /// <summary>
    /// 附件Id集合(对应 Java 的嵌套 select getIdsByCustomerSpuId)
    /// </summary>
    public List<long>? AttachmentIds { get; set; }
}
