using Snow.Excel;

namespace MXERP.Application.Spus.Services;

/// <summary>
/// 产品导入格式(对应 Java 侧 SpuImportFormat)
/// <para>固定列按 ExcelColumn 绑定; 属性列(列名 = 属性 Code)由 ExcelAttributeColumns 按对应范围展开进 <see cref="Attributes"/>。
/// 属性声明顺序即模板列顺序, <see cref="Attributes"/> 的位置就是属性列的插入点。</para>
/// </summary>
public sealed class SpuImportFormat
{
    /// <summary>
    /// 组别
    /// </summary>
    [ExcelColumn("组别")]
    public string? Group { get; set; }

    /// <summary>
    /// 供应商代码
    /// </summary>
    [ExcelColumn("供应商代码", Required = true)]
    public string SupplierCode { get; set; } = string.Empty;

    /// <summary>
    /// 品牌代码
    /// </summary>
    [ExcelColumn("品牌代码")]
    public string? BrandCode { get; set; }

    /// <summary>
    /// 产品代码
    /// </summary>
    [ExcelColumn("产品代码", Required = true)]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 产品名称
    /// </summary>
    [ExcelColumn("产品名称", Required = true)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 产品描述
    /// </summary>
    [ExcelColumn("产品描述")]
    public string? Description { get; set; }

    /// <summary>
    /// 采购价格
    /// </summary>
    [ExcelColumn("采购价格", Required = true)]
    public decimal PurchasePrice { get; set; } = 0m;

    /// <summary>
    /// 币种代码
    /// </summary>
    [ExcelColumn("币种代码", Required = true)]
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 单位代码
    /// </summary>
    [ExcelColumn("单位代码", Required = true)]
    public string UnitCode { get; set; } = string.Empty;

    /// <summary>
    /// 税率代码
    /// </summary>
    [ExcelColumn("税率代码")]
    public string? TaxRateCode { get; set; }

    /// <summary>
    /// 起订量
    /// </summary>
    [ExcelColumn("起订量")]
    public decimal? Moq { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [ExcelColumn("备注")]
    public string? Remark { get; set; }


    /// <summary>
    /// 公司代码(逗号分隔)
    /// </summary>
    [ExcelColumn("公司代码")]
    public string? CompanyCodes { get; set; }

    /// <summary>
    /// 属性字典
    /// </summary>
    [DynamicColumn]
    public Dictionary<string, object?> Attributes { get; } = [];
}
