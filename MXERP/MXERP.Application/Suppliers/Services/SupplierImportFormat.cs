using System.ComponentModel.DataAnnotations;
using MXERP.Common.Excel;

namespace MXERP.Application.Suppliers.Services;

/// <summary>
/// 供应商导入格式: 与 Java 侧 SupplierImportFormat 字段一致(顺序也一致, 模板列序由它决定)
/// <para>只有供应商代码/供应商名称是必填, 其余都可空。</para>
/// </summary>
public sealed class SupplierImportFormat
{
    /// <summary>
    /// 供应商代码
    /// </summary>
    [ExcelProperty("供应商代码")]
    [Required]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// 供应商旧代码
    /// </summary>
    [ExcelProperty("供应商旧代码")]
    public string? OldCode { get; set; }

    /// <summary>
    /// 供应商名称
    /// </summary>
    [ExcelProperty("供应商名称")]
    [Required]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 数字代码
    /// </summary>
    [ExcelProperty("数字代码")]
    public string? Number { get; set; }

    /// <summary>
    /// 供应商简称
    /// </summary>
    [ExcelProperty("供应商简称")]
    public string? ShortName { get; set; }

    /// <summary>
    /// 地址
    /// </summary>
    [ExcelProperty("地址")]
    public string? Address { get; set; }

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
    /// 负责人
    /// </summary>
    [ExcelProperty("负责人")]
    public string? ContactPerson { get; set; }

    /// <summary>
    /// 税率代码
    /// </summary>
    [ExcelProperty("税率代码")]
    public string? TaxRateCode { get; set; }

    /// <summary>
    /// 支付方式
    /// </summary>
    [ExcelProperty("支付方式")]
    public string? PayMode { get; set; }

    /// <summary>
    /// 交货方式
    /// </summary>
    [ExcelProperty("交货方式")]
    public string? DeliveryMode { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    [ExcelProperty("备注")]
    public string? Remark { get; set; }
}
