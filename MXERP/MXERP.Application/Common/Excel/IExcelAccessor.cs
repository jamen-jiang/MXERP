using MXERP.Domain.Attributes;

namespace MXERP.Application.Common.Excel;

/// <summary>
/// Excel 读写端口: 与 Java 侧 ExcelAccessor 对应, 实现放在基础设施层, 其他层只依赖本接口
/// <para>模板与导入文件都是单行表头: 表头取 <see cref="MXERP.Common.Excel.ExcelPropertyAttribute.Name"/>(为空回退属性名),
/// 导入按表头名称绑定到属性。</para>
/// </summary>
public interface IExcelAccessor
{
    /// <summary>
    /// 读取 Excel 并解析为对象列表
    /// </summary>
    /// <param name="stream">Excel 内容</param>
    /// <typeparam name="T">目标类型</typeparam>
    /// <returns>对象列表</returns>
    List<T> ReadExcel<T>(Stream stream)
        where T : new();

    /// <summary>
    /// 读取 Excel 并展开 EAV 属性列
    /// <para>固定列按 ExcelPropertyAttribute 的表头名称绑定; 属性列(表头 = 属性表的 Name, 为空回退 Code)按
    /// 「产品类型 + 属性范围」查属性表后写进 <see cref="IExcelAttributeRow.Attributes"/>。</para>
    /// </summary>
    /// <param name="stream">Excel 内容</param>
    /// <param name="productType">产品类型(对应属性表的 ProductType), 为空或无法识别时不展开属性列</param>
    /// <param name="scope">属性范围(Sku/Spu/SalesSku/SalesSpu)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <typeparam name="T">实现 <see cref="IExcelAttributeRow"/> 的行类型</typeparam>
    /// <returns>对象列表</returns>
    Task<List<T>> ReadExcelAsync<T>(Stream stream, string? productType, AttributeScopeEnum scope, CancellationToken cancellationToken = default)
        where T : class, IExcelAttributeRow, new();

    /// <summary>
    /// 读取 Excel 为原始行数据(键为表头名称)
    /// </summary>
    /// <param name="stream">Excel 内容</param>
    /// <returns>行数据列表</returns>
    List<Dictionary<string, object?>> ReadRawExcel(Stream stream);

    /// <summary>
    /// 写出 Excel(单行表头)
    /// </summary>
    /// <param name="data">数据</param>
    /// <typeparam name="T">数据类型</typeparam>
    /// <returns>.xlsx 字节内容</returns>
    byte[] WriteExcel<T>(IReadOnlyList<T> data);

    /// <summary>
    /// 写出导入模板(单行表头, 必填列标红)
    /// </summary>
    /// <typeparam name="T">数据类型</typeparam>
    /// <returns>.xlsx 字节内容</returns>
    byte[] WriteTemplateExcel<T>();

    /// <summary>
    /// 写出导入模板并按产品类型展开 EAV 属性列(单行表头, 必填列标红)
    /// <para>固定列按 ExcelPropertyAttribute 的声明顺序收集; 实现 <see cref="IExcelAttributeRow"/> 的行类型会在
    /// <see cref="IExcelAttributeRow.Attributes"/> 属性的位置插入属性列(按属性表 Sort, Code 排序)。</para>
    /// </summary>
    /// <param name="productType">产品类型(对应属性表的 ProductType), 为空或无法识别时只输出固定列</param>
    /// <param name="scope">属性范围(Sku/Spu/SalesSku/SalesSpu)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <typeparam name="T">行类型</typeparam>
    /// <returns>.xlsx 字节内容</returns>
    Task<byte[]> WriteTemplateExcelAsync<T>(string? productType, AttributeScopeEnum scope, CancellationToken cancellationToken = default)
        where T : class;
}
