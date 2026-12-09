using Snow.Application.Dtos;

namespace MXERP.Application.PackingSlips.Queries;

/// <summary>
/// 装箱单分页/导出查询条件: 对应 Java 侧 PackingSlipRequest
/// </summary>
public class PackingSlipQueryRequest : PagedResultRequestDto
{
    /// <summary>
    /// 订单号(模糊)
    /// </summary>
    public string? OrderNumber { get; set; }

    /// <summary>
    /// 客户单号(模糊)
    /// </summary>
    public string? CustomerOrderNumber { get; set; }

    /// <summary>
    /// 门店Id
    /// </summary>
    public long? StoreId { get; set; }

    /// <summary>
    /// 门店城市代码(模糊)
    /// </summary>
    public string? StoreCityCode { get; set; }

    /// <summary>
    /// 销售镜种代码R(模糊)
    /// </summary>
    public string? SalesLensCodeR { get; set; }

    /// <summary>
    /// 销售镜种代码L(模糊)
    /// </summary>
    public string? SalesLensCodeL { get; set; }

    /// <summary>
    /// 创建开始时间
    /// </summary>
    public DateTime? CreationTimeStart { get; set; }

    /// <summary>
    /// 创建结束时间
    /// </summary>
    public DateTime? CreationTimeEnd { get; set; }

    /// <summary>
    /// 唯一值列表(导出用)
    /// </summary>
    public List<long>? UniqueValues { get; set; }
}
