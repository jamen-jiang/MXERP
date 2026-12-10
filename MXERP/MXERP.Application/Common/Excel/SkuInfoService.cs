using System.Globalization;
using MXERP.Application.Common.Attributes;
using MXERP.Application.Common.Contracts;
using MXERP.Application.Diameters.Queries;
using MXERP.Application.Skus.Queries;
using MXERP.Common.Excel;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.Common.ValueObjects;
using Snow.DependencyInjection;
using Snow.Excel;
using Snow.Exceptions;

namespace MXERP.Application.Common.Excel;

/// <summary>
/// Sku 明细 Excel 生成/解析实现: 逐条复刻 Java 侧 SkuInfoService
/// </summary>
/// <remarks>
/// <para>成品 sheet: SPH 为行、CYL 为列, 步长 25 度; 行列标题只取绝对值并带 S/C 前缀;
/// 末行末列写 SUM 公式; 明细格按镜片直径对应的颜色填充; 非成品不出 sheet。</para>
/// <para>半成品 sheet: 按 (EyeType, Diameter, Base, Add) 汇总, R / L / RL 三列分开, 末尾追加合计行。</para>
/// <para>导入解析: 成品按矩阵反解回 (SPH, CYL) 组合, 半成品按表头反序列化。</para>
/// </remarks>
[ScopedService]
public sealed class SkuInfoService : ISkuInfoService
{
    private const int DegreesStep = 25;
    private const string DegreesZhengSan = "+/-";
    private const string DegreesFuSan = "-/-";

    private readonly ISkuQueryService _skuQueryService;
    private readonly IDiameterQueryService _diameterQueryService;
    private readonly IExcelReader _excelReader;
    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="skuQueryService">Sku 区间查询服务</param>
    /// <param name="diameterQueryService">直径查询服务</param>
    /// <param name="excelReader">Excel 读端口</param>
    /// <param name="excelWriter">Excel 写端口</param>
    public SkuInfoService(
        ISkuQueryService skuQueryService,
        IDiameterQueryService diameterQueryService,
        IExcelReader excelReader,
        IExcelWriter excelWriter)
    {
        _skuQueryService = skuQueryService;
        _diameterQueryService = diameterQueryService;
        _excelReader = excelReader;
        _excelWriter = excelWriter;
    }

    /// <inheritdoc />
    public async Task<byte[]> WriteEndProductExcelAsync(
        IReadOnlyList<SkuInfoDto> skuInfos,
        string? sheetName,
        QtyTypeEnum? qtyType,
        CancellationToken cancellationToken = default)
    {
        try
        {
            List<ExcelSheet> sheets = await WriteEndProductSheetsAsync(skuInfos, sheetName, true, qtyType, cancellationToken);
            ExcelWorkbook workbook = new();
            ExcelUtils.AddSheets(workbook, sheets);

            if (workbook.Sheets.Count == 0)
            {
                workbook.AddSheet("Sheet");
            }

            return _excelWriter.Write(workbook);
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException("Excel 生成失败: " + exception.Message);
        }
    }

