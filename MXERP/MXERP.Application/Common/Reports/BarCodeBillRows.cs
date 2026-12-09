using System.Diagnostics.CodeAnalysis;

namespace MXERP.Application.Common.Reports;

/// <summary>
/// 条码贴纸模板行: 与 wwwroot/Reports 下各 Bill.frx 的列名逐字一致
/// <para>FastReport 按属性名绑定, 属性名必须与模板 Column 名称完全相同(含全大写 SPH1/Sph)。</para>
/// </summary>

/// <summary>
/// JINS / JINS_174 / TW_JINS 模板行(JinsBill / Jins174Bill / JinsTWBill)
/// </summary>
[SuppressMessage("StyleCop.CSharp.NamingRules", "SA1300", Justification = "模板列名")]
public sealed class JinsBillRow
{
    /// <summary>
    /// 镜种
    /// </summary>
    public string? MirrorSpecies { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    public string? BarCode { get; set; }

    /// <summary>
    /// CT
    /// </summary>
    public string? CT { get; set; }

    /// <summary>
    /// 尺寸
    /// </summary>
    public string? Size { get; set; }

    /// <summary>
    /// SPH1
    /// </summary>
    public string? SPH1 { get; set; }

    /// <summary>
    /// CYL1
    /// </summary>
    public string? CYL1 { get; set; }

    /// <summary>
    /// SPH2
    /// </summary>
    public string? SPH2 { get; set; }

    /// <summary>
    /// CYL2
    /// </summary>
    public string? CYL2 { get; set; }
}

/// <summary>
/// KT / KTASAHIS 模板行(KtBill / KtAsahisBill)
/// </summary>
public sealed class KtBillRow
{
    /// <summary>
    /// 镜种
    /// </summary>
    public string? MirrorSpecies { get; set; }

    /// <summary>
    /// 客户单号
    /// </summary>
    public string? CustomerOrderNumber { get; set; }

    /// <summary>
    /// 眼别
    /// </summary>
    public string? EyeType { get; set; }

    /// <summary>
    /// 球镜
    /// </summary>
    public int Sph { get; set; }

    /// <summary>
    /// 柱镜
    /// </summary>
    public int Cyl { get; set; }

    /// <summary>
    /// 轴位
    /// </summary>
    public int Axis { get; set; }
}

/// <summary>
/// OD / TWOD 模板行(OdBill / OdTWBill)
/// </summary>
public sealed class OdBillRow
{
    /// <summary>
    /// 日期码
    /// </summary>
    public string? DateCode { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    public string? BarCode { get; set; }
}

/// <summary>
/// RODEN_STOCK 模板行(RodenstockBill)
/// </summary>
public sealed class RodenstockBillRow
{
    /// <summary>
    /// BT
    /// </summary>
    public string? BT { get; set; }

    /// <summary>
    /// BW
    /// </summary>
    public string? BW { get; set; }

    /// <summary>
    /// WZ
    /// </summary>
    public string? WZ { get; set; }

    /// <summary>
    /// 镜种
    /// </summary>
    public string? MirrorSpecies { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    public string? BarCode { get; set; }

    /// <summary>
    /// 尺寸
    /// </summary>
    public string? Size { get; set; }

    /// <summary>
    /// SPH1
    /// </summary>
    public string? SPH1 { get; set; }

    /// <summary>
    /// CYL1
    /// </summary>
    public string? CYL1 { get; set; }

    /// <summary>
    /// SPH
    /// </summary>
    public string? SPH { get; set; }

    /// <summary>
    /// CYL
    /// </summary>
    public string? CYL { get; set; }
}

/// <summary>
/// SMD 模板行(SmdBill)
/// </summary>
public sealed class SmdBillRow
{
    /// <summary>
    /// 镜种
    /// </summary>
    public string? MirrorSpecies { get; set; }

    /// <summary>
    /// 客户单号
    /// </summary>
    public string? CustomerOrderNumber { get; set; }

    /// <summary>
    /// 眼别
    /// </summary>
    public string? EyeType { get; set; }

    /// <summary>
    /// 尺寸
    /// </summary>
    public string? Size { get; set; }

    /// <summary>
    /// CT
    /// </summary>
    public string? CT { get; set; }

