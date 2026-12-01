using SalesSkuEntity = MXERP.Domain.SalesSkus.SalesSku;
using SalesSpuEntity = MXERP.Domain.SalesSpus.SalesSpu;
using CompanyEntity = MXERP.Domain.Companies.Company;

namespace MXERP.Infrastructure.SalesSkus;

/// <summary>
/// 销售SKU查询连接形状: 销售SKU + 公司 + 销售产品
/// </summary>
public sealed class SalesSkuJoinShape
{
    /// <summary>
    /// 销售SKU
    /// </summary>
    public SalesSkuEntity SalesSku { get; set; } = default!;

    /// <summary>
    /// 公司
    /// </summary>
    public CompanyEntity? Company { get; set; }

    /// <summary>
    /// 销售产品
    /// </summary>
    public SalesSpuEntity? SalesSpu { get; set; }
}