    /// <inheritdoc />
    public async Task<ExcelSheet?> WriteEndProductSheetAsync(
        IReadOnlyList<SkuInfoDto> skuInfos,
        string degreesType,
        QtyTypeEnum? qtyType,
        CancellationToken cancellationToken = default)
    {
        if (skuInfos.Count == 0)
        {
            return null;
        }

        (List<SkuRangeDto> skus, string defaultSheetName) = await ResolveEndProductAsync(skuInfos, cancellationToken);

        return await WriteEndProductSheetInternalAsync(skuInfos, degreesType, skus, defaultSheetName, true, qtyType, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<ExcelSheet>> WriteEndProductSheetsAsync(
        IReadOnlyList<SkuInfoDto> skuInfos,
        string? sheetName,
        bool isZeroGenerate,
        QtyTypeEnum? qtyType,
        CancellationToken cancellationToken = default)
    {
        (List<SkuRangeDto> skus, string defaultSheetName) = await ResolveEndProductAsync(skuInfos, cancellationToken);

        return await WriteEndProductSheetsCoreAsync(
            skuInfos,
            skus,
            sheetName.IsNullOrWhiteSpace() ? defaultSheetName : sheetName,
            isZeroGenerate,
            qtyType,
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ExcelSheet> GenerateSemiProductSheetAsync(
        ExcelWorkbook workbook,
        IReadOnlyList<SkuInfoDto> skuInfos,
        string? sheetName,
        QtyTypeEnum? qtyType,
        bool isShowEmpty,
        int beginRow,
        CancellationToken cancellationToken = default)
    {
        (long? salesSpuId, long? spuId) = ResolveProductIds(skuInfos, preferSalesSpu: false);

        return await GenerateSemiProductSheetAsync(workbook, skuInfos, salesSpuId, spuId, sheetName, qtyType, isShowEmpty, beginRow, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ExcelSheet> GenerateSemiProductSheetAsync(
        ExcelWorkbook workbook,
        IReadOnlyList<SkuInfoDto> skuInfos,
        long? salesSpuId,
        long? spuId,
        string? sheetName,
        QtyTypeEnum? qtyType,
        bool isShowEmpty,
        int beginRow,
        CancellationToken cancellationToken = default)
    {
        long targetSpuId = spuId ?? skuInfos[0].SpuId ?? 0L;
        List<SkuRangeDto> skus = salesSpuId is not null
            ? await _skuQueryService.GetListBySalesSpuIdsAsync(salesSpuId.Value, cancellationToken)
            : await _skuQueryService.GetListBySpuIdsAsync(targetSpuId, cancellationToken);

        if (skus.Count == 0)
        {
            throw new UserFriendlyException("产品不存在!");
        }

        // 单产品 sheet: 两侧 SemiKey 必须带同一个 spuCode, 否则汇总结果对不上
        string spuCode = skus[0].SpuCode ?? string.Empty;
        List<SemiKey> distinctKeys = skus
            .Select(x => new SemiKey(spuCode, x.SpecAttributes?.EyeType, (x.SpecAttributes?.Diameter ?? 0), (x.SpecAttributes?.Base ?? 0), (x.SpecAttributes?.Add ?? 0)))
            .Distinct()
            .OrderBy(x => x.Diameter)
            .ThenBy(x => x.Base)
            .ThenBy(x => x.Add)
            .ToList();

        Dictionary<SemiKey, double> qtyByKey = [];

        foreach (SkuInfoDto x in skuInfos)
        {
            SemiKey key = new(
                spuCode,
                x.SkuAttributes?.EyeType,
                (x.SkuAttributes?.Diameter ?? 0),
                (x.SkuAttributes?.Base ?? 0),
                (x.SkuAttributes?.Add ?? 0));

            qtyByKey[key] = qtyByKey.GetValueOrDefault(key) + PickQty(x, qtyType);
        }

        List<SemiProductRangeDto> ranges = [];
        Dictionary<SemiKey, SemiProductRangeDto> rangeByKey = [];

        foreach (SemiKey key in distinctKeys)
        {
            double qty = qtyByKey.GetValueOrDefault(key);

            if (qty <= 0d && !isShowEmpty)
            {
                continue;
            }

            SemiKey rangeKey = new(null, null, key.Diameter, key.Base, key.Add);

            if (!rangeByKey.TryGetValue(rangeKey, out SemiProductRangeDto? range))
            {
                range = new SemiProductRangeDto
                {
                    Diameter = key.Diameter,
                    Base = key.Base,
                    Add = key.Add,
                };

                ranges.Add(range);
                rangeByKey[rangeKey] = range;
            }

            if (string.Equals(key.EyeType, nameof(EyeTypeEnum.R), StringComparison.Ordinal))
            {
                range.RQty = qty;
            }
            else if (string.Equals(key.EyeType, nameof(EyeTypeEnum.L), StringComparison.Ordinal))
            {
                range.LQty = qty;
            }
            else
            {
                range.RlQty = qty;
            }
        }

        ranges.Add(BuildSemiTotalRow(ranges));

        sheetName = sheetName.IsNullOrWhiteSpace() ? skus[0].SpuCode : sheetName;

        return WriteSemiProductSheet(workbook, sheetName, ranges, beginRow, includeCustomerOrderCode: false, includeSpuCode: false);
    }

    /// <inheritdoc />
    public async Task<ExcelSheet> GenerateSpuSemiProductSheetAsync(
        IReadOnlyList<SkuInfoDto> skuInfos,
        ExcelWorkbook workbook,
        string? sheetName,
        long[] spuIds,
        QtyTypeEnum? qtyType,
        bool isShowEmpty,
        int beginRow,
        CancellationToken cancellationToken = default)
    {
        List<SkuRangeDto> skus = await _skuQueryService.GetListBySpuIdListAsync(spuIds, cancellationToken);
        List<SemiKey> distinctKeys = skus
            .Select(x => new SemiKey(x.SpuCode ?? string.Empty, x.SpecAttributes?.EyeType, (x.SpecAttributes?.Diameter ?? 0), (x.SpecAttributes?.Base ?? 0), (x.SpecAttributes?.Add ?? 0)))
            .Distinct()
            .OrderBy(x => x.SpuCode, StringComparer.Ordinal)
            .ThenBy(x => x.Diameter)
            .ThenBy(x => x.Base)
            .ThenBy(x => x.Add)
            .ToList();

        Dictionary<SemiKey, double> qtyByKey = [];

        foreach (SkuInfoDto x in skuInfos)
        {
            SemiKey key = new(
                x.SpuCode ?? string.Empty,
                x.SkuAttributes?.EyeType,
                (x.SkuAttributes?.Diameter ?? 0),
                (x.SkuAttributes?.Base ?? 0),
                (x.SkuAttributes?.Add ?? 0));

            qtyByKey[key] = qtyByKey.GetValueOrDefault(key) + PickQty(x, qtyType);
        }

        List<SemiProductRangeDto> ranges = [];
        Dictionary<SemiKey, SemiProductRangeDto> rangeByKey = [];

        foreach (SemiKey key in distinctKeys)
        {
            double qty = qtyByKey.GetValueOrDefault(key);

            if (qty <= 0d && !isShowEmpty)
            {
                continue;
            }

            SemiKey rangeKey = new(key.SpuCode, null, key.Diameter, key.Base, key.Add);

            if (!rangeByKey.TryGetValue(rangeKey, out SemiProductRangeDto? range))
            {
                range = new SemiProductRangeDto
                {
                    SpuCode = key.SpuCode,
                    Diameter = key.Diameter,
                    Base = key.Base,
                    Add = key.Add,
                };

                ranges.Add(range);
                rangeByKey[rangeKey] = range;
            }

            if (string.Equals(key.EyeType, nameof(EyeTypeEnum.R), StringComparison.Ordinal))
            {
                range.RQty = qty;
            }
            else if (string.Equals(key.EyeType, nameof(EyeTypeEnum.L), StringComparison.Ordinal))
            {
                range.LQty = qty;
            }
            else
            {
                range.RlQty = qty;
            }
        }

        ranges.Add(BuildSemiTotalRow(ranges));

        return WriteSemiProductSheet(workbook, sheetName, ranges, beginRow, includeCustomerOrderCode: false, includeSpuCode: true);
    }

    /// <inheritdoc />
    public async Task<List<SkuInfoDto>> ConvertToRangesAsync(
        Stream stream,
        long? salesSpuId,
        long? spuId,
        CancellationToken cancellationToken = default)
    {
        long? effectiveSalesSpuId = spuId is not null ? null : salesSpuId;
        long? effectiveSpuId = salesSpuId is not null ? null : spuId;
        SpuSummaryDto spu = await GetSpuAsync(effectiveSalesSpuId, effectiveSpuId, cancellationToken);

        return IsEndProduct(spu.ProductType)
            ? ConvertToEndProductRanges(stream, spu.Skus)
            : ConvertToSemiProductRanges(stream, spu.Skus);
    }

    /// <summary>
    /// 解析成品产品归属: 所有入口统一按多产品处理, SpuId 优先
    /// </summary>
    /// <param name="skuInfos">明细行</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>合并后的 Sku 区间、默认 sheet 名</returns>
    private async Task<(List<SkuRangeDto> Skus, string DefaultSheetName)> ResolveEndProductAsync(
        IReadOnlyList<SkuInfoDto> skuInfos,
        CancellationToken cancellationToken)
    {
        long[] spuIds = [.. skuInfos.Select(x => x.SpuId ?? 0L).Where(x => x > 0L).Distinct()];
        long[] salesSpuIds = spuIds.Length == 0
            ? [.. skuInfos.Select(x => x.SalesSpuId ?? 0L).Where(x => x > 0L).Distinct()]
            : [];

        if (spuIds.Length == 0 && salesSpuIds.Length == 0)
        {
            throw new UserFriendlyException("明细为空, 无法确定产品!");
        }

        List<SkuRangeDto> skus = spuIds.Length > 0
            ? await _skuQueryService.GetListBySpuIdListAsync(spuIds, cancellationToken)
            : await _skuQueryService.GetListBySalesSpuIdListAsync(salesSpuIds, cancellationToken);

        string? code = spuIds.Length > 0
            ? skus.Select(x => x.SpuCode).FirstOrDefault(x => !x.IsNullOrWhiteSpace())
            : skus.Select(x => x.SalesSpuCode).FirstOrDefault(x => !x.IsNullOrWhiteSpace());

        if (code.IsNullOrWhiteSpace())
        {
            code = spuIds.Length > 0
                ? skuInfos.Select(x => x.SpuCode).FirstOrDefault(x => !x.IsNullOrWhiteSpace())
                : skuInfos.Select(x => x.SalesSpuCode).FirstOrDefault(x => !x.IsNullOrWhiteSpace());
        }

        return (skus, code.IsNullOrWhiteSpace() ? "成品" : code);
    }

    /// <summary>
    /// 写入成品 sheet 核心: 按合并后的 Sku 区间生成负散/正散两张
    /// </summary>
    /// <param name="skuInfos">明细行</param>
    /// <param name="skus">合并后的 Sku 度数区间</param>
    /// <param name="sheetName">sheet 名前缀(可空)</param>
    /// <param name="isZeroGenerate">是否生成数量全为 0 的 sheet</param>
    /// <param name="qtyType">数量口径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工作表列表</returns>
    private async Task<List<ExcelSheet>> WriteEndProductSheetsCoreAsync(
        IReadOnlyList<SkuInfoDto> skuInfos,
        IReadOnlyList<SkuRangeDto> skus,
        string? sheetName,
        bool isZeroGenerate,
        QtyTypeEnum? qtyType,
        CancellationToken cancellationToken)
    {
        List<ExcelSheet> sheets = [];

        foreach (string degreesType in new[] { DegreesFuSan, DegreesZhengSan })
        {
            ExcelSheet? sheet = await WriteEndProductSheetInternalAsync(skuInfos, degreesType, skus, sheetName, isZeroGenerate, qtyType, cancellationToken);

            if (sheet is not null)
            {
                sheets.Add(sheet);
            }
        }

        return sheets;
    }

    /// <summary>
    /// 生成成品 sheet 核心: SPH x CYL 矩阵 + 直径颜色
    /// </summary>
    /// <param name="skuInfos">明细行</param>
    /// <param name="degreesType">度数类型(+/- 或 -/-)</param>
    /// <param name="skus">Sku 度数区间</param>
    /// <param name="sheetName">sheet 名前缀</param>
    /// <param name="isZeroGenerate">是否生成数量全为 0 的 sheet</param>
    /// <param name="qtyType">数量口径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工作表, 无数据或全 0 返回 null</returns>
    private async Task<ExcelSheet?> WriteEndProductSheetInternalAsync(
        IReadOnlyList<SkuInfoDto> skuInfos,
        string degreesType,
        IReadOnlyList<SkuRangeDto> skus,
        string? sheetName,
        bool isZeroGenerate,
        QtyTypeEnum? qtyType,
        CancellationToken cancellationToken)
    {
        // 1. SPH / CYL 区间: 单次遍历求 min/max
        int minSph = 0;
        int maxSph = 0;
        int minCyl = 0;
        int maxCyl = 0;
        bool isFirst = true;

        foreach (SkuRangeDto sku in skus)
        {
            int sph = (sku.SpecAttributes?.Sph ?? 0);
            int cyl = (sku.SpecAttributes?.Cyl ?? 0);

            if (isFirst)
            {
                minSph = sph;
                maxSph = sph;
                minCyl = cyl;
                maxCyl = cyl;
                isFirst = false;
                continue;
            }

            minSph = Math.Min(minSph, sph);
            maxSph = Math.Max(maxSph, sph);
            minCyl = Math.Min(minCyl, cyl);
            maxCyl = Math.Max(maxCyl, cyl);
        }

        // 1.1 直径颜色: 同一 Size 只认第一条
        List<DiameterDto> diameters = await _diameterQueryService.GetListAsync(cancellationToken);
        Dictionary<int, string> colorBySize = [];

        foreach (DiameterDto diameter in diameters)
        {
            colorBySize.TryAdd(diameter.Size, diameter.Color);
        }

        // 1.2 明细按 SkuAttributes 的 SPH:CYL 分桶
        Dictionary<string, List<SkuInfoDto>> matchedBySphCyl = [];

        foreach (SkuInfoDto skuInfo in skuInfos)
        {
            string key = BuildKey((skuInfo.SkuAttributes?.Sph ?? 0), (skuInfo.SkuAttributes?.Cyl ?? 0));

            if (!matchedBySphCyl.TryGetValue(key, out List<SkuInfoDto>? bucket))
            {
                bucket = [];
                matchedBySphCyl[key] = bucket;
            }

            bucket.Add(skuInfo);
        }

        // 2. 双循环铺格
        List<EndProductDto> cells = [];

        for (int sph = minSph; sph <= maxSph; sph += DegreesStep)
        {
            // 正散只取 sph>0, 负散只取 sph<=0
            if ((sph > 0 && string.Equals(degreesType, DegreesFuSan, StringComparison.Ordinal))
                || (sph <= 0 && string.Equals(degreesType, DegreesZhengSan, StringComparison.Ordinal)))
            {
                continue;
            }

            for (int cyl = minCyl; cyl <= maxCyl; cyl += DegreesStep)
            {
                string cellDegrees = sph > 0 ? DegreesZhengSan : DegreesFuSan;

                if (!matchedBySphCyl.TryGetValue(BuildKey(sph, cyl), out List<SkuInfoDto>? matched) || matched.Count == 0)
                {
                    cells.Add(new EndProductDto(cellDegrees, sph, cyl, null, null, null));
                    continue;
                }

                // 同 SPH:CYL 下按 SkuAttributes 分组, 只取第一组
                string signature = SerializeAttributes(matched[0].SkuAttributes);
                List<SkuInfoDto> group = matched.Where(x => string.Equals(SerializeAttributes(x.SkuAttributes), signature, StringComparison.Ordinal)).ToList();

                int? size = group
                    .Select(x => x.OtherAttributes is null ? (int?)null : ToInt(AttributeValueReader.Get(x.OtherAttributes, "Size")))
                    .Where(x => x is not null)
                    .Max();

                double qty = group.Sum(x => PickQty(x, qtyType));
                string? color = size is null ? null : colorBySize.GetValueOrDefault(size.Value);

                cells.Add(new EndProductDto(cellDegrees, sph, cyl, size, color, qty));
            }
        }

        if (cells.Count == 0)
        {
            return null;
        }

        List<EndProductDto> matchedCells = cells.Where(x => string.Equals(x.DegreesType, degreesType, StringComparison.Ordinal)).ToList();
        double totalQty = matchedCells.Sum(x => x.Qty ?? 0d);

        if (!isZeroGenerate && totalQty <= 0d)
        {
            return null;
        }

        // 3. 标题
        List<int> cylTitles = matchedCells.Select(x => x.Cyl).Distinct().OrderBy(Math.Abs).ToList();
        List<int> sphTitles = matchedCells.Select(x => x.Sph).Distinct().OrderBy(Math.Abs).ToList();
        string degrees = degreesType[..1];

        Dictionary<string, EndProductDto> productBySphCyl = [];

        foreach (EndProductDto cell in cells)
        {
            productBySphCyl.TryAdd(BuildKey(cell.Sph, cell.Cyl), cell);
        }

        // 4. 建 sheet
        ExcelWorkbook workbook = new();
        ExcelSheet sheet = workbook.AddSheet(ExcelUtils.SafeSheetName(workbook, (sheetName ?? string.Empty) + degrees));
        // 5. 行标题: A 列从第 3 行起, 末行 Total
        int rowIndex = 3;

        foreach (int sphTitle in sphTitles)
        {
            ExcelUtils.SetTextCell(sheet, rowIndex, 1, "S" + degrees + Math.Abs(sphTitle).ToString("000", CultureInfo.InvariantCulture));
            rowIndex++;
        }

        int totalRowIndex = rowIndex;
        int lastDataRowIndex = totalRowIndex - 1;
        ExcelUtils.SetTextCell(sheet, totalRowIndex, 1, "Total");

        // 6. 列标题: 第 2 行, A 列 SPH, 末列 Total; 同时写合计公式
        int columnIndex = 2;
        ExcelUtils.SetTextCell(sheet, 2, 1, "SPH");

        foreach (int cylTitle in cylTitles)
        {
            ExcelUtils.SetTextCell(sheet, 2, columnIndex, "C" + Math.Abs(cylTitle).ToString("000", CultureInfo.InvariantCulture));

            string columnLetter = ExcelUtils.GetColumnLetter(columnIndex);
            ExcelCell totalCell = sheet.Cell(totalRowIndex, columnIndex);
            totalCell.Formula = "=SUM(" + columnLetter + "3:" + columnLetter + lastDataRowIndex.ToString(CultureInfo.InvariantCulture) + ")";
            ExcelUtils.ApplyCenter(totalCell);
            columnIndex++;
        }

        ExcelUtils.SetTextCell(sheet, 2, columnIndex, "Total");

        string totalColumnLetter = ExcelUtils.GetColumnLetter(columnIndex - 1);
        ExcelCell cornerTotalCell = sheet.Cell(totalRowIndex, columnIndex);
        cornerTotalCell.Formula = "=SUM(B3:" + totalColumnLetter + lastDataRowIndex.ToString(CultureInfo.InvariantCulture) + ")";
        ExcelUtils.ApplyCenter(cornerTotalCell);

        // 7. 数据格 + 行合计
        for (int rowOffset = 0; rowOffset < sphTitles.Count; rowOffset++)
        {
            int sph = sphTitles[rowOffset];
            int rowNumber = rowOffset + 3;

            for (int columnOffset = 0; columnOffset < cylTitles.Count; columnOffset++)
            {
                ExcelCell cell = sheet.Cell(rowNumber, columnOffset + 2);

                if (!productBySphCyl.TryGetValue(BuildKey(sph, cylTitles[columnOffset]), out EndProductDto? product))
                {
                    ExcelUtils.ApplyCenter(cell);
                    continue;
                }

                if (product.Qty is not null && product.Qty.Value != 0d)
                {
                    cell.Value = product.Qty.Value;
                }

                ExcelUtils.ApplyCenter(cell);

                if (!product.Color.IsNullOrWhiteSpace())
                {
                    ExcelUtils.ApplyFill(cell, product.Color);
                }
            }

            string rowColumnLetter = ExcelUtils.GetColumnLetter(cylTitles.Count + 1);
            ExcelCell rowTotalCell = sheet.Cell(rowNumber, cylTitles.Count + 2);
            rowTotalCell.Formula = "=SUM(B" + rowNumber.ToString(CultureInfo.InvariantCulture) + ":" + rowColumnLetter + rowNumber.ToString(CultureInfo.InvariantCulture) + ")";
            ExcelUtils.ApplyCenter(rowTotalCell);
        }

        return sheet;
    }

    /// <summary>
    /// 写半成品 sheet: 表头取列名, 数据按列顺序逐格写
    /// </summary>
    /// <param name="workbook">工作簿</param>
    /// <param name="sheetName">sheet 名(空则用 Sheet)</param>
    /// <param name="rows">数据行</param>
    /// <param name="beginRow">表头所在行(1-based)</param>
    /// <param name="includeCustomerOrderCode">是否包含 CustomerOrderCode 列</param>
    /// <param name="includeSpuCode">是否包含 SpuCode 列</param>
    /// <returns>工作表</returns>
    private static ExcelSheet WriteSemiProductSheet(
        ExcelWorkbook workbook,
        string? sheetName,
        IReadOnlyList<SemiProductRangeDto> rows,
        int beginRow,
        bool includeCustomerOrderCode,
        bool includeSpuCode)
    {
        ExcelSheet sheet = workbook.AddSheet(ExcelUtils.SafeSheetName(workbook, sheetName.IsNullOrWhiteSpace() ? "Sheet" : sheetName));
        List<SemiColumn> columns = BuildSemiColumns(includeCustomerOrderCode, includeSpuCode);
        int headerRow = Math.Max(1, beginRow);

        for (int index = 0; index < columns.Count; index++)
        {
            ExcelUtils.SetTextCell(sheet, headerRow, index + 1, columns[index].Name);
        }

        for (int rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            SemiProductRangeDto row = rows[rowIndex];
            int rowNumber = headerRow + 1 + rowIndex;

            for (int index = 0; index < columns.Count; index++)
            {
                ExcelCell cell = sheet.Cell(rowNumber, index + 1);
                ExcelUtils.SetCellValue(cell, columns[index].GetValue(row));
                ExcelUtils.ApplyCenter(cell);
            }
        }

        return sheet;
    }

    /// <summary>
    /// 半成品列模型: 顺序与 Java 侧 SemiProductRange 字段声明顺序一致
    /// </summary>
    /// <param name="includeCustomerOrderCode">是否包含 CustomerOrderCode 列</param>
    /// <param name="includeSpuCode">是否包含 SpuCode 列</param>
    /// <returns>列定义</returns>
    private static List<SemiColumn> BuildSemiColumns(bool includeCustomerOrderCode, bool includeSpuCode)
    {
        List<SemiColumn> columns = [];

        if (includeSpuCode)
        {
            columns.Add(new SemiColumn("spuCode", x => x.SpuCode));
        }

        columns.Add(new SemiColumn("diameter", x => x.Diameter));
        columns.Add(new SemiColumn("base", x => x.Base));
        columns.Add(new SemiColumn("add", x => x.Add));

        if (includeCustomerOrderCode)
        {
            columns.Add(new SemiColumn("customerOrderCode", x => x.CustomerOrderCode));
        }

        columns.Add(new SemiColumn("rlQty", x => x.RlQty));
        columns.Add(new SemiColumn("rQty", x => x.RQty));
        columns.Add(new SemiColumn("lQty", x => x.LQty));

        return columns;
    }

    /// <summary>
    /// 半成品合计行: RL / R / L 各自求和, 其余字段留空
    /// </summary>
    /// <param name="ranges">数据行</param>
    /// <returns>合计行</returns>
    private static SemiProductRangeDto BuildSemiTotalRow(IReadOnlyList<SemiProductRangeDto> ranges)
    {
        return new SemiProductRangeDto
        {
            RlQty = ranges.Sum(x => x.RlQty ?? 0d),
            RQty = ranges.Sum(x => x.RQty ?? 0d),
            LQty = ranges.Sum(x => x.LQty ?? 0d),
        };
    }

    /// <summary>
    /// Excel 转成品明细: 按矩阵反解 (SPH, CYL)
    /// </summary>
    /// <param name="stream">Excel 内容</param>
    /// <param name="skus">Sku 度数区间</param>
    /// <returns>明细行列表</returns>
    private List<SkuInfoDto> ConvertToEndProductRanges(Stream stream, IReadOnlyList<SkuRangeDto> skus)
    {
        try
        {
            ExcelWorkbook workbook = _excelReader.Read(stream);
            ExcelSheet firstSheet = workbook.Sheets.First();
            ExcelRow? titleRow = firstSheet.Row(2).IsEmpty() ? null : firstSheet.Row(2);

            if (titleRow is null || !string.Equals(GetCellString(firstSheet.Cell(2, 1)), "SPH", StringComparison.Ordinal))
            {
                throw new UserFriendlyException("请导入成品文件!");
            }

            // 按 SPH:CYL 建索引: 保留首个命中
            Dictionary<string, SkuRangeDto> skuBySphCyl = [];

            foreach (SkuRangeDto sku in skus)
            {
                skuBySphCyl.TryAdd(BuildKey((sku.SpecAttributes?.Sph ?? 0), (sku.SpecAttributes?.Cyl ?? 0)), sku);
            }

            List<SkuInfoDto> skuInfos = [];

            foreach (ExcelSheet sheet in workbook.Sheets)
            {
                if (sheet.Row(2).IsEmpty())
                {
                    continue;
                }

                int cellCount = GetLastContentColumn(sheet.Row(2));
                int rowCount = sheet.LastRowNumber;

                for (int column = 2; column <= cellCount; column++)
                {
                    string cyl = GetCellString(sheet.Cell(2, column));

                    if (string.Equals(cyl, "Total", StringComparison.Ordinal))
                    {
                        break;
                    }

                    for (int row = 3; row <= rowCount; row++)
                    {
                        string sph = GetCellString(sheet.Cell(row, 1));

                        if (string.Equals(sph, "Total", StringComparison.Ordinal))
                        {
                            break;
                        }

                        if (sph.Length == 0)
                        {
                            continue;
                        }

                        string qty = GetCellString(sheet.Cell(row, column));
                        int sphValue = ToInt(sph[1..]);
                        int cylValue = ToInt(cyl[1..]);

                        if (cylValue > 0)
                        {
                            cylValue = -cylValue;
                        }

                        if (skuBySphCyl.TryGetValue(BuildKey(sphValue, cylValue), out SkuRangeDto? sku))
                        {
                            skuInfos.Add(BuildSkuInfoDto(sku, qty.Length == 0 ? 0d : ToDouble(qty) ?? 0d));
                        }
                    }
                }
            }

            return skuInfos;
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException("Excel 解析失败: " + exception.Message);
        }
    }

    /// <summary>
    /// Excel 转半成品明细: 按 (Diameter, Base, Add) 与眼别匹配回 Sku
    /// </summary>
    /// <param name="stream">Excel 内容</param>
    /// <param name="skus">Sku 度数区间</param>
    /// <returns>明细行列表</returns>
    private List<SkuInfoDto> ConvertToSemiProductRanges(Stream stream, IReadOnlyList<SkuRangeDto> skus)
    {
        try
        {
            using var buffer = new MemoryStream();
            stream.CopyTo(buffer);
            byte[] bytes = buffer.ToArray();

            ExcelWorkbook probe = _excelReader.Read(new MemoryStream(bytes));

            // Java 侧只判断第 1 行第 1 列是否为 Diameter; 但它自己导出的模版首列是 SpuCode,
            // 按原逻辑会拒收自己的模版, 这里放宽为「表头行里出现 Diameter 列」
            bool hasDiameterColumn = probe.Sheets.First().Row(1).Cells
                .Any(cell => string.Equals(GetCellString(cell), "Diameter", StringComparison.Ordinal));

            if (!hasDiameterColumn)
            {
                throw new UserFriendlyException("请导入半成品文件!");
            }

            List<SemiProductRangeDto> semiProductRanges = _excelReader.Read<SemiProductRangeDto>(new MemoryStream(bytes));
            List<SemiKey> distinctKeys = skus
                .Select(x => new SemiKey(null, null, (x.SpecAttributes?.Diameter ?? 0), (x.SpecAttributes?.Base ?? 0), (x.SpecAttributes?.Add ?? 0)))
                .Distinct()
                .OrderBy(x => x.Diameter)
                .ThenBy(x => x.Base)
                .ThenBy(x => x.Add)
                .ToList();

            Dictionary<SemiKey, SemiProductRangeDto> rowByKey = [];

            foreach (SemiProductRangeDto row in semiProductRanges)
            {
                rowByKey.TryAdd(new SemiKey(null, null, row.Diameter ?? 0, row.Base ?? 0, row.Add ?? 0), row);
            }

            Dictionary<SemiKey, List<SkuRangeDto>> skusByKey = [];

            foreach (SkuRangeDto sku in skus)
            {
                SemiKey key = new(null, null, (sku.SpecAttributes?.Diameter ?? 0), (sku.SpecAttributes?.Base ?? 0), (sku.SpecAttributes?.Add ?? 0));

                if (!skusByKey.TryGetValue(key, out List<SkuRangeDto>? bucket))
                {
                    bucket = [];
                    skusByKey[key] = bucket;
                }

                bucket.Add(sku);
            }

            List<SkuInfoDto> ranges = [];

            foreach (SemiKey key in distinctKeys)
            {
                if (!rowByKey.TryGetValue(new SemiKey(null, null, key.Diameter, key.Base, key.Add), out SemiProductRangeDto? row))
                {
                    continue;
                }

                List<SkuRangeDto> query = skusByKey.GetValueOrDefault(new SemiKey(null, null, row.Diameter ?? 0, row.Base ?? 0, row.Add ?? 0)) ?? [];

                AddSemiResponse(ranges, query, EyeTypeEnum.RL, row.RlQty);
                AddSemiResponse(ranges, query, EyeTypeEnum.R, row.RQty);
                AddSemiResponse(ranges, query, EyeTypeEnum.L, row.LQty);
            }

            return ranges;
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException("Excel 解析失败: " + exception.Message);
        }
    }

    /// <summary>
    /// 按眼别把一条半成品行转成明细并加入结果
    /// </summary>
    /// <param name="ranges">结果列表</param>
    /// <param name="query">该 (Diameter, Base, Add) 下的 Sku 列表</param>
    /// <param name="eyeType">眼别</param>
    /// <param name="qty">数量, null 或 0 跳过</param>
    private static void AddSemiResponse(List<SkuInfoDto> ranges, List<SkuRangeDto> query, EyeTypeEnum eyeType, double? qty)
    {
        if (qty is null || qty.Value == 0d)
        {
            return;
        }

        string eyeTypeName = eyeType.ToString();

        // 注意: 不能写 nameof(eyeType), 那会得到参数名 "eyeType" 而不是枚举值 RL/R/L
        SkuRangeDto? sku = query.FirstOrDefault(x => string.Equals(x.SpecAttributes?.EyeType, eyeTypeName, StringComparison.Ordinal));

        if (sku is null)
        {
            return;
        }

        ranges.Add(BuildSkuInfoDto(sku, qty.Value));
    }

    /// <summary>
    /// Sku 区间转明细: SkuAttributes 用 SpecAttributes 回填
    /// </summary>
    /// <param name="sku">Sku 区间</param>
    /// <param name="qty">数量</param>
    /// <returns>明细行</returns>
    private static SkuInfoDto BuildSkuInfoDto(SkuRangeDto sku, double qty)
    {
        return new SkuInfoDto
        {
            SalesSkuId = sku.SalesSkuId,
            SalesSpuId = sku.SalesSpuId,
            SalesSpuCode = sku.SalesSpuCode,
            SalesSpuName = sku.SalesSpuName,
            SkuId = sku.SkuId,
            SpuId = sku.SpuId,
            SpuCode = sku.SpuCode,
            SpuName = sku.SpuName,
            Qty = qty,
            SkuAttributes = sku.SpecAttributes,
        };
    }

    /// <summary>
    /// 从明细行推导产品归属: 按调用场景选择销售产品优先还是产品优先
    /// </summary>
    /// <param name="skuInfos">明细行</param>
    /// <param name="preferSalesSpu">是否销售产品优先</param>
    /// <returns>销售产品Id与产品Id, 两者互斥</returns>
    private static (long? SalesSpuId, long? SpuId) ResolveProductIds(IReadOnlyList<SkuInfoDto> skuInfos, bool preferSalesSpu)
    {
        if (skuInfos.Count == 0)
        {
            throw new UserFriendlyException("明细为空, 无法确定产品!");
        }

        long? salesSpuId = FirstSalesSpuId(skuInfos);
        long? spuId = FirstSpuId(skuInfos);

        if (preferSalesSpu)
        {
            return salesSpuId is not null ? (salesSpuId, null) : (null, spuId);
        }

        return spuId is not null ? (null, spuId) : (salesSpuId, null);
    }

    /// <summary>
    /// 取产品摘要: 销售产品优先
    /// </summary>
    /// <param name="salesSpuId">销售产品Id(可空)</param>
    /// <param name="spuId">产品Id(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>产品摘要</returns>
    private async Task<SpuSummaryDto> GetSpuAsync(long? salesSpuId, long? spuId, CancellationToken cancellationToken)
    {
        return salesSpuId is not null
            ? await _skuQueryService.GetSalesSpuSummaryAsync(salesSpuId, cancellationToken)
            : await _skuQueryService.GetSpuSummaryAsync(spuId, cancellationToken);
    }

    /// <summary>
    /// 是否成品
    /// </summary>
    /// <param name="productType">产品类型</param>
    /// <returns>是否成品</returns>
    private static bool IsEndProduct(string? productType)
    {
        return string.Equals(productType, nameof(ProductTypeEnum.EndProduct), StringComparison.Ordinal);
    }

    /// <summary>
    /// 取列表首条的销售产品Id
    /// </summary>
    /// <param name="list">明细行</param>
    /// <returns>销售产品Id, 列表为空返回 null</returns>
    private static long? FirstSalesSpuId(IReadOnlyList<SkuInfoDto> list)
    {
        return list.Count == 0 ? null : list[0].SalesSpuId;
    }

    /// <summary>
    /// 取列表首条的产品Id
    /// </summary>
    /// <param name="list">明细行</param>
    /// <returns>产品Id, 列表为空返回 null</returns>
    private static long? FirstSpuId(IReadOnlyList<SkuInfoDto> list)
    {
        return list.Count == 0 ? null : list[0].SpuId;
    }

    /// <summary>
    /// 按数量口径取数量
    /// </summary>
    /// <param name="skuInfo">明细行</param>
    /// <param name="qtyType">数量口径</param>
    /// <returns>数量, null 视为 0</returns>
    private static double PickQty(SkuInfoDto skuInfo, QtyTypeEnum? qtyType)
    {
        if (qtyType is null)
        {
            return skuInfo.Qty;
        }

        return qtyType.Value switch
        {
            QtyTypeEnum.FreezeQty => skuInfo.FreezeQty ?? 0d,
            QtyTypeEnum.UpperLimitQty => skuInfo.UpperLimitQty ?? 0d,
            QtyTypeEnum.LowerLimitQty => skuInfo.LowerLimitQty ?? 0d,
            QtyTypeEnum.EnterStockQty => skuInfo.EnterStockQty ?? 0d,
            QtyTypeEnum.LeaveStockQty => skuInfo.LeaveStockQty ?? 0d,
            QtyTypeEnum.PurchaseQty => skuInfo.PurchaseQty ?? 0d,
            QtyTypeEnum.ProfitQty => skuInfo.ProfitQty ?? 0d,
            QtyTypeEnum.LossQty => skuInfo.LossQty ?? 0d,
            QtyTypeEnum.DeductQty => skuInfo.DeductQty ?? 0d,
            QtyTypeEnum.CustomizedQty => skuInfo.CustomizedQty ?? 0d,
            QtyTypeEnum.OweQty => skuInfo.OweQty ?? 0d,
            QtyTypeEnum.ActualQty => skuInfo.ActualQty ?? 0d,
            QtyTypeEnum.ReversalQty => skuInfo.ReversalQty ?? 0d,
            QtyTypeEnum.PendingLeaveStockQty => skuInfo.PendingLeaveStockQty ?? 0d,
            QtyTypeEnum.CanLeaveStockQty => skuInfo.CanLeaveStockQty ?? 0d,
            _ => skuInfo.Qty,
        };
    }

    /// <summary>
    /// 属性字典序列化成分组键: 与 Java 侧 TreeMap.toString() 的分组语义一致
    /// </summary>
    /// <param name="attributes">属性字典</param>
    /// <returns>分组键</returns>
    private static string SerializeAttributes(SpecAttributesDto? attributes)
    {
        if (attributes is null)
        {
            return "null";
        }

        SortedDictionary<string, object?> dictionary = new(StringComparer.Ordinal);
        attributes.AppendTo(dictionary);
        return SerializeAttributes(dictionary);
    }

    /// <summary>
    /// 属性字典序列化成分组键: 与 Java 侧 TreeMap.toString() 的分组语义一致
    /// </summary>
    /// <param name="attributes">属性字典</param>
    /// <returns>分组键</returns>
    private static string SerializeAttributes(SortedDictionary<string, object?>? attributes)
    {
        if (attributes is null)
        {
            return "null";
        }

        return "{" + string.Join(", ", attributes.Select(x => x.Key + "=" + (x.Value?.ToString() ?? "null"))) + "}";
    }

    /// <summary>
    /// SPH:CYL 键
    /// </summary>
    /// <param name="sph">球镜度数</param>
    /// <param name="cyl">柱镜度数</param>
    /// <returns>键</returns>
    private static string BuildKey(int sph, int cyl)
    {
        return sph.ToString(CultureInfo.InvariantCulture) + ":" + cyl.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// 读单元格文本: 与 Java 侧 getCellString 语义一致
    /// </summary>
    /// <param name="cell">单元格</param>
    /// <returns>文本</returns>
    private static string GetCellString(ExcelCell cell)
    {
        if (cell.Value is null)
        {
            return string.Empty;
        }

        return cell.Value switch
        {
            bool boolean => boolean.ToString(),
            string text => text,
            IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
            _ => cell.Value.ToString() ?? string.Empty,
        };
    }

    /// <summary>
    /// 取行内最后一个有内容(值或公式)的列号; 无语内容返回 0
    /// </summary>
    /// <param name="row">行</param>
    /// <returns>列号</returns>
    private static int GetLastContentColumn(ExcelRow row)
    {
        return row.Cells
            .Where(cell => cell.Value is not null || cell.Formula is not null)
            .Select(cell => cell.Column)
            .DefaultIfEmpty(0)
            .Max();
    }

    /// <summary>
    /// 对象转字符串
    /// </summary>
    /// <param name="value">值</param>
    /// <returns>字符串, null 返回 null</returns>
    private static string? Str(object? value)
    {
        return value?.ToString();
    }

    /// <summary>
    /// 转 int: 解析失败返回 0
    /// </summary>
    /// <param name="value">值</param>
    /// <returns>整数</returns>
    private static int ToInt(object? value)
    {
        if (value is null)
        {
            return 0;
        }

        if (value is IConvertible convertible and not string)
        {
            try
            {
                return convertible.ToInt32(CultureInfo.InvariantCulture);
            }
            catch (Exception)
            {
                return 0;
            }
        }

        return int.TryParse(value.ToString()?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int result) ? result : 0;
    }

    /// <summary>
    /// 转 double: 解析失败返回 null
    /// </summary>
    /// <param name="value">值</param>
    /// <returns>浮点数</returns>
    private static double? ToDouble(string? value)
    {
        if (value is null)
        {
            return null;
        }

        return double.TryParse(value.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double result) ? result : null;
    }

    /// <summary>
    /// 半成品分组键: 与 Java 侧 record SemiKey 等价
    /// </summary>
    /// <param name="SpuCode">产品代码</param>
    /// <param name="EyeType">眼别</param>
    /// <param name="Diameter">直径</param>
    /// <param name="Base">面弯</param>
    /// <param name="Add">ADD</param>
    private sealed record SemiKey(string? SpuCode, string? EyeType, int Diameter, int Base, int Add);

    /// <summary>
    /// 半成品列定义
    /// </summary>
    /// <param name="Name">列名(与 Java 字段名一致)</param>
    /// <param name="Getter">取值函数</param>
    private sealed record SemiColumn(string Name, Func<SemiProductRangeDto, object?> Getter)
    {
        /// <summary>
        /// 取值
        /// </summary>
        /// <param name="row">数据行</param>
        /// <returns>单元格值</returns>
        public object? GetValue(SemiProductRangeDto row)
        {
            return Getter(row);
        }
    }
}
