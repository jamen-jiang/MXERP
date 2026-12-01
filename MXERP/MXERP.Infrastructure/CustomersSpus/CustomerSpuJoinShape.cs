using BrandEntity = MXERP.Domain.Brands.Brand;
using CompanyEntity = MXERP.Domain.Companies.Company;
using CustomerSpuEntity = MXERP.Domain.CustomersSpus.CustomerSpu;
using SalesSpuEntity = MXERP.Domain.SalesSpus.SalesSpu;

namespace MXERP.Infrastructure.CustomersSpus;

/// <summary>
/// 「客人产品左连接销售产品/公司/品牌」的中间形状: 供 Mapster 投影成 <see cref="MXERP.Application.CustomersSpus.Queries.CustomerSpuDto"/>
/// </summary>
public sealed class CustomerSpuJoinShape
{
    /// <summary>
    /// 客人产品
    /// </summary>
    public CustomerSpuEntity CustomerSpu { get; set; } = default!;

    /// <summary>
    /// 销售产品(左连接, 可能为 null)
    /// </summary>
    public SalesSpuEntity? SalesSpu { get; set; }

    /// <summary>
    /// 公司(来自销售产品, 左连接, 可能为 null)
    /// </summary>
    public CompanyEntity? Company { get; set; }

    /// <summary>
    /// 品牌(左连接, 可能为 null)
    /// </summary>
    public BrandEntity? Brand { get; set; }
}
