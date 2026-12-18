using MXERP.Application.Common.Dtos;
using Snow.Application.Dtos;

namespace MXERP.Application.StockActionLogs.Queries;

/// <summary>
/// 出入库记录
/// </summary>
/// <remarks>
/// 对应 Java 侧 StockActionLogResponse(继承 SkuInfoResponse 的字段在基类里)。
/// </remarks>
public sealed class StockActionLogDto : SkuInfoDto
{
    /// <summary>
    /// 球镜类型(正散/负散)
    /// </summary>
    public string? DegreesType { get; set; }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 出入库单据类型
    /// </summary>
    public string StockActionOrderType { get; set; } = string.Empty;

    /// <summary>
    /// 出入库单据Id
    /// </summary>
    public long StockActionOrderId { get; set; }

    /// <summary>
    /// 出入库单据编号
    /// </summary>
    public string StockActionOrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// 关联类型(可空)
    /// </summary>
    public string? RelationType { get; set; }

    /// <summary>
    /// 业务类型
    /// </summary>
    public string BusinessType { get; set; } = string.Empty;

    /// <summary>
    /// 门店Id(可空)
    /// </summary>
    public long? StoreId { get; set; }

    /// <summary>
    /// 门店编码
    /// </summary>
    public string StoreCode { get; set; } = string.Empty;

    /// <summary>
    /// 门店名称
    /// </summary>
    public string StoreName { get; set; } = string.Empty;

    /// <summary>
    /// 客户组Id(可空)
    /// </summary>
    public long? CustomerGroupId { get; set; }

    /// <summary>
    /// 客户组编码
    /// </summary>
    public string CustomerGroupCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户组名称
    /// </summary>
    public string CustomerGroupName { get; set; } = string.Empty;

    /// <summary>
    /// 备注(可空)
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 完成人Id(可空)
    /// </summary>
    public long? FinisherId { get; set; }

    /// <summary>
    /// 完成人名称(可空)
    /// </summary>
    public string? Finisher { get; set; }

    /// <summary>
    /// 完成时间(可空)
    /// </summary>
    public DateTime? FinishedTime { get; set; }
}
