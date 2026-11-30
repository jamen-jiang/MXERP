using System.Globalization;
using ClosedXML.Excel;
using MXERP.Application.Common.Contracts;
using MXERP.Application.Common.Excel;
using MXERP.Application.SpuStocks.Queries;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using MXERP.Domain.Common.Enums;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockOrders.Queries;

/// <summary>
/// 导出产品用量明细: 对应 Java 侧 ExportSpuUsageDetailsQuery
/// </summary>
public sealed class ExportSpuUsageDetailsQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <param name="spuId">产品Id(可空)</param>
    /// <param name="warehouseId">仓库Id(可空)</param>
    /// <param name="year">年份</param>
    /// <param name="month">月份(可空)</param>
    /// <param name="types">业务类型集合</param>
    public ExportSpuUsageDetailsQuery(string productType, long? spuId, long? warehouseId, int year, int? month, List<string>? types)
    {
        ProductType = productType;
        SpuId = spuId;
        WarehouseId = warehouseId;
        Year = year;
        Month = month;
        Types = types ?? [];
    }

    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; private set; }

    /// <summary>
    /// 产品Id(可空)
    /// </summary>
    public long? SpuId { get; private set; }

    /// <summary>
    /// 仓库Id(可空)
    /// </summary>
    public long? WarehouseId { get; private set; }

    /// <summary>
    /// 年份
    /// </summary>
    public int Year { get; private set; }

    /// <summary>
    /// 月份(可空)
    /// </summary>
    public int? Month { get; private set; }

    /// <summary>
    /// 业务类型集合
    /// </summary>
    public List<string> Types { get; private set; }
}

