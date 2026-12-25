using MXERP.Application.Attributes.Queries;
using MXERP.Application.Common.Excel;
using MXERP.Application.SalesSpus.Commands;
using MXERP.Common.Responses;
using MXERP.Domain.Attributes;
using Snow.DependencyInjection;
using Snow.Excel;
using Snow.Exceptions;
using Snow.Messaging;
using Snow.Application.Dtos;

namespace MXERP.Application.SalesSpus.Services;

/// <summary>
/// 销售产品导入服务(对应 Java SalesSpuService)
/// <para>导入销售产品按 (客户代码, 销售产品代码) 分组: 每组首行取主信息, 组内所有行作为分配项。
/// EAV 属性列由 ExcelAttributeColumns 按属性表 SalesSpu 范围展开。</para>
/// </summary>
[ScopedService]
public sealed class SalesSpuService
{
    /// <summary>
    /// 首个数据行行号
    /// </summary>
    private const int FirstDataRowNumber = 2;

    private readonly ICommandBus _commandBus;
    private readonly IExcelReader _excelReader;
    private readonly IAttributeQueryService _attributeQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="commandBus">命令总线</param>
    /// <param name="excelReader">Excel 读写访问器</param>
    /// <param name="attributeQueryService">属性查询服务</param>
    public SalesSpuService(ICommandBus commandBus, IExcelReader excelReader, IAttributeQueryService attributeQueryService)
    {
        _commandBus = commandBus;
        _excelReader = excelReader;
        _attributeQueryService = attributeQueryService;
    }

    /// <summary>
    /// 导入销售产品
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="stream">Excel 流</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task<List<OperationResultDto>> ImportFileAsync(string productType, Stream stream, CancellationToken cancellationToken = default)
    {
        if (productType.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("产品类型不能为空!");
        }

        List<AttributeDto> attributes = await _attributeQueryService.GetListByProductTypeAndEntityTypeAsync(
            productType,
            EntityTypeEnum.SalesSpu,
            cancellationToken);
        List<SalesSpuImportFormat> rows = _excelReader.Read<SalesSpuImportFormat>(stream, attributes.ToExcelColumns());

        // 按 (客户代码, 销售产品代码) 分组, 保留首次出现顺序
        List<ImportGroup> groups = [];
        var lookup = new Dictionary<string, ImportGroup>(StringComparer.Ordinal);
        for (int index = 0; index < rows.Count; index++)
        {
            SalesSpuImportFormat row = rows[index];
            int rowNumber = FirstDataRowNumber + index;
            string customerCode = row.CustomerGroupCode;
            string code = row.Code;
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
                Sequence = ReadInt(row.Sequence),
                SpuCode = row.SpuCode,
                WarehouseCode = row.WarehouseCode,
                IsPriorityCustomized = ReadBool(row.IsPriorityCustomized),
            });
        }

        List<OperationResultDto> results = [];
        foreach (ImportGroup group in groups)
        {
            string rowNumbers = string.Join(",", group.RowNumbers.Select(x => x.ToString()));

            var command = new ImportSalesSpuCommand(
                productType,
                group.CustomerCode,
                group.Code,
                Text(group.Head.Name) ?? string.Empty,
                Text(group.Head.Description),
                Text(group.Head.BulkOrderPacketInfo),
                Text(group.Head.RetailOrderPacketInfo),
                ToSortedAttributes(group.Head.Attributes),
                SplitCodes(group.Head.WorkStepCodes),
                group.AssignItems);

            try
            {
                await _commandBus.SendAsync(command, cancellationToken);
                results.Add(OperationResultDto.Success("第" + rowNumbers + "行:导入成功!"));
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                results.Add(OperationResultDto.Failure("第" + rowNumbers + "行:" + exception.Message));
            }
        }

        return results;
    }

    /// <summary>
    /// 导入销售产品价格
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="stream">Excel 流</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task<List<OperationResultDto>> ImportSalesSpuPriceAsync(string productType, Stream stream, CancellationToken cancellationToken = default)
    {
        if (productType.IsNullOrWhiteSpace())
        {
            throw new UserFriendlyException("产品类型不能为空!");
        }

        List<SalesSpuPriceImportFormat> formats = _excelReader.Read<SalesSpuPriceImportFormat>(stream);

        List<OperationResultDto> results = [];
        int rowNumber = FirstDataRowNumber;
        foreach (SalesSpuPriceImportFormat format in formats)
        {
            var command = new ModifySalesSpuPriceCommand(productType, format.CustomerGroupCode, format.Code, format.Price);
            try
            {
                await _commandBus.SendAsync(command, cancellationToken);
                results.Add(OperationResultDto.Success("第" + rowNumber + "行:导入成功!"));
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                results.Add(OperationResultDto.Failure("第" + rowNumber + "行:" + exception.Message));
            }

            rowNumber++;
        }

        return results;
    }

    private static SortedDictionary<string, object?>? ToSortedAttributes(Dictionary<string, object?> attributes)
    {
        return attributes.Count == 0 ? null : new SortedDictionary<string, object?>(attributes, StringComparer.Ordinal);
    }

    private static List<string>? SplitCodes(string? codes)
    {
        if (codes.IsNullOrWhiteSpace())
        {
            return null;
        }

        List<string> list = [.. codes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)];
        return list.Count == 0 ? null : list;
    }

    private static string? Text(string? value)
    {
        return value.IsNullOrWhiteSpace() ? null : value.Trim();
    }

    private static int? ReadInt(string? value)
    {
        return int.TryParse(Text(value), out int result) ? result : null;
    }

    private static bool? ReadBool(string? value)
    {
        string? text = Text(value);
        if (bool.TryParse(text, out bool result))
        {
            return result;
        }

        return text switch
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
        public ImportGroup(SalesSpuImportFormat head, string customerCode, string code)
        {
            Head = head;
            CustomerCode = customerCode;
            Code = code;
        }

        /// <summary>
        /// 表头
        /// </summary>
        public SalesSpuImportFormat Head { get; }

        /// <summary>
        /// 客户代码
        /// </summary>
        public string CustomerCode { get; }

        /// <summary>
        /// 销售产品代码
        /// </summary>
        public string Code { get; }

        /// <summary>
        /// 行号列表
        /// </summary>
        public List<int> RowNumbers { get; } = [];

        /// <summary>
        /// 分配项列表
        /// </summary>
        public List<ImportSalesSpuAssignItemPayload> AssignItems { get; } = [];
    }
}
