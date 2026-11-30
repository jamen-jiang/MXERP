using MXERP.Application.Common.Contracts;

namespace MXERP.Application.InventoryOrders.Queries;

/// <summary>
/// 盘点单产品项响应: 对应 Java 侧 InventoryOrderItemResponse(extends SkuInfoResponse)
/// </summary>
public sealed class InventoryOrderItemDto : SkuInfoDto
{
    /// <summary>
    /// 盘点单Id
    /// </summary>
    public long InventoryOrderId { get; set; }

}
