namespace MXERP.Common.Excel;

/// <summary>
/// 只读工作表快照: 与 Java 侧 SheetSnapshot 对应
/// <para>行列号 1-based; 空单元格返回空串, 永不返回 null。</para>
/// </summary>
public interface IExcelSheetSnapshot
{
    /// <summary>
    /// 工作表名称
    /// </summary>
    string Name { get; }

    /// <summary>
    /// 最后一行的 1-based 行号; 空表返回 0
    /// </summary>
    int LastRowNumber { get; }

    /// <summary>
    /// 最后一列的 1-based 列号; 空表返回 0
    /// </summary>
    int LastColumnNumber { get; }

    /// <summary>
    /// 取单元格文本(1-based); 空单元格返回空串
    /// </summary>
    /// <param name="row">行号(1-based)</param>
    /// <param name="col">列号(1-based)</param>
    /// <returns>单元格文本</returns>
    string Cell(int row, int col);

    /// <summary>
    /// 取单元格填充色, 大写 #RRGGBB; 无填充返回 null
    /// </summary>
    /// <param name="row">行号(1-based)</param>
    /// <param name="col">列号(1-based)</param>
    /// <returns>填充色</returns>
    string? FillColorHex(int row, int col);

    /// <summary>
    /// 工作表内图片: 键为原文件名(含扩展名), 值为二进制
    /// </summary>
    IReadOnlyDictionary<string, byte[]> Pictures { get; }
}

/// <summary>
/// Excel 工作表快照读取端口: 与 Java 侧 ExcelAccessor.read 对应
/// <para>面向报表式布局的固定坐标取数, 区别于规整表的导入导出。</para>
/// </summary>
public interface IExcelSheetReader
{
    /// <summary>
    /// 读取 Excel 全部工作表快照
    /// </summary>
    /// <param name="buffer">Excel 字节内容</param>
    /// <returns>工作表快照列表</returns>
    List<IExcelSheetSnapshot> Read(byte[] buffer);
}
