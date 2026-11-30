using Snow.Application.Dtos;

namespace MXERP.Application.Companies.Queries;

/// <summary>
/// 公司响应: 与 Java 侧 CompanyResponse 字段一致
/// <para>继承 <see cref="AuditedEntityDto"/>: 主键与创建/更新审计字段全部由基类提供, 这里只声明业务字段。</para>
/// <para><see cref="CurrencyCode"/> 不在聚合上, 由查询服务 JOIN 币种表填进来。</para>
/// </summary>
public sealed class CompanyDto : AuditedEntityDto
{
    /// <summary>
    /// 区域(枚举名)
    /// </summary>
    public string Region { get; set; } = string.Empty;

    /// <summary>
    /// 组别(枚举名, 可空)
    /// </summary>
    public string? Group { get; set; }

    /// <summary>
    /// 代码
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 名称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 简称(可空)
    /// </summary>
    public string? ShortName { get; set; }

    /// <summary>
    /// 数字代码(可空)
    /// </summary>
    public string? NumberCode { get; set; }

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
    /// 地区代码(可空)
    /// </summary>
    public string? AreaCode { get; set; }

    /// <summary>
    /// 邮政编码(可空)
    /// </summary>
    public string? PostCode { get; set; }

    /// <summary>
    /// 币种Id
    /// </summary>
    public long CurrencyId { get; set; }

    /// <summary>
    /// 币种代码
    /// </summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 地址(可空)
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// 账户地址(可空)
    /// </summary>
    public string? BillingAddress { get; set; }

    /// <summary>
    /// 排序(可空)
    /// </summary>
    public int? Sort { get; set; }

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 联系人列表
    /// </summary>
    public List<CompanyContactDto> CompanyContacts { get; set; } = new List<CompanyContactDto>();
}
