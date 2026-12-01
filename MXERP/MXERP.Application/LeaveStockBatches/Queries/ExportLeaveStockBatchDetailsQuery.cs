using System.Globalization;
using ClosedXML.Excel;
using MXERP.Application.Common.Contracts;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using MXERP.Domain.Common.Enums;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockBatches.Queries;

/// <summary>
/// 导出出库批次明细列表: 对齐 Java 侧 ExportLeaveStockBatchDetailsQueryHandler
/// </summary>
/// <remarks>单文件 xlsx: 总表 + 明细总数 + 逐 (产品, 仓库) 分 sheet。</remarks>
public sealed class ExportLeaveStockBatchDetailsQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">出库批次Id列表</param>
    /// <param name="qtyType">数量类型(可空, 默认 Qty)</param>
    public ExportLeaveStockBatchDetailsQuery(List<long> ids, string? qtyType)
    {
        Ids = ids ?? [];
        QtyType = qtyType;
    }

    /// <summary>出库批次Id列表</summary>
    public List<long> Ids { get; private set; }

    /// <summary>数量类型(可空)</summary>
    public string? QtyType { get; private set; }
}

/// <summary>
/// 导出出库批次明细列表处理器
/// </summary>
public sealed class ExportLeaveStockBatchDetailsQueryHandler : IQueryHandler<ExportLeaveStockBatchDetailsQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const string FontName = "Calibri";
    private const int MaxSheetNameLength = 30;

    private static readonly string[] SummaryHeaders =
    [
        "客人单号", "销售产品", "客人产品", "仓库产品", "扣账时间", "近视", "老花", "总数",
    ];

    private readonly ILeaveStockBatchQueryService _queryService;
    private readonly ISkuInfoService _skuInfoService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出库批次查询服务</param>
    /// <param name="skuInfoService">Sku信息服务</param>
    public ExportLeaveStockBatchDetailsQueryHandler(ILeaveStockBatchQueryService queryService, ISkuInfoService skuInfoService)
    {
        _queryService = queryService;
        _skuInfoService = skuInfoService;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportLeaveStockBatchDetailsQuery query, CancellationToken cancellationToken)
    {
        QtyTypeEnum qtyType = ResolveQtyType(query.QtyType);
        try
        {
            List<LeaveStockBatchDto> list = await _queryService.GetListByIdsAsync(query.Ids, cancellationToken);

            using XLWorkbook workbook = new();
            ExcelUtils.ApplyCalibriFont(workbook);

            // 1. 总表
            WriteSummarySheet(workbook, list, qtyType);

            // 2. 明细总数
            List<SkuInfoDto> allSkuInfos = list.SelectMany(x => x.SkuInfos).Cast<SkuInfoDto>().ToList();
            long[] spuIds = allSkuInfos.Select(x => x.SpuId ?? 0L).Where(x => x > 0).Distinct().ToArray();
            if (spuIds.Length > 0)
            {
                await _skuInfoService.GenerateSpuEndProductSheetsAsync(workbook, allSkuInfos, "明细总数", spuIds, isZeroGenerate: false, qtyType, cancellationToken);
            }

            // 3. 按 (产品, 仓库) 分 sheet
            HashSet<string> usedBaseNames = [];
            foreach (LeaveStockBatchDto batch in list)
            {
                List<SpuWarehouseKey> keys = batch.SkuInfos
                    .Select(x => new SpuWarehouseKey(x.SpuId, x.WarehouseId, x.SpuCode, x.WarehouseCode))
                    .Distinct()
                    .ToList();
                foreach (SpuWarehouseKey key in keys)
                {
                    List<SkuInfoDto> items = batch.SkuInfos
                        .Where(x => x.SpuId == key.SpuId && x.WarehouseId == key.WarehouseId)
                        .Cast<SkuInfoDto>()
                        .ToList();

                    string rawName = SanitizeSheetName(batch.RelationCustomerOrderNumber) + "(" + Nvl(key.SpuCode) + ")(" + Nvl(key.WarehouseCode) + ")";
                    string sheetName = UniqueSheetName(rawName, usedBaseNames, MaxSheetNameLength);
                    List<IXLWorksheet> sheets = await _skuInfoService.GenerateEndProductSheetsAsync(workbook, items, null, key.SpuId, sheetName, isZeroGenerate: false, qtyType, cancellationToken);
                    foreach (IXLWorksheet sheet in sheets)
                    {
                        sheet.Cell(1, 1).Value = "客人单号:";
                        sheet.Cell(1, 2).Value = Nvl(batch.RelationCustomerOrderNumber);
                        sheet.Cell(1, 4).Value = "销售产品:";
                        sheet.Cell(1, 5).Value = Nvl(batch.SalesSpuCode);
                        sheet.Cell(1, 7).Value = "仓库产品:";
                        sheet.Cell(1, 8).Value = Nvl(key.SpuCode);
                        sheet.Cell(1, 10).Value = "客人产品:";
                        sheet.Cell(1, 11).Value = Nvl(batch.CustomerSpuCode);
                        sheet.Cell(1, 13).Value = "扣账时间:";
                        sheet.Cell(1, 14).Value = batch.FinishedOn?.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) ?? string.Empty;
                        ExcelUtils.AutoSetBorder(sheet);
                    }
                }
            }

            byte[] buffer = ExcelUtils.ToBytes(workbook);
            string fileName = "出库批次明细列表" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".xlsx";
            return new FileDto(fileName, buffer, ExcelContentType.Xlsx);
        }
        catch (Exception exception) when (exception is not ApiException)
        {
            throw new ApiException($"导出出库批次明细失败: {exception.Message}");
        }
    }

    /// <summary>
    /// 写总表
    /// </summary>
    /// <param name="workbook">工作簿</param>
    /// <param name="list">出库批次列表</param>
    /// <param name="qtyType">数量类型</param>
    private static void WriteSummarySheet(XLWorkbook workbook, List<LeaveStockBatchDto> list, QtyTypeEnum qtyType)
    {
        IXLWorksheet sheet = workbook.Worksheets.Add("总表");
        for (int i = 0; i < SummaryHeaders.Length; i++)
        {
            IXLCell cell = sheet.Cell(1, i + 1);
            cell.Value = SummaryHeaders[i];
            cell.Style.Font.Bold = true;
            cell.Style.Font.FontName = FontName;
        }

        int rowIndex = 2;
        foreach (LeaveStockBatchDto batch in list)
        {
            string warehouseProducts = string.Join(" , ", batch.SkuInfos
                .Select(x => x.SpuCode)
                .Where(x => !string.IsNullOrEmpty(x))
                .Distinct());
            double near = batch.SkuInfos.Where(x => ToInt(GetAttribute(x.SkuAttributes, "SPH")) <= 0).Sum(x => PickQty(x, qtyType));
            double presbyopia = batch.SkuInfos.Where(x => ToInt(GetAttribute(x.SkuAttributes, "SPH")) > 0).Sum(x => PickQty(x, qtyType));

            sheet.Cell(rowIndex, 1).Value = Nvl(batch.RelationCustomerOrderNumber);
            sheet.Cell(rowIndex, 2).Value = Nvl(batch.SalesSpuCode);
            sheet.Cell(rowIndex, 3).Value = Nvl(batch.CustomerSpuCode);
            sheet.Cell(rowIndex, 4).Value = warehouseProducts;
            sheet.Cell(rowIndex, 5).Value = batch.FinishedOn?.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) ?? string.Empty;
            sheet.Cell(rowIndex, 6).Value = near;
            sheet.Cell(rowIndex, 7).Value = presbyopia;
            sheet.Cell(rowIndex, 8).Value = near + presbyopia;
            rowIndex++;
        }

        ExcelUtils.AutoSetWidth(sheet);
    }

    /// <summary>
    /// 取数量类型
    /// </summary>
    /// <param name="qtyType">数量类型文本</param>
    /// <returns>数量类型</returns>
    private static QtyTypeEnum ResolveQtyType(string? qtyType)
    {
        if (!string.IsNullOrWhiteSpace(qtyType) && Enum.TryParse(qtyType, ignoreCase: true, out QtyTypeEnum parsed))
        {
            return parsed;
        }

        return QtyTypeEnum.Qty;
    }

    /// <summary>
    /// 按数量类型取数量
    /// </summary>
    /// <param name="skuInfo">产品明细</param>
    /// <param name="qtyType">数量类型</param>
    /// <returns>数量</returns>
    private static double PickQty(SkuInfoDto skuInfo, QtyTypeEnum qtyType)
    {
        return qtyType == QtyTypeEnum.LeaveStockQty ? skuInfo.LeaveStockQty ?? 0 : skuInfo.Qty;
    }

    /// <summary>
    /// 读取属性
    /// </summary>
    /// <param name="attributes">属性字典</param>
    /// <param name="key">键</param>
    /// <returns>属性值</returns>
    private static object? GetAttribute(SortedDictionary<string, object?>? attributes, string key)
    {
        if (attributes is null)
        {
            return null;
        }

        if (attributes.TryGetValue(key, out object? value))
        {
            return value;
        }

        // JSON 落库时键名可能被转成 camelCase(SPH -> sph), 这里按忽略大小写再兜一次
        foreach (KeyValuePair<string, object?> pair in attributes)
        {
            if (string.Equals(pair.Key, key, StringComparison.OrdinalIgnoreCase))
            {
                return pair.Value;
            }
        }

        return null;
    }

    /// <summary>
    /// 转整数
    /// </summary>
    /// <param name="value">值</param>
    /// <returns>整数</returns>
    private static int ToInt(object? value)
    {
        if (value is null)
        {
            return 0;
        }

        if (value is int intValue)
        {
            return intValue;
        }

        return int.TryParse(value.ToString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed) ? parsed : 0;
    }

    /// <summary>
    /// 空值兜底
    /// </summary>
    /// <param name="value">值</param>
    /// <returns>字符串</returns>
    private static string Nvl(string? value)
    {
        return value ?? string.Empty;
    }

    /// <summary>
    /// 过滤 sheet 名非法字符
    /// </summary>
    /// <param name="name">原始名</param>
    /// <returns>过滤后的名</returns>
    private static string SanitizeSheetName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return string.Empty;
        }

        char[] invalid = ['\\', '/', '?', '*', '[', ']'];
        char[] chars = name.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if (Array.IndexOf(invalid, chars[i]) >= 0)
            {
                chars[i] = '-';
            }
        }

        return new string(chars);
    }

    /// <summary>
    /// 生成不重名的 sheet 名
    /// </summary>
    /// <param name="rawName">原始名</param>
    /// <param name="usedBaseNames">已用名集合</param>
    /// <param name="maxLength">最大长度</param>
    /// <returns>sheet 名</returns>
    private static string UniqueSheetName(string rawName, HashSet<string> usedBaseNames, int maxLength)
    {
        string sanitized = rawName.Length > maxLength ? rawName[..maxLength] : rawName;
        if (sanitized.Length == 0)
        {
            sanitized = "Sheet";
        }

        if (!usedBaseNames.Contains(sanitized))
        {
            usedBaseNames.Add(sanitized);
            return sanitized;
        }

        string candidate = sanitized;
        int index = 1;
        while (usedBaseNames.Contains(candidate))
        {
            string suffix = "(" + index + ")";
            int limit = maxLength - suffix.Length;
            string body = sanitized.Length > limit ? sanitized[..limit] : sanitized;
            candidate = body + suffix;
            index++;
        }

        usedBaseNames.Add(candidate);
        return candidate;
    }

    /// <summary>产品 + 仓库去重键</summary>
    private sealed record SpuWarehouseKey(long? SpuId, long? WarehouseId, string? SpuCode, string? WarehouseCode);
}
