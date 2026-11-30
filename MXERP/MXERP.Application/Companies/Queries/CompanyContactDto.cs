namespace MXERP.Application.Companies.Queries;

/// <summary>
/// 公司联系人响应: 与 Java 侧 CompanyContactResponse 字段一致
/// </summary>
public sealed class CompanyContactDto
{
    /// <summary>
    /// 联系人Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 公司Id
    /// </summary>
    public long? CompanyId { get; set; }

    /// <summary>
    /// 姓名
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 电话(可空)
    /// </summary>
    public string? Telephone { get; set; }

    /// <summary>
    /// 地区(可空)
    /// </summary>
    public string? Area { get; set; }

    /// <summary>
    /// 地址(可空)
    /// </summary>
    public string? Address { get; set; }
}