    /// <summary>
    /// 球镜
    /// </summary>
    public int Sph { get; set; }

    /// <summary>
    /// 柱镜
    /// </summary>
    public int Cyl { get; set; }

    /// <summary>
    /// Add
    /// </summary>
    public int? Add { get; set; }
}

/// <summary>
/// SEA 模板行(SeaBill)
/// </summary>
public sealed class SeaBillRow
{
    /// <summary>
    /// 镜种
    /// </summary>
    public string? MirrorSpecies { get; set; }

    /// <summary>
    /// 客户单号
    /// </summary>
    public string? CustomerOrderNumber { get; set; }

    /// <summary>
    /// 眼别
    /// </summary>
    public string? EyeType { get; set; }

    /// <summary>
    /// 球镜
    /// </summary>
    public int Sph { get; set; }

    /// <summary>
    /// 柱镜
    /// </summary>
    public int Cyl { get; set; }

    /// <summary>
    /// 轴位
    /// </summary>
    public int Axis { get; set; }
}

/// <summary>
/// AS704 模板行(AS704Bill)
/// </summary>
public sealed class As704BillRow
{
    /// <summary>
    /// 镜种
    /// </summary>
    public string? MirrorSpecies { get; set; }

    /// <summary>
    /// 产品描述
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 客户单号
    /// </summary>
    public string? CustomerOrderNumber { get; set; }

    /// <summary>
    /// 眼别
    /// </summary>
    public string? EyeType { get; set; }

    /// <summary>
    /// 球镜
    /// </summary>
    public int Sph { get; set; }

    /// <summary>
    /// 柱镜
    /// </summary>
    public int Cyl { get; set; }

    /// <summary>
    /// 轴位
    /// </summary>
    public int Axis { get; set; }
}

/// <summary>
/// AS214 模板行(As214Bill)
/// </summary>
public sealed class As214BillRow
{
    /// <summary>
    /// 客户单号
    /// </summary>
    public string? CustomerOrderNumber { get; set; }

    /// <summary>
    /// 客户代码
    /// </summary>
    public string? CustomerCode { get; set; }

    /// <summary>
    /// 客户名称
    /// </summary>
    public string? CustomerName { get; set; }

    /// <summary>
    /// 销售产品编号
    /// </summary>
    public string? SalesLensCode { get; set; }

    /// <summary>
    /// 销售产品名称
    /// </summary>
    public string? SalesLensName { get; set; }

    /// <summary>
    /// 条码
    /// </summary>
    public string? BarCode { get; set; }

    /// <summary>
    /// 眼别
    /// </summary>
    public string? EyeType { get; set; }

    /// <summary>
    /// SPH2
    /// </summary>
    public string? Sph2 { get; set; }

    /// <summary>
    /// CYL2
    /// </summary>
    public string? Cyl2 { get; set; }

    /// <summary>
    /// SPH3
    /// </summary>
    public string? Sph3 { get; set; }

    /// <summary>
    /// CYL3
    /// </summary>
    public string? Cyl3 { get; set; }

    /// <summary>
    /// Add
    /// </summary>
    public int? Add { get; set; }

    /// <summary>
    /// 轴位
    /// </summary>
    public int? Axis { get; set; }
}

/// <summary>
/// KH 模板行(KhBill)
/// </summary>
public sealed class KhBillRow
{
    /// <summary>
    /// 镜种
    /// </summary>
    public string? MirrorSpecies { get; set; }

    /// <summary>
    /// 产品描述
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 客户单号
    /// </summary>
    public string? CustomerOrderNumber { get; set; }

    /// <summary>
    /// 眼别
    /// </summary>
    public string? EyeType { get; set; }

    /// <summary>
    /// 球镜
    /// </summary>
    public int Sph { get; set; }

    /// <summary>
    /// 柱镜
    /// </summary>
    public int Cyl { get; set; }

    /// <summary>
    /// 球镜文本
    /// </summary>
    public string? SphText { get; set; }

    /// <summary>
    /// 柱镜文本
    /// </summary>
    public string? CylText { get; set; }

    /// <summary>
    /// 轴位
    /// </summary>
    public int Axis { get; set; }
}
