using MXERP.Application.Common.Attributes;
using MXERP.Application.Common.Contracts;
using MXERP.Application.Diameters.Queries;
using MXERP.Application.Skus.Queries;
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
        IExcelWriter excelWriter
    )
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
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            List<ExcelSheet> sheets = await WriteEndProductSheetsAsync(
                skuInfos,
                sheetName,
                true,
                qtyType,
                cancellationToken
            );
            ExcelWorkbook workbook = new();
            foreach (ExcelSheet sheet in sheets)
            {
                workbook.AddSheet(sheet);
            }

            if (workbook.Sheets.Count == 0)
            {
                workbook.AddSheet("Sheet");
            }

            return _excelWriter.Write(workbook);
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"Excel 生成失败: {exception.Message}");
        }
    }

    /// <inheritdoc />
    public async Task<ExcelSheet?> WriteEndProductSheetAsync(
        IReadOnlyList<SkuInfoDto> skuInfos,
        DegreesTypeEnum degreesType,
        QtyTypeEnum? qtyType,
        CancellationToken cancellationToken = default
    )
    {
        if (skuInfos.Count == 0)
        {
            return null;
        }

        (List<SkuRangeDto> skus, string defaultSheetName) = await ResolveEndProductAsync(
            skuInfos,
            cancellationToken
        );

        Dictionary<int, string> colorBySize = await ResolveDiameterColorsAsync(cancellationToken);
        EndProductMatrix matrix = BuildEndProductMatrix(skuInfos, skus);

        return WriteEndProductSheetInternal(
            matrix,
            colorBySize,
            degreesType,
            defaultSheetName,
            true,
            qtyType
        );
    }

    /// <inheritdoc />
    public async Task<List<ExcelSheet>> WriteEndProductSheetsAsync(
        IReadOnlyList<SkuInfoDto> skuInfos,
        string? sheetName,
        bool isShowEmpty,
        QtyTypeEnum? qtyType,
        CancellationToken cancellationToken = default
    )
    {
        (List<SkuRangeDto> skus, string defaultSheetName) = await ResolveEndProductAsync(
            skuInfos,
            cancellationToken
        );

        return await WriteEndProductSheetsCoreAsync(
            skuInfos,
            skus,
            sheetName.IsNullOrWhiteSpace() ? defaultSheetName : sheetName,
            isShowEmpty,
            qtyType,
            cancellationToken
        );
    }

    /// <inheritdoc />
    public async Task<ExcelSheet> WriteSemiProductSheetAsync(
        IReadOnlyList<SkuInfoDto> skuInfos,
        string? sheetName,
        QtyTypeEnum? qtyType,
        bool isShowEmpty,
        CancellationToken cancellationToken = default
    )
    {
        Dictionary<(bool IsSales, long Id), List<SkuInfoDto>> itemsByProduct = GroupItemsByProduct(
            skuInfos
        );
        Dictionary<(bool IsSales, long Id), List<SkuRangeDto>> skusByProduct =
            await LoadSkuRangesAsync(itemsByProduct, cancellationToken);
        List<SemiProductRangeDto> ranges = BuildSemiRanges(
            itemsByProduct,
            skusByProduct,
            qtyType,
            isShowEmpty
        );

        // 组码非空时作为 sheet 名兜底
        string? firstSpuCode = skusByProduct
            .Values.SelectMany(x => x)
            .Select(x => x.SpuCode)
            .FirstOrDefault(x => !x.IsNullOrWhiteSpace());
        sheetName = sheetName.IsNullOrWhiteSpace() ? firstSpuCode : sheetName;

        // 与成品 sheet 一致: 内部一次性工作簿建表, 调用方自行 AddSheet 进自己的工作簿
        ExcelWorkbook workbook = new();

        return WriteSemiProductSheet(workbook, sheetName, ranges);
    }

    /// <summary>
    /// 按产品分组: SpuId 优先, 空则 SalesSpuId(与明细行自身携带的产品标识一致)。
    /// </summary>
    private static Dictionary<(bool IsSales, long Id), List<SkuInfoDto>> GroupItemsByProduct(
        IReadOnlyList<SkuInfoDto> skuInfos
    )
    {
        if (skuInfos.Count == 0)
        {
            throw new UserFriendlyException("明细为空, 无法确定产品!");
        }

        Dictionary<(bool IsSales, long Id), List<SkuInfoDto>> itemsByProduct = [];

        foreach (SkuInfoDto x in skuInfos)
        {
            (bool IsSales, long Id) key;

            if (x.SpuId is not null)
            {
                key = (false, x.SpuId.Value);
            }
            else if (x.SalesSpuId is not null)
            {
                key = (true, x.SalesSpuId.Value);
            }
            else
            {
                throw new UserFriendlyException("明细缺少产品标识!");
            }

            if (!itemsByProduct.TryGetValue(key, out List<SkuInfoDto>? list))
            {
                list = [];
                itemsByProduct[key] = list;
            }

            list.Add(x);
        }

        return itemsByProduct;
    }

    /// <summary>
    /// 每组加载 SKU 度数区间: 产品组批量一次, 销售产品组逐个。
    /// </summary>
    private async Task<Dictionary<(bool IsSales, long Id), List<SkuRangeDto>>> LoadSkuRangesAsync(
        Dictionary<(bool IsSales, long Id), List<SkuInfoDto>> itemsByProduct,
        CancellationToken cancellationToken
    )
    {
        Dictionary<(bool IsSales, long Id), List<SkuRangeDto>> skusByProduct = [];
        long[] spuIds = [.. itemsByProduct.Keys.Where(x => !x.IsSales).Select(x => x.Id)];

        if (spuIds.Length > 0)
        {
            foreach (
                SkuRangeDto sku in await _skuQueryService.GetListBySpuIdListAsync(
                    spuIds,
                    cancellationToken
                )
            )
            {
                if (sku.SpuId is null)
                {
                    continue;
                }

                (bool IsSales, long Id) key = (false, sku.SpuId.Value);

                if (!skusByProduct.TryGetValue(key, out List<SkuRangeDto>? list))
                {
                    list = [];
                    skusByProduct[key] = list;
                }

                list.Add(sku);
            }
        }

        foreach ((bool IsSales, long Id) key in itemsByProduct.Keys.Where(x => x.IsSales))
        {
            skusByProduct[key] = await _skuQueryService.GetListBySalesSpuIdsAsync(
                key.Id,
                cancellationToken
            );
        }

        return skusByProduct;
    }

    /// <summary>
    /// 每组固定码聚合(组内两侧 SemiKey 带同一 spuCode), 全局合并去重排序。
    /// </summary>
    private static List<SemiProductRangeDto> BuildSemiRanges(
        Dictionary<(bool IsSales, long Id), List<SkuInfoDto>> itemsByProduct,
        Dictionary<(bool IsSales, long Id), List<SkuRangeDto>> skusByProduct,
        QtyTypeEnum? qtyType,
        bool isShowEmpty
    )
    {
        List<SemiKey> distinctKeys = [];
        Dictionary<SemiKey, double> qtyByKey = [];

        foreach (((bool IsSales, long Id) key, List<SkuInfoDto> items) in itemsByProduct)
        {
            List<SkuRangeDto> skus = skusByProduct[key];

            if (skus.Count == 0)
            {
                throw new UserFriendlyException("产品不存在!");
            }

            string spuCode = skus[0].SpuCode ?? string.Empty;

            distinctKeys.AddRange(
                skus.Select(x => new SemiKey(
                    spuCode,
                    x.SpecAttributes?.EyeType,
                    (x.SpecAttributes?.Diameter ?? 0),
                    (x.SpecAttributes?.Base ?? 0),
                    (x.SpecAttributes?.Add ?? 0)
                ))
            );

            foreach (SkuInfoDto x in items)
            {
                SemiKey qtyKey = new(
                    spuCode,
                    x.SpecAttributes?.EyeType,
                    (x.SpecAttributes?.Diameter ?? 0),
                    (x.SpecAttributes?.Base ?? 0),
                    (x.SpecAttributes?.Add ?? 0)
                );

                qtyByKey[qtyKey] = qtyByKey.GetValueOrDefault(qtyKey) + PickQty(x, qtyType);
            }
        }

        distinctKeys =
        [
            .. distinctKeys
                .Distinct()
                .OrderBy(x => x.SpuCode, StringComparer.Ordinal)
                .ThenBy(x => x.Diameter)
                .ThenBy(x => x.Base)
                .ThenBy(x => x.Add),
        ];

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

        return ranges;
    }

    /// <inheritdoc />
    public async Task<List<SkuInfoDto>> ConvertToRangesAsync(
        Stream stream,
        long? salesSpuId,
        long? spuId,
        CancellationToken cancellationToken = default
    )
    {
        long? effectiveSalesSpuId = spuId is not null ? null : salesSpuId;
        long? effectiveSpuId = salesSpuId is not null ? null : spuId;
        SpuSummaryDto spu = await GetSpuAsync(
            effectiveSalesSpuId,
            effectiveSpuId,
            cancellationToken
        );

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
        CancellationToken cancellationToken
    )
    {
        long[] spuIds = [.. skuInfos.Select(x => x.SpuId ?? 0L).Where(x => x > 0L).Distinct()];
        long[] salesSpuIds =
            spuIds.Length == 0
                ? [.. skuInfos.Select(x => x.SalesSpuId ?? 0L).Where(x => x > 0L).Distinct()]
                : [];

        if (spuIds.Length == 0 && salesSpuIds.Length == 0)
        {
            throw new UserFriendlyException("明细为空, 无法确定产品!");
        }

        List<SkuRangeDto> skus =
            spuIds.Length > 0
                ? await _skuQueryService.GetListBySpuIdListAsync(spuIds, cancellationToken)
                : await _skuQueryService.GetListBySalesSpuIdListAsync(
                    salesSpuIds,
                    cancellationToken
                );

        string? code =
            spuIds.Length > 0
                ? skus.Select(x => x.SpuCode).FirstOrDefault(x => !x.IsNullOrWhiteSpace())
                : skus.Select(x => x.SalesSpuCode).FirstOrDefault(x => !x.IsNullOrWhiteSpace());

        if (code.IsNullOrWhiteSpace())
        {
            code =
                spuIds.Length > 0
                    ? skuInfos.Select(x => x.SpuCode).FirstOrDefault(x => !x.IsNullOrWhiteSpace())
                    : skuInfos
                        .Select(x => x.SalesSpuCode)
                        .FirstOrDefault(x => !x.IsNullOrWhiteSpace());
        }

        return (skus, code.IsNullOrWhiteSpace() ? "成品" : code);
    }

    /// <summary>
    /// 写入成品 sheet 核心: 按合并后的 Sku 区间生成负散/正散两张
    /// </summary>
    /// <param name="skuInfos">明细行</param>
    /// <param name="skus">合并后的 Sku 度数区间</param>
    /// <param name="sheetName">sheet 名前缀(可空)</param>
    /// <param name="isShowEmpty">是否生成数量全为 0 的 sheet</param>
    /// <param name="qtyType">数量口径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工作表列表</returns>
    private async Task<List<ExcelSheet>> WriteEndProductSheetsCoreAsync(
        IReadOnlyList<SkuInfoDto> skuInfos,
        IReadOnlyList<SkuRangeDto> skus,
        string? sheetName,
        bool isShowEmpty,
        QtyTypeEnum? qtyType,
        CancellationToken cancellationToken
    )
    {
        Dictionary<int, string> colorBySize = await ResolveDiameterColorsAsync(cancellationToken);
        EndProductMatrix matrix = BuildEndProductMatrix(skuInfos, skus);

        List<ExcelSheet> sheets = [];

        foreach (
            DegreesTypeEnum degreesType in new[] { DegreesTypeEnum.FuSan, DegreesTypeEnum.ZhengSan }
        )
        {
            ExcelSheet? sheet = WriteEndProductSheetInternal(
                matrix,
                colorBySize,
                degreesType,
                sheetName,
                isShowEmpty,
                qtyType
            );

            if (sheet is not null)
            {
                sheets.Add(sheet);
            }
        }

        return sheets;
    }

    /// <summary>
    /// 生成成品 sheet: SPH x CYL 矩阵 + 直径颜色(矩阵与颜色已提前算好, 只按度数类型铺格)
    /// </summary>
    /// <param name="matrix">SPH/CYL 区间 + 明细分桶</param>
    /// <param name="colorBySize">直径颜色表</param>
    /// <param name="degreesType">度数类型(+/- 或 -/-)</param>
    /// <param name="sheetName">sheet 名前缀</param>
    /// <param name="isShowEmpty">是否生成数量全为 0 的 sheet</param>
    /// <param name="qtyType">数量口径</param>
    /// <returns>工作表, 无数据或全 0 返回 null</returns>
    private static ExcelSheet? WriteEndProductSheetInternal(
        EndProductMatrix matrix,
        Dictionary<int, string> colorBySize,
        DegreesTypeEnum degreesType,
        string? sheetName,
        bool isShowEmpty,
        QtyTypeEnum? qtyType
    )
    {
        // 1. 双循环铺格
        List<EndProductDto> cells = [];

        for (int sph = matrix.MinSph; sph <= matrix.MaxSph; sph += DegreesStep)
        {
            // 正散只取 sph>0, 负散只取 sph<=0
            if (
                (sph > 0 && degreesType == DegreesTypeEnum.FuSan)
                || (sph <= 0 && degreesType == DegreesTypeEnum.ZhengSan)
            )
            {
                continue;
            }

            for (int cyl = matrix.MinCyl; cyl <= matrix.MaxCyl; cyl += DegreesStep)
            {
                DegreesTypeEnum cellDegrees = DegreesTypeEnumExtensions.FromSph(sph);

                if (
                    !matrix.MatchedBySphCyl.TryGetValue(
                        new SphCyl(sph, cyl),
                        out List<SkuInfoDto>? matched
                    )
                    || matched.Count == 0
                )
                {
                    cells.Add(new EndProductDto(cellDegrees.ToValue(), sph, cyl, null, null, null));
                    continue;
                }

                // 同 SPH:CYL 下按 SpecAttributes 分组, 只取第一组
                SpecAttributesDto? firstAttributes = matched[0].SpecAttributes;
                List<SkuInfoDto> group = matched
                    .Where(x => AreSpecAttributesEqual(x.SpecAttributes, firstAttributes))
                    .ToList();

                int? size = group
                    .Select(x =>
                        x.OtherAttributes is null
                            ? null
                            : ToNullableInt(AttributeValueReader.Get(x.OtherAttributes, "Size"))
                    )
                    .Where(x => x is not null)
                    .Max();

                double qty = group.Sum(x => PickQty(x, qtyType));
                string? color = size is null ? null : colorBySize.GetValueOrDefault(size.Value);

                cells.Add(new EndProductDto(cellDegrees.ToValue(), sph, cyl, size, color, qty));
            }
        }

        if (cells.Count == 0)
        {
            return null;
        }

        // 2. 单次遍历: 累计数量 + 行/列标题(去重) + 单元格索引
        double totalQty = 0d;
        List<int> sphSeen = [];
        List<int> cylSeen = [];
        HashSet<int> sphSet = [];
        HashSet<int> cylSet = [];
        Dictionary<SphCyl, EndProductDto> productBySphCyl = [];

        foreach (EndProductDto cell in cells)
        {
            totalQty += cell.Qty ?? 0d;

            if (sphSet.Add(cell.Sph))
            {
                sphSeen.Add(cell.Sph);
            }

            if (cylSet.Add(cell.Cyl))
            {
                cylSeen.Add(cell.Cyl);
            }

            productBySphCyl.TryAdd(new SphCyl(cell.Sph, cell.Cyl), cell);
        }

        if (!isShowEmpty && totalQty <= 0d)
        {
            return null;
        }

        List<int> sphTitles = sphSeen.OrderBy(Math.Abs).ToList();
        List<int> cylTitles = cylSeen.OrderBy(Math.Abs).ToList();
        string degrees = degreesType.ToSuffix();

        // 3. 建 sheet
        ExcelWorkbook workbook = new();
        ExcelSheet sheet = workbook.AddSheet((sheetName ?? string.Empty) + degrees);
        // 4. 行标题: A 列从第 2 行起, 末行 Total
        int rowIndex = 2;

        foreach (int sphTitle in sphTitles)
        {
            sheet.Cell(rowIndex, 1).Value = "S" + degrees + Math.Abs(sphTitle).ToString("000");
            rowIndex++;
        }

        int totalRowIndex = rowIndex;
        int lastDataRowIndex = totalRowIndex - 1;
        sheet.Cell(totalRowIndex, 1).Value = "Total";

        // 5. 列标题: 第 1 行, A 列 SPH, 末列 Total; 同时写合计公式
        int columnIndex = 2;
        sheet.Cell(1, 1).Value = "SPH";

        foreach (int cylTitle in cylTitles)
        {
            sheet.Cell(1, columnIndex).Value = "C" + Math.Abs(cylTitle).ToString("000");

            string columnLetter = ExcelAddress.GetColumnLetter(columnIndex);
            ExcelCell totalCell = sheet.Cell(totalRowIndex, columnIndex);
            totalCell.Formula =
                "=SUM(" + columnLetter + "2:" + columnLetter + lastDataRowIndex.ToString() + ")";
            columnIndex++;
        }

        sheet.Cell(1, columnIndex).Value = "Total";

        string totalColumnLetter = ExcelAddress.GetColumnLetter(columnIndex - 1);
        ExcelCell cornerTotalCell = sheet.Cell(totalRowIndex, columnIndex);
        cornerTotalCell.Formula =
            "=SUM(B2:" + totalColumnLetter + lastDataRowIndex.ToString() + ")";

        // 6. 数据格 + 行合计
        for (int rowOffset = 0; rowOffset < sphTitles.Count; rowOffset++)
        {
            int sph = sphTitles[rowOffset];
            int rowNumber = rowOffset + 2;

            for (int columnOffset = 0; columnOffset < cylTitles.Count; columnOffset++)
            {
                ExcelCell cell = sheet.Cell(rowNumber, columnOffset + 2);

                if (
                    !productBySphCyl.TryGetValue(
                        new SphCyl(sph, cylTitles[columnOffset]),
                        out EndProductDto? product
                    )
                )
                {
                    continue;
                }

                if (product.Qty is not null && product.Qty.Value != 0d)
                {
                    cell.Value = product.Qty.Value;
                }

                cell.Style.SetBackgroundColor(product.Color);
            }

            string rowColumnLetter = ExcelAddress.GetColumnLetter(cylTitles.Count + 1);
            ExcelCell rowTotalCell = sheet.Cell(rowNumber, cylTitles.Count + 2);
            rowTotalCell.Formula =
                "=SUM(B"
                + rowNumber.ToString()
                + ":"
                + rowColumnLetter
                + rowNumber.ToString()
                + ")";
        }

        return sheet;
    }

    /// <summary>
    /// 写半成品 sheet: 表头取列名, 数据按列顺序逐格写
    /// </summary>
    /// <param name="workbook">工作簿</param>
    /// <param name="sheetName">sheet 名(空则用 Sheet)</param>
    /// <param name="rows">数据行</param>
    /// <returns>工作表</returns>
    private static ExcelSheet WriteSemiProductSheet(
        ExcelWorkbook workbook,
        string? sheetName,
        IReadOnlyList<SemiProductRangeDto> rows
    )
    {
        ExcelSheet sheet = workbook.AddSheet(sheetName.IsNullOrWhiteSpace() ? "Sheet" : sheetName);
        // 列顺序与 SemiProductRangeDto 字段声明顺序一致
        List<SemiColumn> columns =
        [
            new SemiColumn("SpuCode", x => x.SpuCode),
            new SemiColumn("Diameter", x => x.Diameter),
            new SemiColumn("Base", x => x.Base),
            new SemiColumn("Add", x => x.Add),
            new SemiColumn("RLQty", x => x.RlQty),
            new SemiColumn("RQty", x => x.RQty),
            new SemiColumn("LQty", x => x.LQty),
        ];
        const int headerRow = 1;

        for (int index = 0; index < columns.Count; index++)
        {
            sheet.Cell(headerRow, index + 1).Value = columns[index].Name;
        }

        for (int rowIndex = 0; rowIndex < rows.Count; rowIndex++)
        {
            SemiProductRangeDto row = rows[rowIndex];
            int rowNumber = headerRow + 1 + rowIndex;

            for (int index = 0; index < columns.Count; index++)
            {
                ExcelCell cell = sheet.Cell(rowNumber, index + 1);
                cell.Value = columns[index].GetValue(row);
            }
        }

        return sheet;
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
    private List<SkuInfoDto> ConvertToEndProductRanges(
        Stream stream,
        IReadOnlyList<SkuRangeDto> skus
    )
    {
        try
        {
            ExcelWorkbook workbook = _excelReader.Read(stream);
            ExcelSheet firstSheet = workbook.Sheets.First();
            // 新导出表头在第 1 行; 兼容旧导出表头在第 2 行的文件
            int headerRow =
                string.Equals(firstSheet.Cell(1, 1).GetString(), "SPH", StringComparison.Ordinal)
                    ? 1
                : string.Equals(firstSheet.Cell(2, 1).GetString(), "SPH", StringComparison.Ordinal)
                    ? 2
                : 0;

            if (headerRow == 0)
            {
                throw new UserFriendlyException("请导入成品文件!");
            }

            // 按 SPH:CYL 建索引: 保留首个命中
            Dictionary<SphCyl, SkuRangeDto> skuBySphCyl = [];

            foreach (SkuRangeDto sku in skus)
            {
                skuBySphCyl.TryAdd(
                    new SphCyl(sku.SpecAttributes?.Sph ?? 0, sku.SpecAttributes?.Cyl ?? 0),
                    sku
                );
            }

            List<SkuInfoDto> skuInfos = [];

            foreach (ExcelSheet sheet in workbook.Sheets)
            {
                if (sheet.Row(headerRow).IsEmpty())
                {
                    continue;
                }

                int cellCount = sheet.Row(headerRow).LastColumnNumber;
                int rowCount = sheet.LastRowNumber;

                for (int column = 2; column <= cellCount; column++)
                {
                    string cyl = sheet.Cell(headerRow, column).GetString();

                    if (string.Equals(cyl, "Total", StringComparison.Ordinal))
                    {
                        break;
                    }

                    for (int row = headerRow + 1; row <= rowCount; row++)
                    {
                        string sph = sheet.Cell(row, 1).GetString();

                        if (string.Equals(sph, "Total", StringComparison.Ordinal))
                        {
                            break;
                        }

                        if (sph.Length == 0)
                        {
                            continue;
                        }

                        double qty = sheet
                            .Cell(row, column)
                            .TryGetValue<double>(out double qtyValue)
                            ? qtyValue
                            : 0d;
                        int sphValue = int.TryParse(sph[1..], out int parsedSph) ? parsedSph : 0;
                        int cylValue = int.TryParse(cyl[1..], out int parsedCyl) ? parsedCyl : 0;

                        if (cylValue > 0)
                        {
                            cylValue = -cylValue;
                        }

                        if (
                            skuBySphCyl.TryGetValue(
                                new SphCyl(sphValue, cylValue),
                                out SkuRangeDto? sku
                            )
                        )
                        {
                            skuInfos.Add(BuildSkuInfoDto(sku, qty));
                        }
                    }
                }
            }

            return skuInfos;
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"Excel 解析失败: {exception.Message}");
        }
    }

    /// <summary>
    /// Excel 转半成品明细: 按 (Diameter, Base, Add) 与眼别匹配回 Sku
    /// </summary>
    /// <param name="stream">Excel 内容</param>
    /// <param name="skus">Sku 度数区间</param>
    /// <returns>明细行列表</returns>
    private List<SkuInfoDto> ConvertToSemiProductRanges(
        Stream stream,
        IReadOnlyList<SkuRangeDto> skus
    )
    {
        try
        {
            using var buffer = new MemoryStream();
            stream.CopyTo(buffer);
            byte[] bytes = buffer.ToArray();

            ExcelWorkbook probe = _excelReader.Read(new MemoryStream(bytes));

            // Java 侧只判断第 1 行第 1 列是否为 Diameter; 但它自己导出的模版首列是 SpuCode,
            // 按原逻辑会拒收自己的模版, 这里放宽为「表头行里出现 Diameter 列」
            bool hasDiameterColumn = probe
                .Sheets.First()
                .Row(1)
                .Cells.Any(cell =>
                    string.Equals(cell.GetString(), "Diameter", StringComparison.Ordinal)
                );

            if (!hasDiameterColumn)
            {
                throw new UserFriendlyException("请导入半成品文件!");
            }

            List<SemiProductRangeDto> semiProductRanges = _excelReader.Read<SemiProductRangeDto>(
                new MemoryStream(bytes)
            );
            List<SemiKey> distinctKeys = skus.Select(x => new SemiKey(
                    null,
                    null,
                    (x.SpecAttributes?.Diameter ?? 0),
                    (x.SpecAttributes?.Base ?? 0),
                    (x.SpecAttributes?.Add ?? 0)
                ))
                .Distinct()
                .OrderBy(x => x.Diameter)
                .ThenBy(x => x.Base)
                .ThenBy(x => x.Add)
                .ToList();

            Dictionary<SemiKey, SemiProductRangeDto> rowByKey = [];

            foreach (SemiProductRangeDto row in semiProductRanges)
            {
                rowByKey.TryAdd(
                    new SemiKey(null, null, row.Diameter ?? 0, row.Base ?? 0, row.Add ?? 0),
                    row
                );
            }

            Dictionary<SemiKey, List<SkuRangeDto>> skusByKey = [];

            foreach (SkuRangeDto sku in skus)
            {
                SemiKey key = new(
                    null,
                    null,
                    (sku.SpecAttributes?.Diameter ?? 0),
                    (sku.SpecAttributes?.Base ?? 0),
                    (sku.SpecAttributes?.Add ?? 0)
                );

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
                if (
                    !rowByKey.TryGetValue(
                        new SemiKey(null, null, key.Diameter, key.Base, key.Add),
                        out SemiProductRangeDto? row
                    )
                )
                {
                    continue;
                }

                List<SkuRangeDto> query =
                    skusByKey.GetValueOrDefault(
                        new SemiKey(null, null, row.Diameter ?? 0, row.Base ?? 0, row.Add ?? 0)
                    ) ?? [];

                AddSemiResponse(ranges, query, EyeTypeEnum.RL, row.RlQty);
                AddSemiResponse(ranges, query, EyeTypeEnum.R, row.RQty);
                AddSemiResponse(ranges, query, EyeTypeEnum.L, row.LQty);
            }

            return ranges;
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"Excel 解析失败: {exception.Message}");
        }
    }

    /// <summary>
    /// 按眼别把一条半成品行转成明细并加入结果
    /// </summary>
    /// <param name="ranges">结果列表</param>
    /// <param name="query">该 (Diameter, Base, Add) 下的 Sku 列表</param>
    /// <param name="eyeType">眼别</param>
    /// <param name="qty">数量, null 或 0 跳过</param>
    private static void AddSemiResponse(
        List<SkuInfoDto> ranges,
        List<SkuRangeDto> query,
        EyeTypeEnum eyeType,
        double? qty
    )
    {
        if (qty is null || qty.Value == 0d)
        {
            return;
        }

        string eyeTypeName = eyeType.ToString();

        // 注意: 不能写 nameof(eyeType), 那会得到参数名 "eyeType" 而不是枚举值 RL/R/L
        SkuRangeDto? sku = query.FirstOrDefault(x =>
            string.Equals(x.SpecAttributes?.EyeType, eyeTypeName, StringComparison.Ordinal)
        );

        if (sku is null)
        {
            return;
        }

        ranges.Add(BuildSkuInfoDto(sku, qty.Value));
    }

    /// <summary>
    /// Sku 区间转明细: SpecAttributes 用 SpecAttributes 回填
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
            SpecAttributes = sku.SpecAttributes,
        };
    }

    /// <summary>
    /// 取产品摘要: 销售产品优先
    /// </summary>
    /// <param name="salesSpuId">销售产品Id(可空)</param>
    /// <param name="spuId">产品Id(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>产品摘要</returns>
    private async Task<SpuSummaryDto> GetSpuAsync(
        long? salesSpuId,
        long? spuId,
        CancellationToken cancellationToken
    )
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
        return string.Equals(
            productType,
            nameof(ProductTypeEnum.EndProduct),
            StringComparison.Ordinal
        );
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
    /// 属性是否相等(与序列化分组键同语义: 空字段不参与比较)
    /// </summary>
    /// <param name="left">左值</param>
    /// <param name="right">右值</param>
    /// <returns>相等返回 true</returns>
    private static bool AreSpecAttributesEqual(SpecAttributesDto? left, SpecAttributesDto? right)
    {
        if (ReferenceEquals(left, right))
        {
            return true;
        }

        if (left is null || right is null)
        {
            return false;
        }

        return left.Sph == right.Sph
            && left.Cyl == right.Cyl
            && string.Equals(left.EyeType, right.EyeType, StringComparison.Ordinal)
            && left.Diameter == right.Diameter
            && left.Base == right.Base
            && left.Add == right.Add;
    }

    /// <summary>
    /// 直径颜色表: 同一 Size 只认第一条
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>Size → 颜色</returns>
    private async Task<Dictionary<int, string>> ResolveDiameterColorsAsync(
        CancellationToken cancellationToken
    )
    {
        List<DiameterDto> diameters = await _diameterQueryService.GetListAsync(cancellationToken);
        Dictionary<int, string> colorBySize = [];

        foreach (DiameterDto diameter in diameters)
        {
            colorBySize.TryAdd(diameter.Size, diameter.Color);
        }

        return colorBySize;
    }

    /// <summary>
    /// 构建成品矩阵: SPH/CYL 区间 + 明细按 (SPH, CYL) 分桶, 与度数类型无关, 只算一次
    /// </summary>
    /// <param name="skuInfos">明细行</param>
    /// <param name="skus">Sku 度数区间</param>
    /// <returns>成品矩阵</returns>
    private static EndProductMatrix BuildEndProductMatrix(
        IReadOnlyList<SkuInfoDto> skuInfos,
        IReadOnlyList<SkuRangeDto> skus
    )
    {
        int minSph = 0;
        int maxSph = 0;
        int minCyl = 0;
        int maxCyl = 0;
        bool isFirst = true;

        foreach (SkuRangeDto sku in skus)
        {
            int sph = sku.SpecAttributes?.Sph ?? 0;
            int cyl = sku.SpecAttributes?.Cyl ?? 0;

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

        Dictionary<SphCyl, List<SkuInfoDto>> matchedBySphCyl = [];

        foreach (SkuInfoDto skuInfo in skuInfos)
        {
            SphCyl key = new(skuInfo.SpecAttributes?.Sph ?? 0, skuInfo.SpecAttributes?.Cyl ?? 0);

            if (!matchedBySphCyl.TryGetValue(key, out List<SkuInfoDto>? bucket))
            {
                bucket = [];
                matchedBySphCyl[key] = bucket;
            }

            bucket.Add(skuInfo);
        }

        return new EndProductMatrix(minSph, maxSph, minCyl, maxCyl, matchedBySphCyl);
    }

    /// <summary>
    /// SPH:CYL 组合键
    /// </summary>
    /// <param name="Sph">球镜度数</param>
    /// <param name="Cyl">柱镜度数</param>
    private readonly record struct SphCyl(int Sph, int Cyl);

    /// <summary>
    /// 成品矩阵: SPH/CYL 区间 + 明细分桶
    /// </summary>
    /// <param name="MinSph">最小球镜</param>
    /// <param name="MaxSph">最大球镜</param>
    /// <param name="MinCyl">最小柱镜</param>
    /// <param name="MaxCyl">最大柱镜</param>
    /// <param name="MatchedBySphCyl">(SPH, CYL) → 明细行</param>
    private readonly record struct EndProductMatrix(
        int MinSph,
        int MaxSph,
        int MinCyl,
        int MaxCyl,
        Dictionary<SphCyl, List<SkuInfoDto>> MatchedBySphCyl
    );

    /// <summary>
    /// 转可空整数: 取不到或解析失败返回 null
    /// </summary>
    /// <param name="value">值</param>
    /// <returns>整数</returns>
    private static int? ToNullableInt(object? value)
    {
        if (value is null)
        {
            return null;
        }

        if (value is int intValue)
        {
            return intValue;
        }

        if (value is double doubleValue)
        {
            return (int)Math.Round(doubleValue, MidpointRounding.AwayFromZero);
        }

        string text = value.ToString() ?? string.Empty;
        if (int.TryParse(text, out int parsed))
        {
            return parsed;
        }

        return double.TryParse(text, out double parsedDouble)
            ? (int)Math.Round(parsedDouble, MidpointRounding.AwayFromZero)
            : null;
    }

    /// <summary>
    /// 半成品分组键: 与 Java 侧 record SemiKey 等价
    /// </summary>
    /// <param name="SpuCode">产品代码</param>
    /// <param name="EyeType">眼别</param>
    /// <param name="Diameter">直径</param>
    /// <param name="Base">面弯</param>
    /// <param name="Add">ADD</param>
    private sealed record SemiKey(
        string? SpuCode,
        string? EyeType,
        int Diameter,
        int Base,
        int Add
    );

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
