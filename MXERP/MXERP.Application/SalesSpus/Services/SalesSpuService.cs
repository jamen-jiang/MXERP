using System.Globalization;
using System.Text;
using MXERP.Application.SalesSpus.Commands;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using MXERP.Domain.Attributes;
using MXERP.Common.Excel;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;
using Snow.Messaging;
using Attribute = MXERP.Domain.Attributes.Attribute;

namespace MXERP.Application.SalesSpus.Services;

/// <summary>
/// 销售产品导入服务(对应 Java SalesSpuService)
/// <para>导入销售产品按 (客户代码, 销售产品代码) 分组: 每组首行取主信息, 组内所有行作为分配项。</para>
/// </summary>
[ScopedService]
public sealed class SalesSpuService
{
    /// <summary>
    /// 表头行数(双行表头)
    /// </summary>
    private const int HeaderRowCount = 2;

    /// <summary>
    /// 首个数据行行号
    /// </summary>
    private const int FirstDataRowNumber = 3;

    private readonly ICommandBus _commandBus;
    private readonly IExcelAccessor _excelAccessor;
    private readonly IAttributeRepository _attributeRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="excelAccessor">Excel 读写访问器</param>
    /// <param name="attributeRepository">属性仓储</param>
    public SalesSpuService(ICommandBus commandBus, IExcelAccessor excelAccessor, IAttributeRepository attributeRepository)
    {
        _commandBus = commandBus;
        _excelAccessor = excelAccessor;
        _attributeRepository = attributeRepository;
    }

    /// <summary>
    /// 导入销售产品
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="stream">Excel 流</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ImportFileAsync(string productType, Stream stream, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(productType))
        {
            throw new ApiException("产品类型不能为空!");
        }

        List<Attribute> orderedAttributes = await GetOrderedAttributesAsync(productType, cancellationToken);
        List<Dictionary<string, object?>> rawRows = _excelAccessor.ReadRawExcel(stream, HeaderRowCount);
        List<Dictionary<string, string?>> rows = [.. rawRows.Select(pair => pair.ToDictionary(x => x.Key, x => x.Value?.ToString(), StringComparer.Ordinal))];

        // 按 (客户代码, 销售产品代码) 分组, 保留首次出现顺序
        List<ImportGroup> groups = [];
        Dictionary<string, ImportGroup> lookup = new(StringComparer.Ordinal);
        for (int index = 0; index < rows.Count; index++)
        {
            Dictionary<string, string?> row = rows[index];
            int rowNumber = FirstDataRowNumber + index;
            string customerCode = ReadText(row, "customerCode");
            string code = ReadText(row, "code");
            string key = customerCode + "\u0001" + code;

            if (!lookup.TryGetValue(key, out ImportGroup? group))
            {
                group = new ImportGroup(row, customerCode, code);
                lookup[key] = group;
                groups.Add(group);
            }

            group.RowNumbers.Add(rowNumber);
            group.AssignItems.Add(new ImportSalesSpuAssignItemPayload
            {
                Sequence = ReadInt(row, "sequence"),
                SpuCode = ReadText(row, "spuCode"),
                WarehouseCode = ReadText(row, "warehouseCode"),
                IsPriorityCustomized = ReadBool(row, "isPriorityCustomized"),
            });
        }

        StringBuilder message = new();
        foreach (ImportGroup group in groups)
        {
            string rowNumbers = string.Join(",", group.RowNumbers.Select(x => x.ToString(CultureInfo.InvariantCulture)));

            ImportSalesSpuCommand command = new(
                productType,
                group.CustomerCode,
                group.Code,
                ReadText(group.Head, "name"),
                ReadTextOrNull(group.Head, "description"),
                ReadTextOrNull(group.Head, "bulkOrderPacketInfo"),
                ReadTextOrNull(group.Head, "retailOrderPacketInfo"),
                BuildAttributes(group.Head, orderedAttributes),
                SplitCodes(ReadTextOrNull(group.Head, "workStepCodes")),
                group.AssignItems);

            try
            {
                await _commandBus.SendAsync(command, cancellationToken);
                message.Append("第").Append(rowNumbers).Append("行:导入成功!").Append('\n');
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                message.Append("第").Append(rowNumbers).Append("行:").Append(exception.Message).Append('\n');
            }
        }

