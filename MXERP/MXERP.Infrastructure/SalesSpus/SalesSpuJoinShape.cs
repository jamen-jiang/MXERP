using CompanyEntity = MXERP.Domain.Companies.Company;
using CurrencyEntity = MXERP.Domain.Currencies.Currency;
using SalesSpuEntity = MXERP.Domain.SalesSpus.SalesSpu;

namespace MXERP.Infrastructure.SalesSpus;

/// <summary>
/// 销售产品查询联表投影: 对应 Java SalesSpuQueryMapper 的 SalesSpu + Company + Currency 左连接
/// <para>Java 的币种取自公司的 CurrencyId(cur.CurrencyId = c.CurrencyId), 不是销售产品自己的字段。</para>
/// </summary>
public sealed class SalesSpuJoinShape
{
    /// <summary>
    /// 销售产品
    /// </summary>
    public SalesSpuEntity SalesSpu { get; set; } = null!;

    /// <summary>
    /// 公司
    /// </summary>
    public CompanyEntity? Company { get; set; }

    /// <summary>
    /// 币种(取公司的币种)
    /// </summary>
    public CurrencyEntity? Currency { get; set; }
}
