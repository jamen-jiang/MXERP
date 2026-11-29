namespace MXERP.Common.Excel;

/// <summary>
/// Excel 读写端口: 与 Java 侧 ExcelAccessor 对应, 实现放在基础设施层, 其他层只依赖本接口
/// </summary>
public interface IExcelAccessor
{
    /// <summary>
    /// 读取 Excel 并解析为对象列表
    /// </summary>
    /// <param name="stream">Excel 内容</param>
    /// <param name="headerRowCount">表头行数(模板为 2, 普通导出为 1), 最后一行表头作列名</param>
    /// <typeparam name="T">目标类型</typeparam>
    /// <returns>对象列表</returns>
    List<T> ReadExcel<T>(Stream stream, int headerRowCount)
        where T : new();

    /// <summary>
    /// 读取 Excel 为原始行数据(键为列名)
    /// </summary>
    /// <param name="stream">Excel 内容</param>
    /// <param name="headerRowCount">表头行数, 最后一行表头作列名</param>
    /// <returns>行数据列表</returns>
    List<Dictionary<string, object?>> ReadRawExcel(Stream stream, int headerRowCount = 1);

    /// <summary>
    /// 写出 Excel(单行表头)
    /// </summary>
    /// <param name="data">数据</param>
    /// <typeparam name="T">数据类型</typeparam>
    /// <returns>.xlsx 字节内容</returns>
    byte[] WriteExcel<T>(IReadOnlyList<T> data);

    /// <summary>
    /// 写出导入模板(双行表头: 标题 + 列名, 必填列标红)
    /// </summary>
    /// <typeparam name="T">数据类型</typeparam>
    /// <returns>.xlsx 字节内容</returns>
    byte[] WriteTemplateExcel<T>();
}
