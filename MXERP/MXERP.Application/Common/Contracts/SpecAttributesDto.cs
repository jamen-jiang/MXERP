using MXERP.Domain.Common.ValueObjects;

namespace MXERP.Application.Common.Contracts;

/// <summary>
/// Sku 关键属性(成品/半成品固定六字段)
/// </summary>
public sealed class SpecAttributesDto
{
    /// <summary>
    /// SPH
    /// </summary>
    public int? Sph { get; set; }

    /// <summary>
    /// CYL
    /// </summary>
    public int? Cyl { get; set; }

    /// <summary>
    /// 眼型
    /// </summary>
    public string? EyeType { get; set; }

    /// <summary>
    /// 直径
    /// </summary>
    public int? Diameter { get; set; }

    /// <summary>
    /// 基弧
    /// </summary>
    public int? Base { get; set; }

    /// <summary>
    /// 加光
    /// </summary>
    public int? Add { get; set; }

    /// <summary>
    /// 由领域值对象转换
    /// </summary>
    /// <param name="value">领域值对象(可空)</param>
    /// <returns>DTO, 入参为空时返回 null</returns>
    public static SpecAttributesDto? From(SpecAttributeVO? value)
    {
        if (value is null)
        {
            return null;
        }

        return new SpecAttributesDto
        {
            Sph = value.Sph,
            Cyl = value.Cyl,
            EyeType = value.EyeType,
            Diameter = value.Diameter,
            Base = value.Base,
            Add = value.Add,
        };
    }

    /// <summary>
    /// 合并到完整属性字典, 空字段跳过
    /// </summary>
    /// <param name="target">目标字典</param>
    public void AppendTo(SortedDictionary<string, object?> target)
    {
        if (Sph is not null)
        {
            target["SPH"] = Sph;
        }

        if (Cyl is not null)
        {
            target["CYL"] = Cyl;
        }

        if (EyeType is not null)
        {
            target["EyeType"] = EyeType;
        }

        if (Diameter is not null)
        {
            target["Diameter"] = Diameter;
        }

        if (Base is not null)
        {
            target["Base"] = Base;
        }

        if (Add is not null)
        {
            target["Add"] = Add;
        }
    }
}
