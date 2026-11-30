using MXERP.Domain.Companies;
using MXERP.Domain.Stores;

namespace MXERP.Application.Stores.Queries;

/// <summary>
/// 「门店联系人左连接公司」的中间形状
/// <para>EF Core 先把连接结果投影成这个具名类型, 再由 StoreMappingProfile 摊平成 <see cref="StoreContactDto"/>。</para>
/// </summary>
public sealed class StoreContactJoinShape
{
    /// <summary>
    /// 门店联系人
    /// </summary>
    public StoreContact Contact { get; set; } = null!;

    /// <summary>
    /// 联系人所属公司: 公司被删或不存在时为空
    /// </summary>
    public Company? Company { get; set; }
}
