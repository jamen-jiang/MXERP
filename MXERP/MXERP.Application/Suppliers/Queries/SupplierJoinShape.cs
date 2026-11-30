using MXERP.Domain.Suppliers;
using MXERP.Domain.TaxRates;

namespace MXERP.Application.Suppliers.Queries;

/// <summary>
/// 「供应商左连接税率」的中间形状
/// <para>EF Core 先把连接结果投影成这个具名类型, 再由 SupplierMappingProfile 摊平成 <see cref="SupplierDto"/>。</para>
/// </summary>
public sealed class SupplierJoinShape
{
    /// <summary>
    /// 供应商
    /// </summary>
    public Supplier Supplier { get; set; } = null!;

    /// <summary>
    /// 税率: 供应商没配税率时为空
    /// </summary>
    public TaxRate? TaxRate { get; set; }
}
