using MXERP.Domain.Companies;
using MXERP.Domain.Stores;

namespace MXERP.Application.Stores.Queries;

/// <summary>
/// 「门店左连接公司」的中间形状
/// <para>EF Core 先把连接结果投影成这个具名类型, 再由 StoreMappingProfile 摊平成 <see cref="StoreDto"/>。</para>
/// </summary>
public sealed class StoreJoinShape
{
    /// <summary>
    /// 门店
    /// </summary>
    public Store Store { get; set; } = null!;

    /// <summary>
    /// 公司: 公司被删或不存在时为空
    /// </summary>
    public Company? Company { get; set; }
}
