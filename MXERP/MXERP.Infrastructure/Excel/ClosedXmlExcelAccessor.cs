using System.Reflection;
using MXERP.Application.Common.Excel;
using MXERP.Domain.Attributes;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;
using Snow.Excel;
using Snow.Exceptions;
using Attribute = MXERP.Domain.Attributes.Attribute;

namespace MXERP.Infrastructure.Excel;

/// <summary>
/// Excel 读写端口的实现: 列模型与文件格式全部委托给 Snow.Excel, 本类只负责两件 MXERP 自己的事
/// <para>1. 把 EAV 属性表(产品类型 + 范围)翻译成 <see cref="ExcelColumnDefinition"/>, 让 Snow 读写动态列;</para>
/// <para>2. 把 Snow 的 <see cref="ExcelValidationException"/> 转成 <see cref="UserFriendlyException"/>,
/// 否则全局异常中间件会把它当成 500 并把错误明细吞掉。</para>
/// </summary>
[ScopedService]
public sealed class ClosedXmlExcelAccessor : IExcelAccessor
{
    private readonly IAttributeRepository _attributeRepository;
    private readonly IExcelReader _excelReader;
    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="attributeRepository">属性仓储</param>
    /// <param name="excelReader">Snow Excel 读取器</param>
    /// <param name="excelWriter">Snow Excel 写入器</param>
    public ClosedXmlExcelAccessor(
        IAttributeRepository attributeRepository,
        IExcelReader excelReader,
        IExcelWriter excelWriter)
    {
        _attributeRepository = attributeRepository;
        _excelReader = excelReader;
        _excelWriter = excelWriter;
    }

    /// <inheritdoc />
    public List<T> ReadExcel<T>(Stream stream)
        where T : new()
    {
        try
        {
            return _excelReader.Read<T>(stream);
        }
        catch (ExcelValidationException exception)
        {
            throw new UserFriendlyException(exception.Message);
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"解析 Excel 失败: {exception.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<List<T>> ReadExcelAsync<T>(
        Stream stream,
        string? productType,
        AttributeScopeEnum scope,
        CancellationToken cancellationToken = default)
        where T : class, IExcelAttributeRow, new()
    {
        List<Attribute> attributes = await GetAttributesAsync(productType, scope, cancellationToken);

        try
        {
            return SupportsDynamicColumn<T>()
                ? _excelReader.Read<T>(stream, BuildColumnDefinitions(attributes, required: false))
                : _excelReader.Read<T>(stream);
        }
        catch (ExcelValidationException exception)
        {
            throw new UserFriendlyException(exception.Message);
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"解析 Excel 失败: {exception.Message}");
        }
    }

    /// <inheritdoc />
    public List<Dictionary<string, object?>> ReadRawExcel(Stream stream)
    {
        try
        {
            return _excelReader.ReadRows(stream);
        }
        catch (ExcelValidationException exception)
        {
            throw new UserFriendlyException(exception.Message);
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"解析 Excel 失败: {exception.Message}");
        }
    }

    /// <inheritdoc />
    public byte[] WriteExcel<T>(IReadOnlyList<T> data)
    {
        return _excelWriter.Write(data);
    }

    /// <inheritdoc />
    public byte[] WriteTemplateExcel<T>()
    {
        return _excelWriter.Write<T>();
    }

    /// <inheritdoc />
    public async Task<byte[]> WriteTemplateExcelAsync<T>(
        string? productType,
        AttributeScopeEnum scope,
        CancellationToken cancellationToken = default)
        where T : class
    {
        if (!typeof(IExcelAttributeRow).IsAssignableFrom(typeof(T)) || !SupportsDynamicColumn<T>())
        {
            return _excelWriter.Write<T>();
        }

        List<Attribute> attributes = await GetAttributesAsync(productType, scope, cancellationToken);
        return _excelWriter.WriteTemplate<T>(BuildColumnDefinitions(attributes, required: true));
    }

    /// <summary>
    /// 按「产品类型 + 范围」查属性表; 产品类型为空或无法识别时返回空列表
    /// </summary>
    private async Task<List<Attribute>> GetAttributesAsync(
        string? productType,
        AttributeScopeEnum scope,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(productType)
            || !Enum.TryParse(productType, ignoreCase: true, out ProductTypeEnum parsedType))
        {
            return [];
        }

        List<Attribute> attributes = await _attributeRepository.GetListByProductTypeAndScopeAsync(
            parsedType.ToString(),
            scope.ToString(),
            cancellationToken);

        // 与 Java 侧一致: 先按 Sort 升序(空值视为 0), 再按 Code 序数比较
        return [.. attributes
            .OrderBy(attribute => attribute.Sort ?? 0)
            .ThenBy(attribute => attribute.Code, StringComparer.Ordinal)];
    }

    /// <summary>
    /// 把属性表翻译成 Snow 的动态列定义: 键 = 属性代码, 表头 = 属性名称(为空回退代码)
    /// </summary>
    /// <param name="attributes">属性表(已排序)</param>
    /// <param name="required">
    /// 是否把「必填」带给 Snow: 只有生成模板时为 true(表头标红)。
    /// 导入时固定为 false —— 旧实现缺列/空值只是不写进 Attributes, 由业务侧给出自己的提示, 不在这里抛校验异常。
    /// </param>
    private static List<ExcelColumnDefinition> BuildColumnDefinitions(List<Attribute> attributes, bool required)
    {
        List<ExcelColumnDefinition> columns = new(attributes.Count);
        foreach (Attribute attribute in attributes)
        {
            string header = string.IsNullOrWhiteSpace(attribute.Name) ? attribute.Code : attribute.Name;
            columns.Add(new ExcelColumnDefinition(attribute.Code, header, Required: required && attribute.IsRequired));
        }

        return columns;
    }

    /// <summary>
    /// 判断行类型是否声明了动态列承载属性(带 [DynamicColumn] 的字典属性)
    /// </summary>
    private static bool SupportsDynamicColumn<T>()
    {
        return typeof(T)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Any(property => property.IsDefined(typeof(DynamicColumnAttribute), inherit: true));
    }
}
