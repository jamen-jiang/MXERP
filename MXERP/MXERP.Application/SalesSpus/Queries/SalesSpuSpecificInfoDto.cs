using Snow.Excel;

namespace MXERP.Application.SalesSpus.Queries;

/// <summary>
/// 销售产品具体信息响应(用于导出, 按分配项展开): 对应 Java SalesSpuSpecificInfoResponse
/// </summary>
public sealed class SalesSpuSpecificInfoDto
{
    /// <summary>
    /// 销售产品Id
    /// </summary>
    [ExcelColumn(Ignore = true)]
    public long SalesSpuId { get; set; }

    /// <summary>
    /// 产品类型
    /// </summary>
    [ExcelColumn("产品类型")]
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 公司Id
    /// </summary>
    [ExcelColumn(Ignore = true)]
    public long CompanyId { get; set; }

    /// <summary>
    /// 公司代码
    /// </summary>
    [ExcelColumn("公司代码")]
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 公司名称
    /// </summary>
    [ExcelColumn("公司名称")]
    public string CompanyName { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品代码
    /// </summary>
    [ExcelColumn("销售产品代码")]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品名称
    /// </summary>
    [ExcelColumn("销售产品名称")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品描述
    /// </summary>
    [ExcelColumn("销售产品描述")]
    public string? Description { get; set; }

    /// <summary>
    /// 批量订单包装信息
    /// </summary>
    [ExcelColumn("批量订单包装信息")]
    public string? BulkOrderPacketInfo { get; set; }

    /// <summary>
    /// 散镜订单包装信息
    /// </summary>
    [ExcelColumn("散镜订单包装信息")]
    public string? RetailOrderPacketInfo { get; set; }

    /// <summary>
    /// 价格
    /// </summary>
    [ExcelColumn("价格")]
    public decimal? Price { get; set; }

    /// <summary>
    /// 币种代码
    /// </summary>
    [ExcelColumn("币种代码")]
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 属性值
    /// </summary>
    [ExcelColumn(Ignore = true)]
    public SortedDictionary<string, object?>? Attributes { get; set; }

    /// <summary>
    /// 序列
    /// </summary>
    [ExcelColumn("序列")]
    public int? Sequence { get; set; }

    /// <summary>
    /// 产品Id
    /// </summary>
    [ExcelColumn(Ignore = true)]
    public long SpuId { get; set; }

    /// <summary>
    /// 产品代码
    /// </summary>
    [ExcelColumn("产品代码")]
    public string SpuCode { get; set; } = string.Empty;

    /// <summary>
    /// 产品名称
    /// </summary>
    [ExcelColumn("产品名称")]
    public string SpuName { get; set; } = string.Empty;

    /// <summary>
    /// 产品描述
    /// </summary>
    [ExcelColumn("产品描述")]
    public string? SpuDescription { get; set; }

    /// <summary>
    /// 仓库Id
    /// </summary>
    [ExcelColumn(Ignore = true)]
    public long WarehouseId { get; set; }

    /// <summary>
    /// 仓库代码
    /// </summary>
    [ExcelColumn("仓库代码")]
    public string WarehouseCode { get; set; } = string.Empty;

    /// <summary>
    /// 仓库名称
    /// </summary>
    [ExcelColumn("仓库名称")]
    public string WarehouseName { get; set; } = string.Empty;

    /// <summary>
    /// 是否优先订购
    /// </summary>
    [ExcelColumn("是否优先订购")]
    public bool IsPriorityCustomized { get; set; }

    /// <summary>
    /// 工序列表
    /// </summary>
    [ExcelColumn(Ignore = true)]
    public List<SalesSpuWorkStepDto> SalesSpuWorkSteps { get; set; } = [];

    /// <summary>
    /// 工序代码串(逗号分隔): 对应 Java 的方法级 @ExcelColumn
    /// </summary>
    [ExcelColumn("工序代码")]
    public string WorkStepCodes => string.Join(",", SalesSpuWorkSteps.Select(x => x.WorkStepCode));
}
