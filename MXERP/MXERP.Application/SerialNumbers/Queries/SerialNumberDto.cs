using Snow.Application.Dtos;

namespace MXERP.Application.SerialNumbers.Queries;

/// <summary>
/// 流水号响应: 与 Java 侧 SerialNumberResponse 字段一致
/// <para>继承 <see cref="AuditedEntityDto"/>: 主键与创建/更新审计字段由基类提供。</para>
/// <para>Java 的 <c>getNextSerialNumber()</c> 是只读计算属性, 这里同样用只读属性暴露,
/// 不参与数据库投影(查询服务不设置它, 只按实体字段算出下一个号码)。</para>
/// </summary>
public sealed class SerialNumberDto : AuditedEntityDto
{
    /// <summary>
    /// 类型
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// 号码
    /// </summary>
    public int Number { get; set; }

    /// <summary>
    /// 前缀
    /// </summary>
    public string Prefix { get; set; } = string.Empty;

    /// <summary>
    /// 年
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// 月
    /// </summary>
    public int Month { get; set; }

    /// <summary>
    /// 日
    /// </summary>
    public int Day { get; set; }

    /// <summary>
    /// 时间格式(可空)
    /// </summary>
    public string? DateFormat { get; set; }

    /// <summary>
    /// 补充数量
    /// </summary>
    public int Pad { get; set; }

    /// <summary>
    /// 补充符号
    /// </summary>
    public string PadSymbol { get; set; } = string.Empty;

    /// <summary>
    /// 是否分割
    /// </summary>
    public bool IsSplit { get; set; }

    /// <summary>
    /// 分割符号
    /// </summary>
    public string SplitSymbol { get; set; } = string.Empty;

    /// <summary>
    /// 规则(可空)
    /// </summary>
    public string? Rule { get; set; }

    /// <summary>
    /// 下一个流水号(对应 Java 的 getNextSerialNumber(), 只读计算, 不落库)
    /// <para>按当前年月日与 <see cref="Rule"/> 判断是否重置号码, 再按 <see cref="Pad"/> 与
    /// <see cref="PadSymbol"/> 左补位; 与领域聚合 <c>GetNextNumber()</c> 的拼接规则一致。</para>
    /// </summary>
    public string NextSerialNumber
    {
        get
        {
            DateTime now = DateTime.Now;

            int number = Number;

            if (Year != now.Year && nameof(MXERP.Domain.Common.Enums.DateTypeEnum.Year) == Rule)
            {
                number = 1;
            }

            if (Month != now.Month && nameof(MXERP.Domain.Common.Enums.DateTypeEnum.Month) == Rule)
            {
                number = 1;
            }

            if (Day != now.Day && nameof(MXERP.Domain.Common.Enums.DateTypeEnum.Day) == Rule)
            {
                number = 1;
            }

            string split = IsSplit ? "-" : string.Empty;

            string datePart = string.IsNullOrWhiteSpace(DateFormat)
                ? string.Empty
                : now.ToString(DateFormat) + split;

            char padChar = PadSymbol.Length > 0 ? PadSymbol[0] : '0';

            return Prefix + split + datePart + number.ToString().PadLeft(Pad, padChar);
        }
    }
}

