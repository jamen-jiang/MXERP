namespace MXERP.Application.LeaveStockOrders.Queries;

/// <summary>
/// 分拣数据响应: 对应 Java 侧 SortingDataResponse
/// </summary>
public sealed class SortingDataDto
{
    /// <summary>
    /// 波次号(缺省为空串)
    /// </summary>
    public string WaveCode { get; set; } = string.Empty;

    /// <summary>
    /// 运单号(缺省为空串)
    /// </summary>
    public string ShipmentCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户代码(缺省为空串)
    /// </summary>
    public string CustomerCode { get; set; } = string.Empty;

    /// <summary>
    /// 客户地址(缺省为空串)
    /// </summary>
    public string CustomerAddress { get; set; } = string.Empty;

    /// <summary>
    /// 客户城市代码(缺省为空串)
    /// </summary>
    public string CustomerCityCode { get; set; } = string.Empty;

    /// <summary>
    /// 镜片代码(缺省为空串)
    /// </summary>
    public string LensCode { get; set; } = string.Empty;

    /// <summary>
    /// 镜片名称(缺省为空串)
    /// </summary>
    public string LensName { get; set; } = string.Empty;

    /// <summary>
    /// 总数量
    /// </summary>
    public double TotalQty { get; set; }

    /// <summary>
    /// 是否已发送(可空)
    /// </summary>
    public bool? IsSendOn { get; set; }
}
