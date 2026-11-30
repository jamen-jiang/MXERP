namespace MXERP.Application.Stores.Queries;

/// <summary>
/// 门店联系人响应: 与 Java 侧 StoreContactResponse 字段一致
/// <para>比公司联系人多了 CompanyId/CompanyCode/CompanyName, 由查询服务左连接公司表填进来。</para>
/// </summary>
public sealed class StoreContactDto
{
    /// <summary>
    /// 联系人Id
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// 门店Id
    /// </summary>
    public long? StoreId { get; set; }

    /// <summary>
    /// 姓名
    /// </summary>
    public string Name { get; set; } = string.Empty;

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
