namespace MXERP.Common.Excel;

/// <summary>
/// 只读工作表快照: 与 Java 侧 SheetSnapshot 对应
/// <para>行列号 1-based; 未记录的单元格 GetCell 返回 null。</para>
/// <para>Cells 为稀疏快照: 仅包含有文本或填充色的单元格。</para>
/// </summary>
public sealed class ExcelSheet
{
    private readonly Dictionary<(int Row, int Column), ExcelCell> _cells;
    private readonly List<ExcelCell> _cellList;

    /// <summary>
    /// 工作表名称
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// 最后一行的 1-based 行号; 空表返回 0
    /// </summary>
    public int LastRowNumber { get; }

    /// <summary>
    /// 最后一列的 1-based 列号; 空表返回 0
    /// </summary>
    public int LastColumnNumber { get; }

    /// <summary>
    /// 工作表内图片: 键为原文件名(含扩展名), 值为二进制
    /// </summary>
    public IReadOnlyDictionary<string, byte[]> Pictures { get; }

    /// <summary>
    /// 稀疏单元格快照列表: 仅包含有文本或填充色的单元格
    /// </summary>
    public IReadOnlyList<ExcelCell> Cells { get; }

    /// <summary>
    /// 构造器: 收齐工作表元数据、单元格快照与图片
    /// </summary>
    /// <param name="name">工作表名称</param>
    /// <param name="lastRowNumber">最后一行 1-based 行号</param>
    /// <param name="lastColumnNumber">最后一列 1-based 列号</param>
    /// <param name="cells">稀疏单元格快照列表</param>
    /// <param name="pictures">工作表图片字典</param>
    public ExcelSheet(string name, int lastRowNumber, int lastColumnNumber, IReadOnlyList<ExcelCell> cells, IReadOnlyDictionary<string, byte[]> pictures)
    {
        Name = name;
        LastRowNumber = lastRowNumber;
        LastColumnNumber = lastColumnNumber;
        Pictures = pictures;

        _cellList = new List<ExcelCell>(cells);
        Cells = _cellList;

        _cells = new Dictionary<(int Row, int Column), ExcelCell>(_cellList.Count);
        foreach (ExcelCell cell in _cellList)
        {
            _cells[(cell.Row, cell.Column)] = cell;
        }
    }

    /// <summary>
    /// 取单元格快照(1-based); 越界或未记录返回 null
    /// </summary>
    /// <param name="row">行号(1-based)</param>
    /// <param name="col">列号(1-based)</param>
    /// <returns>单元格快照</returns>
    public ExcelCell? GetCell(int row, int col)
    {
        if (row < 1 || col < 1 || row > LastRowNumber || col > LastColumnNumber)
        {
            return null;
        }

        return _cells.TryGetValue((row, col), out ExcelCell? cell) ? cell : null;
    }

    /// <summary>
    /// 设置单元格快照(1-based); 值为空且无填充色时移除该单元格
    /// </summary>
    /// <param name="row">行号(1-based)</param>
    /// <param name="col">列号(1-based)</param>
    /// <param name="value">单元格文本</param>
    /// <param name="color">填充色, 大写 #RRGGBB, 默认 null</param>
    public void SetCell(int row, int col, string value, string? color = null)
    {
        if (row < 1 || col < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(row), "行号/列号必须 >= 1");
        }

        if (row > LastRowNumber || col > LastColumnNumber)
        {
            throw new ArgumentOutOfRangeException(nameof(row), "行号/列号超出工作表范围");
        }

        var key = (row, col);
        bool isEmpty = string.IsNullOrEmpty(value) && color is null;

        if (isEmpty)
        {
            if (_cells.TryGetValue(key, out ExcelCell? existing))
            {
                _cells.Remove(key);
                _cellList.Remove(existing);
            }

            return;
        }

        ExcelCell cell = new(row, col, value, color);
        if (_cells.TryGetValue(key, out ExcelCell? existingCell))
        {
            _cellList[_cellList.IndexOf(existingCell)] = cell;
            _cells[key] = cell;
        }
        else
        {
            _cellList.Add(cell);
            _cells[key] = cell;
        }
    }
}
