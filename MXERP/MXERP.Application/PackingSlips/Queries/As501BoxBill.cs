namespace MXERP.Application.PackingSlips.Queries;

/// <summary>
/// AS501 盒子贴纸(对应 Java As501BoxBill)
/// </summary>
public sealed class As501BoxBill
{
    /// <summary>
    /// 二维码(日期码 + 原二维码)
    /// </summary>
    public string QrCode { get; set; } = string.Empty;

    /// <summary>
    /// 门店Id
    /// </summary>
    public long? StoreId { get; set; }

    /// <summary>
    /// 门店代码
    /// </summary>
    public string StoreCode { get; set; } = string.Empty;

    /// <summary>
    /// 门店名称
    /// </summary>
    public string StoreName { get; set; } = string.Empty;

    /// <summary>
    /// 门店地区
    /// </summary>
    public string? StoreAreaCode { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime? CreationTime { get; set; }

    /// <summary>
    /// 最后修改时间
    /// </summary>
    public DateTime? LastModificationTime { get; set; }
}
