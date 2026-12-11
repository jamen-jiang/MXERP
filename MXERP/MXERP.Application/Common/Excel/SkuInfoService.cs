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
        string? sheetName = null,
        QtyTypeEnum qtyType = QtyTypeEnum.Qty,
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
            var workbook = new ExcelWorkbook();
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
        QtyTypeEnum qtyType = QtyTypeEnum.Qty,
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

        List<ExcelSheet> sheets = await WriteEndProductSheetsCoreAsync(
            skuInfos,
            skus,
            defaultSheetName,
            [degreesType],
            isShowEmpty: true,
            qtyType,
            cancellationToken
        );

        return sheets.FirstOrDefault();
    }

    /// <inheritdoc />
    public async Task<List<ExcelSheet>> WriteEndProductSheetsAsync(
        IReadOnlyList<SkuInfoDto> skuInfos,
        string? sheetName = null,
        bool isShowEmpty = true,
        QtyTypeEnum qtyType = QtyTypeEnum.Qty,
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
            [DegreesTypeEnum.FuSan, DegreesTypeEnum.ZhengSan],
            isShowEmpty,
            qtyType,
            cancellationToken
        );
    }

    /// <inheritdoc />
    public async Task<ExcelSheet?> WriteSemiProductSheetAsync(
        IReadOnlyList<SkuInfoDto> skuInfos,
        string? sheetName = null,
        bool isShowEmpty = true,
        QtyTypeEnum qtyType = QtyTypeEnum.Qty,
        CancellationToken cancellationToken = default
    )
    {
        // 按产品分组: SpuId 优先, 空则 SalesSpuId(与明细行自身携带的产品标识一致)
        Dictionary<ProductGroupKey, List<SkuInfoDto>> itemsByProduct = skuInfos
            .GroupBy(x => new ProductGroupKey(x.SpuId is null, x.SpuId ?? x.SalesSpuId!.Value))
            .ToDictionary(x => x.Key, x => x.ToList());

        // 每组加载 SKU 度数区间: 产品组批量一次, 销售产品组逐个
        Dictionary<ProductGroupKey, List<SkuRangeDto>> skusByProduct = [];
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

                var key = new ProductGroupKey(false, sku.SpuId.Value);

                if (!skusByProduct.TryGetValue(key, out List<SkuRangeDto>? list))
                {
                    list = [];
                    skusByProduct[key] = list;
                }

                list.Add(sku);
            }
        }

        foreach (ProductGroupKey key in itemsByProduct.Keys.Where(x => x.IsSales))
        {
            skusByProduct[key] = await _skuQueryService.GetListBySalesSpuIdsAsync(
                key.Id,
                cancellationToken
            );
        }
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

        // 与成品 sheet 一致: 独立建表, 调用方自行 AddSheet 进自己的工作簿
        // 列序 = 属性声明序, 列名 = [ExcelColumn] 标注(见 ToDataTable), 与模板/导入一致
        var sheet = new ExcelSheet(ranges.ToDataTable(), sheetName.IsNullOrWhiteSpace() ? "Sheet" : sheetName);

        return sheet;
    }

    /// <inheritdoc />
    public async Task<List<SkuInfoDto>> ReadRangesExcelAsync(
        Stream stream,
        long? salesSpuId = null,
        long? spuId = null,
        CancellationToken cancellationToken = default
    )
    {
        long? effectiveSalesSpuId = spuId is not null ? null : salesSpuId;
        long? effectiveSpuId = salesSpuId is not null ? null : spuId;
        // 取产品摘要: 销售产品优先
        SpuSummaryDto spu =
            effectiveSalesSpuId is not null
                ? await _skuQueryService.GetSalesSpuSummaryAsync(
                    effectiveSalesSpuId,
                    cancellationToken
                )
                : await _skuQueryService.GetSpuSummaryAsync(effectiveSpuId, cancellationToken);

        return string.Equals(
                spu.ProductType,
                nameof(ProductTypeEnum.EndProduct),
                StringComparison.Ordinal
            )
            ? ReadEndProductRangesExcel(stream, spu.Skus)
            : ReadSemiProductRangesExcel(stream, spu.Skus);
    }

    /// <summary>
    /// 每组固定码聚合(组内两侧 SemiKey 带同一 spuCode), 全局合并去重排序。
    /// </summary>
    private static List<SemiProductRangeDto> BuildSemiRanges(
        Dictionary<ProductGroupKey, List<SkuInfoDto>> itemsByProduct,
        Dictionary<ProductGroupKey, List<SkuRangeDto>> skusByProduct,
        QtyTypeEnum qtyType,
        bool isShowEmpty
    )
    {
        // SKU 度数区间的合法键全集(超区间明细数量不参与输出)
        HashSet<SemiKey> skuKeys = [];
        Dictionary<SemiKey, double> qtyByKey = [];

        foreach ((ProductGroupKey key, List<SkuInfoDto> items) in itemsByProduct)
        {
            List<SkuRangeDto> skus = skusByProduct[key];

            if (skus.Count == 0)
            {
                throw new UserFriendlyException("产品不存在!");
            }

            string spuCode = skus[0].SpuCode ?? string.Empty;

            skuKeys.UnionWith(skus.Select(x => ToSemiKey(spuCode, x.SpecAttributes)));

            foreach (SkuInfoDto x in items)
            {
                SemiKey qtyKey = ToSemiKey(spuCode, x.SpecAttributes);

                qtyByKey[qtyKey] = qtyByKey.GetValueOrDefault(qtyKey) + PickQty(x, qtyType);
            }
        }

        List<SemiProductRangeDto> ranges = [];

        foreach (
            var group in skuKeys
                .OrderBy(x => x.SpuCode, StringComparer.Ordinal)
                .ThenBy(x => x.Diameter)
                .ThenBy(x => x.Base)
                .ThenBy(x => x.Add)
                .Where(x => qtyByKey.GetValueOrDefault(x) > 0d || isShowEmpty)
                .GroupBy(x => (x.SpuCode, x.Diameter, x.Base, x.Add))
        )
        {
            var range = new SemiProductRangeDto()
            {
                SpuCode = group.Key.SpuCode,
                Diameter = group.Key.Diameter,
                Base = group.Key.Base,
                Add = group.Key.Add,
            };

            foreach (SemiKey key in group)
            {
                double qty = qtyByKey.GetValueOrDefault(key);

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

            ranges.Add(range);
        }

        // 半成品合计行: RL / R / L 各自求和, 其余字段留空
        ranges.Add(
            new SemiProductRangeDto
            {
                RlQty = ranges.Sum(x => x.RlQty ?? 0d),
                RQty = ranges.Sum(x => x.RQty ?? 0d),
                LQty = ranges.Sum(x => x.LQty ?? 0d),
            }
        );

        return ranges;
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

        bool bySpu = spuIds.Length > 0;

        List<SkuRangeDto> skus = bySpu
            ? await _skuQueryService.GetListBySpuIdListAsync(spuIds, cancellationToken)
            : await _skuQueryService.GetListBySalesSpuIdListAsync(salesSpuIds, cancellationToken);

        string? code = FirstNonEmpty(
            bySpu ? skus.Select(x => x.SpuCode) : skus.Select(x => x.SalesSpuCode)
        );

        if (code.IsNullOrWhiteSpace())
        {
            code = FirstNonEmpty(
                bySpu
                    ? skuInfos.Select(x => x.SpuCode)
                    : skuInfos.Select(x => x.SalesSpuCode)
            );
        }

        return (skus, code.IsNullOrWhiteSpace() ? "成品" : code);
    }

    /// <summary>
    /// 写入成品 sheet 核心: 按合并后的 Sku 区间与度数类型列表生成 sheet
    /// </summary>
    /// <param name="skuInfos">明细行</param>
    /// <param name="skus">合并后的 Sku 度数区间</param>
    /// <param name="sheetName">sheet 名前缀(可空)</param>
    /// <param name="degreesTypes">度数类型列表</param>
    /// <param name="isShowEmpty">是否生成数量全为 0 的 sheet</param>
    /// <param name="qtyType">数量口径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工作表列表</returns>
    private async Task<List<ExcelSheet>> WriteEndProductSheetsCoreAsync(
        IReadOnlyList<SkuInfoDto> skuInfos,
        IReadOnlyList<SkuRangeDto> skus,
        string? sheetName,
        IReadOnlyList<DegreesTypeEnum> degreesTypes,
        bool isShowEmpty,
        QtyTypeEnum qtyType,
        CancellationToken cancellationToken
    )
    {
        // 1. 直径颜色表: 同一 Size 只认第一条
        List<DiameterDto> diameters = await _diameterQueryService.GetListAsync(cancellationToken);
        Dictionary<int, string> colorBySize = [];

        foreach (DiameterDto diameter in diameters)
        {
            colorBySize.TryAdd(diameter.Size, diameter.Color);
        }

        // 2. 构建成品矩阵: SPH/CYL 区间取自 skus(区间表), 明细按 (SPH, CYL) 分桶取自 skuInfos(明细),
        // 与度数类型无关只算一次; 区间外的明细格静默丢弃(与 Java 侧一致)
        // (区间为空时 min/max 各留 0, 与旧首元素种子语义一致: 会产出 1×1 空 sheet)
        int minSph = skus.Select(x => x.SpecAttributes?.Sph ?? 0).DefaultIfEmpty(0).Min();
        int maxSph = skus.Select(x => x.SpecAttributes?.Sph ?? 0).DefaultIfEmpty(0).Max();
        int minCyl = skus.Select(x => x.SpecAttributes?.Cyl ?? 0).DefaultIfEmpty(0).Min();
        int maxCyl = skus.Select(x => x.SpecAttributes?.Cyl ?? 0).DefaultIfEmpty(0).Max();

        Dictionary<SphCyl, List<SkuInfoDto>> matchedBySphCyl = [];

        foreach (SkuInfoDto skuInfo in skuInfos)
        {
            var key = new SphCyl(skuInfo.SpecAttributes?.Sph ?? 0, skuInfo.SpecAttributes?.Cyl ?? 0);

            if (!matchedBySphCyl.TryGetValue(key, out List<SkuInfoDto>? bucket))
            {
                bucket = [];
                matchedBySphCyl[key] = bucket;
            }

            bucket.Add(skuInfo);
        }

        // 柱镜标题: 全区间(与度数类型无关), 按 |值| 排序(平局负数在前)
        List<int> cylTitles = [];

        for (int cyl = minCyl; cyl <= maxCyl; cyl += DegreesStep)
        {
            cylTitles.Add(cyl);
        }

        cylTitles = cylTitles.OrderBy(Math.Abs).ToList();

        // 3. 按度数类型生成 sheet
        List<ExcelSheet> sheets = [];

        foreach (DegreesTypeEnum degreesType in degreesTypes)
        {
            // 3.1 行标题: 区间内取本度数类型的半边(正散只取 sph>0, 负散只取 sph<=0),
            // 按 |值| 排序(平局负数在前)
            List<int> sphTitles = [];

            for (int sph = minSph; sph <= maxSph; sph += DegreesStep)
            {
                if (degreesType == DegreesTypeEnum.FuSan ? sph > 0 : sph <= 0)
                {
                    sphTitles.Add(sph);
                }
            }

            if (sphTitles.Count == 0)
            {
                continue;
            }

            sphTitles = sphTitles.OrderBy(Math.Abs).ToList();
            string suffix = degreesType.ToSuffix();

            // 3.2 建 sheet + 行标题: A 列从第 2 行起, 末行 Total
            var sheet = new ExcelSheet((sheetName ?? string.Empty) + suffix);
            int rowIndex = 2;

            foreach (int sphTitle in sphTitles)
            {
                sheet.Cell(rowIndex, 1).Value = WriteDegreesTitle("S" + suffix, sphTitle);
                rowIndex++;
            }

            int totalRowIndex = rowIndex;
            int lastDataRowIndex = totalRowIndex - 1;
            sheet.Cell(totalRowIndex, 1).Value = "Total";

            // 3.3 列标题: 第 1 行, A 列 SPH, 末列 Total; 同时写列合计公式
            int columnIndex = 2;
            sheet.Cell(1, 1).Value = "SPH";

            foreach (int cylTitle in cylTitles)
            {
                sheet.Cell(1, columnIndex).Value = WriteDegreesTitle("C", cylTitle);

                string columnLetter = ExcelAddress.GetColumnLetter(columnIndex);
                sheet.Cell(totalRowIndex, columnIndex).Formula = SumFormula(
                    columnLetter + "2",
                    columnLetter + lastDataRowIndex
                );
                columnIndex++;
            }

            sheet.Cell(1, columnIndex).Value = "Total";

            string totalColumnLetter = ExcelAddress.GetColumnLetter(columnIndex - 1);
            sheet.Cell(totalRowIndex, columnIndex).Formula = SumFormula(
                "B2",
                totalColumnLetter + lastDataRowIndex
            );

            // 3.4 数据格 + 行合计: 单遍计算并写入
            double totalQty = 0d;
            string rowColumnLetter = ExcelAddress.GetColumnLetter(cylTitles.Count + 1);

            for (int rowOffset = 0; rowOffset < sphTitles.Count; rowOffset++)
            {
                int sph = sphTitles[rowOffset];
                int rowNumber = rowOffset + 2;

                for (int columnOffset = 0; columnOffset < cylTitles.Count; columnOffset++)
                {
                    ExcelCell cell = sheet.Cell(rowNumber, columnOffset + 2);
                    var key = new SphCyl(sph, cylTitles[columnOffset]);

                    if (
                        !matchedBySphCyl.TryGetValue(key, out List<SkuInfoDto>? matched)
                        || matched.Count == 0
                    )
                    {
                        continue;
                    }

                    // 同 SPH:CYL 可能挂多条不同 SpecAttributes 的明细: 与 Java 侧一致,
                    // 只统计与首条同属性的明细(其余丢弃), 结果依赖明细顺序
                    SpecAttributesDto? firstAttributes = matched[0].SpecAttributes;
                    List<SkuInfoDto> group = matched
                        .Where(x => AreSpecAttributesEqual(x.SpecAttributes, firstAttributes))
                        .ToList();

                    int? size = group
                        .Select(x =>
                            x.OtherAttributes is null
                                ? null
                                : AttributeValueReader.Get(x.OtherAttributes, "Size").ToInt()
                        )
                        .Where(x => x is not null)
                        .Max();

                    double qty = group.Sum(x => PickQty(x, qtyType));
                    string? color = size is null
                        ? null
                        : colorBySize.GetValueOrDefault(size.Value);

                    if (qty != 0d)
                    {
                        cell.Value = qty;
                    }

                    cell.Style.SetBackgroundColor(color);
                    totalQty += qty;
                }

                sheet.Cell(rowNumber, cylTitles.Count + 2).Formula = SumFormula(
                    "B" + rowNumber,
                    rowColumnLetter + rowNumber
                );
            }

            // isShowEmpty=false 时, 总数量<=0 的 sheet 丢弃
            if (!isShowEmpty && totalQty <= 0d)
            {
                continue;
            }

            sheets.Add(sheet);
        }

        return sheets;
    }

    /// <summary>
    /// Excel 转成品明细: 按矩阵反解 (SPH, CYL)
    /// </summary>
    /// <param name="stream">Excel 内容</param>
    /// <param name="skus">Sku 度数区间</param>
    /// <returns>明细行列表</returns>
    private List<SkuInfoDto> ReadEndProductRangesExcel(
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
                        int sphValue = ParseDegreesTitle(sph);
                        int cylValue = ParseDegreesTitle(cyl);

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
    private List<SkuInfoDto> ReadSemiProductRangesExcel(
        Stream stream,
        IReadOnlyList<SkuRangeDto> skus
    )
    {
        try
        {
            ExcelWorkbook workbook = _excelReader.Read(stream);

            // Java 侧只判断第 1 行第 1 列是否为 Diameter; 但它自己导出的模版首列是 SpuCode,
            // 按原逻辑会拒收自己的模版, 这里放宽为「表头行里出现 Diameter 列」
            bool hasDiameterColumn = workbook
                .Sheets.First()
                .Row(1)
                .Cells.Any(cell =>
                    string.Equals(cell.GetString(), "Diameter", StringComparison.Ordinal)
                );

            if (!hasDiameterColumn)
            {
                throw new UserFriendlyException("请导入半成品文件!");
            }

            List<SemiProductRangeDto> semiProductRanges = _excelReader.Read<SemiProductRangeDto>(workbook);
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
                var key = new SemiKey(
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
    /// 按数量口径取数量
    /// </summary>
    /// <param name="skuInfo">明细行</param>
    /// <param name="qtyType">数量口径</param>
    /// <returns>数量, null 视为 0</returns>
    private static double PickQty(SkuInfoDto skuInfo, QtyTypeEnum qtyType)
    {
        return qtyType switch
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
    /// SPH:CYL 组合键
    /// </summary>
    /// <param name="Sph">球镜度数</param>
    /// <param name="Cyl">柱镜度数</param>
    private readonly record struct SphCyl(int Sph, int Cyl);

    /// <summary>
    /// 度数标题写: 前缀 + 三位绝对值(行标题前缀 "S"+度数符号, 列标题前缀 "C")
    /// </summary>
    /// <param name="prefix">前缀</param>
    /// <param name="value">度数值</param>
    /// <returns>标题文本</returns>
    private static string WriteDegreesTitle(string prefix, int value) =>
        prefix + Math.Abs(value).ToString("000");

    /// <summary>
    /// SUM 区间公式: SumFormula("B2", "C9") → "=SUM(B2:C9)"
    /// </summary>
    /// <param name="start">起始单元格</param>
    /// <param name="end">结束单元格</param>
    /// <returns>SUM 公式</returns>
    private static string SumFormula(string start, string end) =>
        "=SUM(" + start + ":" + end + ")";

    /// <summary>
    /// 度数标题读: 跳过前缀解析整数(行标题的正负号跟在 S 后), 解析失败得 0
    /// </summary>
    /// <param name="title">标题文本</param>
    /// <returns>度数值</returns>
    private static int ParseDegreesTitle(string title) =>
        int.TryParse(title[1..], out int value) ? value : 0;

    /// <summary>
    /// 取首个非空白字符串
    /// </summary>
    /// <param name="values">候选值</param>
    /// <returns>首个非空白值, 无则 null</returns>
    private static string? FirstNonEmpty(IEnumerable<string?> values) =>
        values.FirstOrDefault(x => !x.IsNullOrWhiteSpace());

    /// <summary>
    /// 产品分组键: IsSales=true 时 Id 为 SalesSpuId, 否则为 SpuId
    /// </summary>
    /// <param name="IsSales">是否销售产品组</param>
    /// <param name="Id">产品 Id</param>
    private readonly record struct ProductGroupKey(bool IsSales, long Id);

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
    /// 半成品分组键构造: 度数缺省补 0
    /// </summary>
    private static SemiKey ToSemiKey(string spuCode, SpecAttributesDto? spec) =>
        new(spuCode, spec?.EyeType, spec?.Diameter ?? 0, spec?.Base ?? 0, spec?.Add ?? 0);

}
