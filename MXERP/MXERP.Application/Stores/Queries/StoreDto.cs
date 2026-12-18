using Snow.Application.Dtos;

namespace MXERP.Application.Stores.Queries;

/// <summary>
/// 门店响应: 与 Java 侧 StoreResponse 字段一致
/// <para>继承 <see cref="AuditedEntityDto"/>: 主键与创建/更新审计字段全部由基类提供, 这里只声明业务字段。</para>
/// <para><see cref="CustomerGroupCode"/>/<see cref="CustomerGroupName"/> 不在聚合上, 由查询服务 JOIN 客户分组表填进来。</para>
/// </summary>
public sealed class StoreDto : AuditedEntityDto
{
    /// <summary>
    /// 客户分组Id
    /// </summary>
    public long CustomerGroupId { get; set; }

    /// <summary>
    /// 客户分组代码
    /// </summary>
    public string CustomerGroupCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户分组名称
    /// </summary>
    public string CustomerGroupName { get; set; } = string.Empty;

    /// <summary>
    /// 门店代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 门店名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 门店简称(可空)
    /// </summary>
    public string? ShortName { get; set; }

    /// <summary>
    /// 门店编号(可空)
    /// </summary>
    public string? Number { get; set; }

    /// <summary>
    /// 发票抬头(可空)
    /// </summary>
    public string? InvoiceTitle { get; set; }

    /// <summary>
    /// 电话号码(可空)
    /// </summary>
    public string? Telephone { get; set; }

    /// <summary>
    /// 传真(可空)
    /// </summary>
    public string? Fax { get; set; }

    /// <summary>
    /// 邮箱(可空)
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// 区号代码(可空)
    /// </summary>
    public string? CityCode { get; set; }

    /// <summary>
    /// 区号名称(可空)
    /// </summary>
    public string? CityName { get; set; }

    /// <summary>
    /// 地区代码(可空)
    /// </summary>
    public string? AreaCode { get; set; }

    /// <summary>
    /// 邮政编码(可空)
    /// </summary>
    public string? PostCode { get; set; }

    /// <summary>
    /// 物流代码(可空)
    /// </summary>
    public string? LogisticsCode { get; set; }

    /// <summary>
    /// 物流名称(可空)
    /// </summary>
    public string? LogisticsName { get; set; }

    /// <summary>
    /// 代表人(可空)
    /// </summary>
    public string? Signer { get; set; }

    /// <summary>
    /// 转换代码(可空)
    /// </summary>
    public string? ConvertCode { get; set; }

    /// <summary>
    /// 门店地址(可空)
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// 门店账户地址(可空)
    /// </summary>
    public string? BillingAddress { get; set; }

    /// <summary>
    /// 门店联系人列表
    /// </summary>
    public List<StoreContactDto> StoreContacts { get; set; } = new List<StoreContactDto>();
}