/// <summary>
/// 导出产品用量明细处理器
/// </summary>
/// <remarks>
/// 成品: 每个 (仓库, 产品) 一份 xlsx, 内部按 SPH/CYL 度数矩阵铺 12 个月;
/// 半成品: 每个月一份 xlsx, 每个 (仓库, 产品) 一个 sheet。与 Java 侧一致。
/// </remarks>
public sealed class ExportSpuUsageDetailsQueryHandler : IQueryHandler<ExportSpuUsageDetailsQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const string MonthTitleFormat = "yyyy-MMM";
    private const int DegreesStep = 25;

    private readonly ISpuStockQueryService _spuStockQueryService;
    private readonly ILeaveStockOrderQueryService _queryService;
    private readonly ISkuInfoService _skuInfoService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="spuStockQueryService">产品库存查询服务</param>
    /// <param name="queryService">出库单查询服务</param>
    /// <param name="skuInfoService">Sku 明细 Excel 服务</param>
    public ExportSpuUsageDetailsQueryHandler(
        ISpuStockQueryService spuStockQueryService,
        ILeaveStockOrderQueryService queryService,
        ISkuInfoService skuInfoService)
    {
        _spuStockQueryService = spuStockQueryService;
        _queryService = queryService;
        _skuInfoService = skuInfoService;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportSpuUsageDetailsQuery query, CancellationToken cancellationToken = default)
    {
        // 1. 月份区间: 当年只统计到当前月, 往年统计 1-12 月; 指定月份则只统计该月
        int startMonth = 1;
        int endMonth = query.Year == DateTime.Now.Year ? DateTime.Now.Month : 12;
        if (query.Month is not null)
        {
            startMonth = query.Month.Value;
            endMonth = query.Month.Value;
        }

        DateTime firstDayOfMonth = new(query.Year, startMonth, 1);
        DateTime endDateExclusive = new DateTime(query.Year, endMonth, 1).AddMonths(1);

        try
        {
            List<SpuStockDto> stocks = await _spuStockQueryService.GetListByProductTypeAndSpuIdAndWarehouseIdAsync(
                query.ProductType, query.SpuId, query.WarehouseId, cancellationToken);

            List<SpuUsageMonthItemDto> items = await _queryService.GetUsageByMonthAsync(
                query.ProductType, query.SpuId, query.WarehouseId, query.Types, firstDayOfMonth, endDateExclusive, cancellationToken);

            using var buffer = new MemoryStream();

            // leaveOpen: 关闭 ZipArchive 时不要把 MemoryStream 一起关掉, 之后还要 ToArray
            using (var zipArchive = new System.IO.Compression.ZipArchive(buffer, System.IO.Compression.ZipArchiveMode.Create, leaveOpen: true))
            {
                if (query.ProductType == nameof(ProductTypeEnum.EndProduct))
                {
                    await WriteEndProductEntriesAsync(zipArchive, stocks, items, query.Year, startMonth, endMonth, cancellationToken);
                }
                else
                {
                    await WriteSemiProductEntriesAsync(zipArchive, stocks, items, query.Year, startMonth, endMonth, cancellationToken);
                }
            }

            string fileName = $"产品用量明细{DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture)}.zip";

            return new FileDto(fileName, buffer.ToArray(), ExcelContentType.Zip);
        }
        catch (Exception exception) when (exception is not ApiException)
        {
            throw new ApiException($"导出产品用量明细失败: {exception.Message}");
        }
    }

    /// <summary>
    /// 成品分支: 每个 (仓库, 产品) 一份 xlsx, 条目名 仓库代码/产品代码.xlsx
    /// </summary>
    /// <param name="zipArchive">zip 归档</param>
    /// <param name="stocks">产品库存列表</param>
    /// <param name="items">月度用量列表</param>
    /// <param name="year">年份</param>
    /// <param name="startMonth">开始月份</param>
    /// <param name="endMonth">结束月份</param>
    /// <param name="cancellationToken">取消令牌</param>
    private static Task WriteEndProductEntriesAsync(
        System.IO.Compression.ZipArchive zipArchive,
        List<SpuStockDto> stocks,
        List<SpuUsageMonthItemDto> items,
        int year,
        int startMonth,
        int endMonth,
        CancellationToken cancellationToken)
    {
        foreach (SpuStockDto stock in stocks)
        {
            byte[] content = BuildEndProductWorkbook(stock, items, year, startMonth, endMonth);
            string entryName = stock.WarehouseCode + "/" + stock.SpuCode + ".xlsx";

            System.IO.Compression.ZipArchiveEntry entry = zipArchive.CreateEntry(entryName, System.IO.Compression.CompressionLevel.Optimal);
            using Stream entryStream = entry.Open();
            entryStream.Write(content, 0, content.Length);
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// 半成品分支: 每个月一份 xlsx, 条目名 月份.xlsx
    /// </summary>
    /// <param name="zipArchive">zip 归档</param>
    /// <param name="stocks">产品库存列表</param>
    /// <param name="items">月度用量列表</param>
    /// <param name="year">年份</param>
    /// <param name="startMonth">开始月份</param>
    /// <param name="endMonth">结束月份</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task WriteSemiProductEntriesAsync(
        System.IO.Compression.ZipArchive zipArchive,
        List<SpuStockDto> stocks,
        List<SpuUsageMonthItemDto> items,
        int year,
        int startMonth,
        int endMonth,
        CancellationToken cancellationToken)
    {
        List<string> warehouseCodes = stocks.Select(x => x.WarehouseCode).Distinct().ToList();
        List<string> spuCodes = stocks.Select(x => x.SpuCode).Distinct().ToList();

        for (int month = startMonth; month <= endMonth; month++)
        {
            using var workbook = new XLWorkbook();

            foreach (string warehouseCode in warehouseCodes)
            {
                foreach (string spuCode in spuCodes)
                {
                    List<SkuInfoDto> monthItems = items
                        .Where(x => x.Month == month
                            && x.SkuInfo.SpuCode == spuCode
                            && x.SkuInfo.WarehouseCode == warehouseCode)
                        .Select(x => x.SkuInfo)
                        .ToList();

                    if (monthItems.Count == 0)
                    {
                        continue;
                    }

                    IXLWorksheet? sheet = await _skuInfoService.GenerateSemiProductSheetAsync(
                        workbook,
                        monthItems,
                        null,
                        null,
                        warehouseCode,
                        null,
                        isShowEmpty: false,
                        beginRow: 2,
                        cancellationToken);

                    if (sheet is null)
                    {
                        continue;
                    }

                    sheet.Cell(1, 5).Value = new DateTime(year, month, 1).ToString(MonthTitleFormat, CultureInfo.InvariantCulture);
                }
            }

            byte[] content = ExcelUtils.ToBytes(workbook);
            System.IO.Compression.ZipArchiveEntry entry = zipArchive.CreateEntry(month.ToString(CultureInfo.InvariantCulture) + ".xlsx", System.IO.Compression.CompressionLevel.Optimal);
            using Stream entryStream = entry.Open();
            await entryStream.WriteAsync(content, cancellationToken);
        }
    }

    /// <summary>
    /// 生成一个成品产品的月度用量工作簿(按 SPH/CYL 矩阵铺月份列)
    /// </summary>
    /// <param name="stock">产品库存</param>
    /// <param name="items">月度用量列表</param>
    /// <param name="year">年份</param>
    /// <param name="startMonth">开始月份</param>
    /// <param name="endMonth">结束月份</param>
    /// <returns>xlsx 字节流</returns>
    private static byte[] BuildEndProductWorkbook(SpuStockDto stock, List<SpuUsageMonthItemDto> items, int year, int startMonth, int endMonth)
    {
        int minSph = ToInt(stock.SpuAttributes, "MinSPH");
        int maxSph = ToInt(stock.SpuAttributes, "MaxSPH");
        int minCyl = ToInt(stock.SpuAttributes, "MinCYL");
        int maxCyl = ToInt(stock.SpuAttributes, "MaxCYL");

        List<DegreesCell> degrees = [];
        for (int sph = minSph; sph <= maxSph; sph += DegreesStep)
        {
            for (int cyl = minCyl; cyl <= maxCyl; cyl += DegreesStep)
            {
                degrees.Add(new DegreesCell(sph, cyl, sph > 0 ? nameof(DegreesTypeEnum.ZhengSan) : nameof(DegreesTypeEnum.FuSan)));
            }
        }

        using var workbook = new XLWorkbook();

        foreach (string degreesType in degrees.Select(x => x.DegreesType).Distinct().ToList())
        {
            string degreesSuffix = degreesType[..1];
            IXLWorksheet sheet = workbook.Worksheets.Add(ExcelUtils.SafeSheetName(workbook, stock.SpuCode + degreesSuffix));

            // 表头: 第 2 列 SPH(行), 第 3 列 CYL(列), 第 4 列起逐月
            sheet.Cell(1, 2).Value = "SPH(行)";
            sheet.Cell(1, 3).Value = "CYL(列)";

            int column = 4;
            for (int month = startMonth; month <= endMonth; month++)
            {
                sheet.Cell(1, column).Value = new DateTime(year, month, 1).ToString(MonthTitleFormat, CultureInfo.InvariantCulture);
                column++;
            }

            int rowLine = 2;
            List<DegreesCell> ordered = degrees
                .Where(x => x.DegreesType == degreesType)
                .OrderByDescending(x => x.Cyl)
                .ThenBy(x => Math.Abs(x.Sph))
                .ToList();

            foreach (DegreesCell cell in ordered)
            {
                column = 4;

                for (int month = startMonth; month <= endMonth; month++)
                {
                    SpuUsageMonthItemDto? item = items.FirstOrDefault(x =>
                        x.Month == month
                        && x.SkuInfo.SpuId == stock.SpuId
                        && x.SkuInfo.WarehouseId == stock.WarehouseId
                        && GetAttributeInt(x.SkuInfo.SkuAttributes, "SPH") == cell.Sph
                        && GetAttributeInt(x.SkuInfo.SkuAttributes, "CYL") == cell.Cyl);

                    // 首个月份才写行首的 度数公式与文本, 与 Java 的 currentMonth == startMonth 一致
                    if (month == startMonth)
                    {
                        sheet.Cell(rowLine, 1).FormulaA1 = "B" + rowLine.ToString(CultureInfo.InvariantCulture) + "&C" + rowLine.ToString(CultureInfo.InvariantCulture);
                        sheet.Cell(rowLine, 2).Value = FormatDegrees(cell.Sph);
                        sheet.Cell(rowLine, 3).Value = FormatDegrees(cell.Cyl);
                    }

                    sheet.Cell(rowLine, column).Value = item is null || item.SkuInfo.Qty == 0 ? 0d : item.SkuInfo.Qty;
                    column++;
                }

                rowLine++;
            }

            ExcelUtils.AutoSetBorder(sheet);
            ExcelUtils.AutoSetWidth(sheet);
        }

        return ExcelUtils.ToBytes(workbook);
    }

    /// <summary>
    /// 度数格式化: 正数带 +, 负数带 -, 按 100 折算成两位小数
    /// </summary>
    /// <param name="value">度数</param>
    /// <returns>文本</returns>
    private static string FormatDegrees(int value)
    {
        string sign = value > 0 ? "+" : "-";
        return sign + (Math.Abs(value) / 100d).ToString("0.00", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// 从产品属性里取整数
    /// </summary>
    /// <param name="attributes">属性字典</param>
    /// <param name="key">键</param>
    /// <returns>整数, 缺失为 0</returns>
    private static int ToInt(SortedDictionary<string, object?>? attributes, string key)
    {
        if (attributes is null || !attributes.TryGetValue(key, out object? value) || value is null)
        {
            return 0;
        }

        return value is IConvertible convertible
            ? (int)Convert.ToDouble(convertible, CultureInfo.InvariantCulture)
            : 0;
    }

    /// <summary>
    /// 从 Sku 属性里取整数
    /// </summary>
    /// <param name="attributes">属性字典</param>
    /// <param name="key">键</param>
    /// <returns>整数, 缺失为 0</returns>
    private static int GetAttributeInt(SortedDictionary<string, object?>? attributes, string key)
    {
        return ToInt(attributes, key);
    }

    /// <summary>
    /// 度数格子
    /// </summary>
    /// <param name="Sph">球镜</param>
    /// <param name="Cyl">柱镜</param>
    /// <param name="DegreesType">度数类型</param>
    private sealed record DegreesCell(int Sph, int Cyl, string DegreesType);
}
