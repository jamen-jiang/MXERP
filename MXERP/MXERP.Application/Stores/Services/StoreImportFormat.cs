using System.ComponentModel.DataAnnotations;
using MXERP.Common.Excel;

namespace MXERP.Application.Stores.Services;

/// <summary>
/// 门店导入格式: 与 Java 侧 StoreImportFormat 字段一致(顺序也一致, 模板列序由它决定)
/// <para>公司代码在 Java 侧没有 requiredMode, 只有门店代码/门店名称是必填。</para>
/// </summary>
public sealed class StoreImportFormat
{
    /// <summary>
    /// 公司代码
    /// </summary>
    [ExcelProperty("公司代码")]
    public string CompanyCode { get; set; } = string.Empty;

    /// <summary>
    /// 门店代码
    /// </summary>
    [ExcelProperty("门店代码")]
    [Required]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 门店名称
    /// </summary>
    [ExcelProperty("门店名称")]
    [Required]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 门店简称
    /// </summary>
    [ExcelProperty("门店简称")]
    public string? ShortName { get; set; }

    /// <summary>
    /// 门店编号
    /// </summary>
    [ExcelProperty("门店编号")]
    public string? Number { get; set; }

    /// <summary>
    /// 发票抬头
    /// </summary>
    [ExcelProperty("发票抬头")]
    public string? InvoiceTitle { get; set; }

    /// <summary>
    /// 电话号码
    /// </summary>
    [ExcelProperty("电话号码")]
    public string? Telephone { get; set; }

    /// <summary>
    /// 传真
    /// </summary>
    [ExcelProperty("传真")]
    public string? Fax { get; set; }

    /// <summary>
    /// 邮箱
    /// </summary>
    [ExcelProperty("邮箱")]
    public string? Email { get; set; }

    /// <summary>
    /// 区号代码
    /// </summary>
    [ExcelProperty("区号代码")]
    public string? CityCode { get; set; }

    /// <summary>
    /// 区号名称
    /// </summary>
    [ExcelProperty("区号名称")]
    public string? CityName { get; set; }

    /// <summary>
    /// 地区代码
    /// </summary>
    [ExcelProperty("地区代码")]
    public string? AreaCode { get; set; }

    /// <summary>
    /// 邮政编码
    /// </summary>
    [ExcelProperty("邮政编码")]
    public string? PostCode { get; set; }

    /// <summary>
    /// 物流代码
    /// </summary>
    [ExcelProperty("物流代码")]
    public string? LogisticsCode { get; set; }

    /// <summary>
    /// 物流名称
    /// </summary>
    [ExcelProperty("物流名称")]
    public string? LogisticsName { get; set; }

    /// <summary>
    /// 代表人
    /// </summary>
    [ExcelProperty("代表人")]
    public string? Signer { get; set; }

    /// <summary>
    /// 转换代码
    /// </summary>
    [ExcelProperty("转换代码")]
    public string? ConvertCode { get; set; }

    /// <summary>
    /// 门店地址
    /// </summary>
    [ExcelProperty("门店地址")]
    public string? Address { get; set; }

    /// <summary>
    /// 门店账户地址
    /// </summary>
    [ExcelProperty("门店账户地址")]
    public string? BillingAddress { get; set; }
}
