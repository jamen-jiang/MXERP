namespace MXERP.Application.Stores.Commands;

/// <summary>
/// 门店联系人载荷: 与 Java 侧 StoreContactPayload 一致
/// <para>注意与公司联系人不同: 门店联系人带 CompanyId(联系人归属的公司)。</para>
/// </summary>
/// <param name="Name">姓名</param>
/// <param name="CompanyId">公司Id</param>
/// <param name="Telephone">电话(可空)</param>
/// <param name="Area">地区(可空)</param>
/// <param name="Address">地址(可空)</param>
public sealed record StoreContactPayload(string Name, long CompanyId, string? Telephone, string? Area, string? Address);
