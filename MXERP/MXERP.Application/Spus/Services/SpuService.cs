using System.Globalization;
using MXERP.Application.Spus.Commands;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using MXERP.Domain.Attributes;
using Attribute = MXERP.Domain.Attributes.Attribute;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;
using Snow.Messaging;

namespace MXERP.Application.Spus.Services;

/// <summary>
/// 产品服务: 导入
/// </summary>
/// <remarks>
/// 对应 Java 侧 SpuService.importFile。Java 的 @Eav 属性列在 C# 侧用
/// 「按属性表 Spu 范围动态取列」的方式等价实现: 表头第 2 行是属性代码。
/// </remarks>
[ScopedService]
public sealed class SpuService
{
    private const int HeaderRowCount = 2;
    private const int FirstDataRowNumber = 3;

    private readonly ICommandBus _commandBus;
    private readonly IExcelAccessor _excelAccessor;
    private readonly IAttributeRepository _attributeRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="excelAccessor">Excel 读写端口</param>
    /// <param name="attributeRepository">属性仓储</param>
    public SpuService(ICommandBus commandBus, IExcelAccessor excelAccessor, IAttributeRepository attributeRepository)
    {
        _commandBus = commandBus;
        _excelAccessor = excelAccessor;
        _attributeRepository = attributeRepository;
    }

    /// <summary>
    /// 导入产品
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="stream">Excel 内容</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ImportFileAsync(string productType, Stream stream, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(productType))
        {
            throw new ApiException("产品类型不能为空!");
        }

        List<Attribute> attributes = Enum.TryParse(productType, ignoreCase: true, out ProductTypeEnum parsedType)
            ? await _attributeRepository.GetListByProductTypeAndScopeAsync(parsedType.ToString(), nameof(AttributeScopeEnum.Spu), cancellationToken)
            : [];

        List<Attribute> orderedAttributes = [.. attributes.OrderBy(x => x.Sort ?? 0).ThenBy(x => x.Code, StringComparer.Ordinal)];

        List<Dictionary<string, object?>> rows = _excelAccessor.ReadRawExcel(stream, HeaderRowCount);

        System.Text.StringBuilder message = new();
        for (int index = 0; index < rows.Count; index++)
        {
            int rowNumber = FirstDataRowNumber + index;
            Dictionary<string, object?> row = rows[index];

            try
            {
                await _commandBus.SendAsync(
                    new ImportSpuCommand(
                        productType,
                        ReadTextOrNull(row, "group"),
                        ReadText(row, "supplierCode"),
                        ReadTextOrNull(row, "brandCode"),
                        ReadText(row, "code"),
                        ReadText(row, "name"),
                        ReadTextOrNull(row, "description"),
                        ReadDecimal(row, "purchasePrice"),
                        ReadText(row, "currencyCode"),
                        ReadText(row, "unitCode"),
                        ReadTextOrNull(row, "taxRateCode"),
                        ReadDecimalOrNull(row, "moq"),
                        ReadTextOrNull(row, "remark"),
                        BuildAttributes(row, orderedAttributes),
                        SplitCompanyCodes(ReadTextOrNull(row, "companyCodes"))),
                    cancellationToken);

                message.Append($"第{rowNumber}行:导入成功!\n");
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                message.Append($"第{rowNumber}行:{exception.Message}\n");
            }
        }

        string result = message.ToString().TrimEnd('\n');
        if (result.Length > 0)
        {
            throw new ApiException(ApiStatus.AppShowTip, result);
        }
    }

    private static SortedDictionary<string, object?>? BuildAttributes(Dictionary<string, object?> row, IReadOnlyList<Attribute> attributes)
    {
        SortedDictionary<string, object?> result = new(StringComparer.Ordinal);
        foreach (Attribute attribute in attributes)
        {
            object? value = ReadValue(row, attribute.Code);
            if (value is null)
            {
                continue;
            }

            result[attribute.Code] = value;
        }

        return result.Count == 0 ? null : result;
    }

    private static List<string>? SplitCompanyCodes(string? companyCodes)
    {
        if (string.IsNullOrWhiteSpace(companyCodes))
        {
            return null;
        }

        List<string> codes = [.. companyCodes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];
        return codes.Count == 0 ? null : codes;
    }

    private static string ReadText(Dictionary<string, object?> row, string key)
    {
        return ReadValue(row, key)?.ToString() ?? string.Empty;
    }

    private static string? ReadTextOrNull(Dictionary<string, object?> row, string key)
    {
        string? text = ReadValue(row, key)?.ToString();
        return string.IsNullOrWhiteSpace(text) ? null : text;
    }

    private static decimal ReadDecimal(Dictionary<string, object?> row, string key)
    {
        return ReadDecimalOrNull(row, key) ?? 0m;
    }

    private static decimal? ReadDecimalOrNull(Dictionary<string, object?> row, string key)
    {
        object? value = ReadValue(row, key);
        if (value is null)
        {
            return null;
        }

        if (value is decimal decimalValue)
        {
            return decimalValue;
        }

        if (value is double doubleValue)
        {
            return (decimal)doubleValue;
        }

        string? text = value.ToString();
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        return decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal parsed) ? parsed : null;
    }

    private static object? ReadValue(Dictionary<string, object?> row, string key)
    {
        if (!row.TryGetValue(key, out object? value) || value is null)
        {
            return null;
        }

        if (value is string text)
        {
            return string.IsNullOrWhiteSpace(text) ? null : text;
        }

        return value;
    }
}
