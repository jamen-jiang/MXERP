using System.ComponentModel.DataAnnotations;
using MXERP.Common.Excel;

namespace MXERP.Application.Companies.Services;

/// <summary>
/// 公司导入格式: 与 Java 侧 CompanyImportFormat 字段一致(顺序也一致, 模板列序由它决定)
/// </summary>
public sealed class CompanyImportFormat
{
    /// <summary>
    /// 区域
    /// </summary>
    [ExcelProperty("区域")]
    [Required]
    public string Region { get; set; } = string.Empty;

    /// <summary>
    /// 组别
    /// </summary>
    [ExcelProperty("组别")]
    public string? Group { get; set; }

    /// <summary>
    /// 公司代码
    /// </summary>
    [ExcelProperty("公司代码")]
    [Required]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 公司名称
    /// </summary>
    [ExcelProperty("公司名称")]
    [Required]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 公司简称
    /// </summary>
    [ExcelProperty("公司简称")]
    public string? ShortName { get; set; }

    /// <summary>
    /// 数字代码
    /// </summary>
    [ExcelProperty("数字代码")]
    public string? NumberCode { get; set; }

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
    /// 币种代码
    /// </summary>
    [ExcelProperty("币种代码")]
    [Required]
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 地址
    /// </summary>
    [ExcelProperty("地址")]
    public string? Address { get; set; }

    /// <summary>
    /// 账户地址
    /// </summary>
    [ExcelProperty("账户地址")]
    public string? BillingAddress { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    [ExcelProperty("排序")]
    public int? Sort { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [ExcelProperty("备注")]
    public string? Remark { get; set; }
}
