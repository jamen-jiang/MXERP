using MXERP.Domain.Companies;
using CurrencyEntity = MXERP.Domain.Currencies.Currency;

namespace MXERP.Application.Companies.Queries;

/// <summary>
/// 公司查询的中间形状: 主表实体 + 左连接到的币种
/// <para>公司聚合上没有 Currency 导航属性, 所以币种只能在查询里显式左连接进来,
/// 再由 <c>CompanyMappingProfile</c> 摊平成 <see cref="CompanyDto"/> 的 CurrencyCode。</para>
/// </summary>
public sealed class CompanyJoinShape
{
    /// <summary>
    /// 公司实体
    /// </summary>
    public Company Company { get; set; } = null!;

    /// <summary>
    /// 币种(左连接, 可能为空)
    /// </summary>
    public CurrencyEntity? Currency { get; set; }
}