        string result = message.ToString().TrimEnd('\n');
        if (result.Length > 0)
        {
            throw new ApiException(ApiStatus.AppShowTip, result);
        }
    }

    /// <summary>
    /// 导入销售产品价格
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="stream">Excel 流</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task ImportSalesSpuPriceAsync(string productType, Stream stream, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(productType))
        {
            throw new ApiException("产品类型不能为空!");
        }

        List<SalesSpuPriceImportFormat> formats = _excelAccessor.ReadExcel<SalesSpuPriceImportFormat>(stream, HeaderRowCount);

        StringBuilder message = new();
        int rowNumber = FirstDataRowNumber;
        foreach (SalesSpuPriceImportFormat format in formats)
        {
            ModifySalesSpuPriceCommand command = new(productType, format.CustomerCode, format.Code, format.Price);
            try
            {
                await _commandBus.SendAsync(command, cancellationToken);
                message.Append("第").Append(rowNumber).Append("行:导入成功!").Append('\n');
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                message.Append("第").Append(rowNumber).Append("行:").Append(exception.Message).Append('\n');
            }

            rowNumber++;
        }

        string result = message.ToString().TrimEnd('\n');
        if (result.Length > 0)
        {
            throw new ApiException(result);
        }
    }

    private async Task<List<Attribute>> GetOrderedAttributesAsync(string productType, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse(productType, ignoreCase: true, out ProductTypeEnum parsed))
        {
            return [];
        }

        List<Attribute> attributes = await _attributeRepository.GetListByProductTypeAndScopeAsync(
            parsed.ToString(),
            nameof(AttributeScopeEnum.SalesSpu),
            cancellationToken);

        return attributes.OrderBy(x => x.Sort ?? 0).ThenBy(x => x.Code, StringComparer.Ordinal).ToList();
    }

    private static SortedDictionary<string, object?>? BuildAttributes(
        IReadOnlyDictionary<string, string?> row,
        IReadOnlyList<Attribute> orderedAttributes)
    {
        SortedDictionary<string, object?> attributes = new(StringComparer.Ordinal);
        foreach (Attribute attribute in orderedAttributes)
        {
            string? value = ReadTextOrNull(row, attribute.Code);
            if (value is null)
            {
                continue;
            }

            attributes[attribute.Code] = value;
        }

        return attributes.Count == 0 ? null : attributes;
    }

    private static List<string>? SplitCodes(string? codes)
    {
        if (string.IsNullOrWhiteSpace(codes))
        {
            return null;
        }

        List<string> list = [.. codes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];
        return list.Count == 0 ? null : list;
    }

    private static string ReadText(IReadOnlyDictionary<string, string?> row, string key)
    {
        return ReadTextOrNull(row, key) ?? string.Empty;
    }

    private static string? ReadTextOrNull(IReadOnlyDictionary<string, string?> row, string key)
    {
        return row.TryGetValue(key, out string? value) && !string.IsNullOrWhiteSpace(value) ? value.Trim() : null;
    }

    private static int? ReadInt(IReadOnlyDictionary<string, string?> row, string key)
    {
        string? value = ReadTextOrNull(row, key);
        return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result) ? result : null;
    }

    private static bool? ReadBool(IReadOnlyDictionary<string, string?> row, string key)
    {
        string? value = ReadTextOrNull(row, key);
        if (bool.TryParse(value, out bool result))
        {
            return result;
        }

        return value switch
        {
            "1" or "是" or "Y" or "y" => true,
            "0" or "否" or "N" or "n" => false,
            _ => null,
        };
    }

    /// <summary>
    /// 导入分组: 同一 (客户代码, 销售产品代码) 的多行
    /// </summary>
    private sealed class ImportGroup
    {
        public ImportGroup(IReadOnlyDictionary<string, string?> head, string customerCode, string code)
        {
            Head = head;
            CustomerCode = customerCode;
            Code = code;
        }

        public IReadOnlyDictionary<string, string?> Head { get; }

        public string CustomerCode { get; }

        public string Code { get; }

        public List<int> RowNumbers { get; } = [];

        public List<ImportSalesSpuAssignItemPayload> AssignItems { get; } = [];
    }
}
