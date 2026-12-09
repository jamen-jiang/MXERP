namespace MXERP.Common.Excel;

/// <summary>
/// 工作表单元格快照
/// </summary>
public sealed class ExcelCell
{
    /// <summary>
    /// 行号(1-based)
    /// </summary>
    public int Row { get; }

    /// <summary>
    /// 列号(1-based)
    /// </summary>
    public int Column { get; }

    /// <summary>
    /// 单元格文本; 空单元格返回空串
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// 填充色, 大写 #RRGGBB; 无填充返回 null
    /// </summary>
    public string? Color { get; }

    /// <summary>
    /// 构造器: 收齐单元格坐标、文本与填充色
    /// </summary>
    /// <param name="row">行号(1-based)</param>
    /// <param name="column">列号(1-based)</param>
    /// <param name="value">单元格文本</param>
    /// <param name="color">填充色</param>
    public ExcelCell(int row, int column, string value, string? color)
    {
        if (row < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(row), "行号必须 >= 1");
        }

        if (column < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(column), "列号必须 >= 1");
        }

        Row = row;
        Column = column;
        Value = value;
        Color = color;
    }
}
