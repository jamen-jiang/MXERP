namespace MXERP.Common.Excel;

/// <summary>
/// 只读工作簿快照
/// </summary>
public sealed class ExcelWorkbook
{
    /// <summary>
    /// 工作簿名称
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// 是否隐藏
    /// </summary>
    public bool IsHidden { get; }

    /// <summary>
    /// 工作表快照列表
    /// </summary>
    public List<ExcelSheet> Sheets { get; }

    /// <summary>
    /// 构造器: 收齐工作簿元数据与工作表快照列表
    /// </summary>
    /// <param name="name">工作簿名称</param>
    /// <param name="isHidden">是否隐藏</param>
    /// <param name="sheets">工作表快照列表</param>
    public ExcelWorkbook(string name, bool isHidden, List<ExcelSheet> sheets)
    {
        Name = name;
        IsHidden = isHidden;
        Sheets = sheets;
    }
}
