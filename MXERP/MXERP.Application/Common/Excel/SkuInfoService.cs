using MXERP.Application.Common.Attributes;
using MXERP.Application.Common.Dtos;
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
public sealed class SkuInfoService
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

    /// <summary>
    /// 生成范围 Excel(新建工作簿): 对应 Java 侧 generateEndProductExcel 等; 按产品类型自动分流成品/半成品, 多产品按 SpuId 优先合并, sheet 名取首个产品代码
    /// </summary>
    /// <param name="skuInfos">明细行, 产品归属从行内 SalesSpuId/SpuId 推导</param>
    /// <param name="qtyType">数量口径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>.xlsx 字节内容</returns>
    public async Task<byte[]> WriteExcelAsync(
        IReadOnlyList<SkuInfoDto> skuInfos,
        QtyTypeEnum qtyType = QtyTypeEnum.Qty,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            List<ExcelSheet> sheets = await WriteSheetsAsync(
                skuInfos,
                isShowEmpty: true,
                qtyType: qtyType,
                cancellationToken: cancellationToken
            );

            return WriteWorkbook(sheets);
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"Excel 生成失败: {exception.Message}");
        }
    }

    /// <summary>
    /// 按产品Id生成范围 Excel(新建工作簿): 不含明细, 按产品类型生成全 0 模板
    /// </summary>
    /// <param name="spuId">产品Id(可空, 优先)</param>
    /// <param name="salesSpuId">销售产品Id(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>.xlsx 字节内容</returns>
    public async Task<byte[]> WriteExcelAsync(
        long? spuId = null,
        long? salesSpuId = null,
        CancellationToken cancellationToken = default
    )
    {
        try
        {
            List<ExcelSheet> sheets = await WriteSheetsAsync(spuId, salesSpuId, cancellationToken);

            return WriteWorkbook(sheets);
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"Excel 生成失败: {exception.Message}");
        }
    }

    /// <summary>
    /// 按产品Id生成工作表: 不含明细, 按产品类型生成全 0 模板
    /// </summary>
    /// <param name="spuId">产品Id(可空, 优先)</param>
    /// <param name="salesSpuId">销售产品Id(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工作表列表</returns>
    public async Task<List<ExcelSheet>> WriteSheetsAsync(
        long? spuId = null,
        long? salesSpuId = null,
        CancellationToken cancellationToken = default
    )
    {
        bool bySpu = spuId.HasValue;
        long[] spuIds = bySpu ? [spuId.GetValueOrDefault()] : [];
        long[] salesSpuIds = !bySpu && salesSpuId.HasValue ? [salesSpuId.GetValueOrDefault()] : [];

        if (spuIds.Length == 0 && salesSpuIds.Length == 0)
        {
            throw new UserFriendlyException("产品Id不能为空!");
        }

        List<SkuRangeDto> skuRanges = await GetSkuRangesAsync(
            spuIds,
            salesSpuIds,
            cancellationToken
        );

        if (
            string.Equals(
                skuRanges.FirstOrDefault()?.ProductType,
                nameof(ProductTypeEnum.SemiProduct),
                StringComparison.Ordinal
            )
        )
        {
            List<(int Diameter, int Base, int Add)> keys =
            [
                .. skuRanges
                    .Select(x =>
                        (
                            Diameter: x.SpecAttributes?.Diameter ?? 0,
                            Base: x.SpecAttributes?.Base ?? 0,
                            Add: x.SpecAttributes?.Add ?? 0
                        )
                    )
                    .Distinct()
                    .OrderBy(x => x.Diameter)
                    .ThenBy(x => x.Base)
                    .ThenBy(x => x.Add),
            ];

            List<SemiProductRangeDto> ranges =
            [
                .. keys.Select(x => new SemiProductRangeDto
                {
                    Diameter = x.Diameter,
                    Base = x.Base,
                    Add = x.Add,
                    RlQty = null,
                    RQty = null,
                    LQty = null,
                }),
            ];

            return [new ExcelSheet(ranges.ToDataTable()) { AutoWidth = true }];
        }

        return await BuildEndProductSheetsAsync(
            skuInfos: [],
            skuRanges: skuRanges,
            sheetName: null,
            isShowEmpty: true,
            qtyType: QtyTypeEnum.Qty,
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// 把工作表列表打包成工作簿字节
    /// </summary>
    /// <param name="sheets">工作表列表</param>
    /// <returns>.xlsx 字节内容</returns>
    private byte[] WriteWorkbook(List<ExcelSheet> sheets)
    {
        var workbook = new ExcelWorkbook();
        foreach (ExcelSheet sheet in sheets)
        {
            workbook.AddSheet(sheet);
        }

        return _excelWriter.Write(workbook);
    }

    /// <summary>
    /// 写入成品 sheet(负散 + 正散两张), 产品归属从明细行内推导; 多产品时按 SpuId 优先合并 Sku 区间
    /// </summary>
    /// <param name="skuInfos">明细行</param>
    /// <param name="sheetName">sheet 名前缀(可空, 缺省取首个产品代码)</param>
    /// <param name="isShowEmpty">是否生成数量全为 0 的 sheet</param>
    /// <param name="qtyType">数量口径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工作表列表, 非成品返回空列表</returns>
    public async Task<List<ExcelSheet>> WriteSheetsAsync(
        IReadOnlyList<SkuInfoDto> skuInfos,
        string? sheetName = null,
        bool isShowEmpty = true,
        QtyTypeEnum qtyType = QtyTypeEnum.Qty,
        CancellationToken cancellationToken = default
    )
    {
        if (skuInfos.Count == 0)
        {
            return [];
        }

        if (skuInfos.Any(x => x.SpuId is null && x.SalesSpuId is null))
        {
            throw new UserFriendlyException("明细行缺少产品标识!");
        }

        // 加载: 产品/销售产品各批量一次, 行内 SpuId 优先, 为空则该行回退 SalesSpuId
        long[] spuIds = [.. skuInfos.Select(x => x.SpuId).OfType<long>().Distinct()];
        long[] salesSpuIds =
        [
            .. skuInfos
                .Where(x => x.SpuId is null)
                .Select(x => x.SalesSpuId)
                .OfType<long>()
                .Distinct(),
        ];

        List<SkuRangeDto> skuRanges = await GetSkuRangesAsync(
            spuIds,
            salesSpuIds,
            cancellationToken
        );

        // 按区间首个产品的类型分流: 半成品走聚合表, 其余(含无区间数据)走成品矩阵
        if (
            string.Equals(
                skuRanges.FirstOrDefault()?.ProductType,
                nameof(ProductTypeEnum.SemiProduct),
                StringComparison.Ordinal
            )
        )
        {
            ExcelSheet? sheet = BuildSemiProductSheet(
                skuInfos,
                skuRanges,
                sheetName,
                isShowEmpty,
                qtyType
            );

            return sheet is null ? [] : [sheet];
        }

        return await BuildEndProductSheetsAsync(
            skuInfos,
            skuRanges,
            sheetName,
            isShowEmpty,
            qtyType,
            cancellationToken
        );
    }

    /// <summary>
    /// 生成半成品 sheet: 区间行驱动, 按产品代码 + (直径, 面弯, ADD) 汇总, 眼别路由到 R/L/RL 三列
    /// </summary>
    /// <param name="skuInfos">明细行</param>
    /// <param name="skuRanges">按产品/销售产品查到的区间</param>
    /// <param name="sheetName">sheet 名(可空, 缺省取首个产品代码)</param>
    /// <param name="isShowEmpty">是否显示数量为 0 的行</param>
    /// <param name="qtyType">数量口径</param>
    /// <returns>工作表</returns>
    private static ExcelSheet BuildSemiProductSheet(
        IReadOnlyList<SkuInfoDto> skuInfos,
        IReadOnlyList<SkuRangeDto> skuRanges,
        string? sheetName,
        bool isShowEmpty,
        QtyTypeEnum qtyType
    )
    {
        Dictionary<long, string> spuCodeBySpuId = skuRanges
            .Where(x => x.SpuId is not null)
            .GroupBy(x => x.SpuId!.Value)
            .ToDictionary(
                x => x.Key,
                x => x.First().SpuCode ?? x.First().SalesSpuCode ?? string.Empty
            );
        Dictionary<long, string> spuCodeBySalesSpuId = skuRanges
            .Where(x => x.SalesSpuId is not null)
            .GroupBy(x => x.SalesSpuId!.Value)
            .ToDictionary(
                x => x.Key,
                x => x.First().SpuCode ?? x.First().SalesSpuCode ?? string.Empty
            );

        static (string SpuCode, string? EyeType, int Diameter, int Base, int Add) ToSemiKey(
            string spuCode,
            SpecAttributesDto? spec
        ) => (spuCode, spec?.EyeType, spec?.Diameter ?? 0, spec?.Base ?? 0, spec?.Add ?? 0);

        // 2. 聚合: 明细按所属产品代码与规格键累加(超区间的键没人读, 自然无效)
        Dictionary<
            (string SpuCode, string? EyeType, int Diameter, int Base, int Add),
            double
        > qtyByKey = [];

        foreach (SkuInfoDto skuInfo in skuInfos)
        {
            string? spuCode = skuInfo.SpuId is long spuId
                ? spuCodeBySpuId.GetValueOrDefault(spuId)
                : spuCodeBySalesSpuId.GetValueOrDefault(skuInfo.SalesSpuId!.Value);

            if (spuCode is null)
            {
                throw new UserFriendlyException(
                    $"产品不存在! Id:{skuInfo.SpuId ?? skuInfo.SalesSpuId}"
                );
            }

            var key = ToSemiKey(spuCode, skuInfo.SpecAttributes);
            qtyByKey[key] = qtyByKey.GetValueOrDefault(key) + PickQty(skuInfo, qtyType);
        }

        // 3. 出行: 区间行驱动(合法键全集), 按(码, 直径, 面弯, ADD)分组, 眼别路由到 R/L/RL 三列
        List<SemiProductRangeDto> ranges = [];

        foreach (
            var group in skuRanges
                .Select(x =>
                    ToSemiKey(x.SpuCode ?? x.SalesSpuCode ?? string.Empty, x.SpecAttributes)
                )
                .Distinct()
                .Where(key => isShowEmpty || qtyByKey.GetValueOrDefault(key) != 0)
                .OrderBy(key => key.SpuCode, StringComparer.Ordinal)
                .ThenBy(key => key.Diameter)
                .ThenBy(key => key.Base)
                .ThenBy(key => key.Add)
                .GroupBy(key => (key.SpuCode, key.Diameter, key.Base, key.Add))
        )
        {
            var range = new SemiProductRangeDto()
            {
                SpuCode = group.Key.SpuCode,
                Diameter = group.Key.Diameter,
                Base = group.Key.Base,
                Add = group.Key.Add,
            };

            foreach (var key in group)
            {
                double qty = qtyByKey.GetValueOrDefault(key);

                if (string.Equals(key.EyeType, nameof(EyeTypeEnum.R), StringComparison.Ordinal))
                {
                    range.RQty = qty;
                }
                else if (
                    string.Equals(key.EyeType, nameof(EyeTypeEnum.L), StringComparison.Ordinal)
                )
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

        // 4. 合计行: RL / R / L 各自求和, 其余字段留空
        double totalRlQty = ranges.Sum(x => x.RlQty ?? 0);
        double totalRQty = ranges.Sum(x => x.RQty ?? 0);
        double totalLQty = ranges.Sum(x => x.LQty ?? 0);

        ranges.Add(
            new SemiProductRangeDto
            {
                RlQty = totalRlQty,
                RQty = totalRQty,
                LQty = totalLQty,
            }
        );

        // 5. 命名建表: 组码非空时作为 sheet 名兜底
        string? firstSpuCode = skuRanges
            .Select(x => x.SpuCode ?? x.SalesSpuCode)
            .FirstOrDefault(x => !x.IsNullOrWhiteSpace());
        sheetName = sheetName.IsNullOrWhiteSpace() ? firstSpuCode : sheetName;

        // 与成品 sheet 一致: 独立建表, 调用方自行 AddSheet 进自己的工作簿
        // 列序 = 属性声明序, 列名 = [ExcelColumn] 标注(见 ToDataTable), 与模板/导入一致
        var sheet = new ExcelSheet(
            ranges.ToDataTable(),
            sheetName.IsNullOrWhiteSpace() ? "Sheet" : sheetName
        );

        return sheet;
    }

    /// <summary>
    /// Excel 转成品/半成品明细: 对应 Java 侧 convertToRanges
    /// </summary>
    /// <param name="stream">Excel 内容</param>
    /// <param name="salesSpuId">销售产品Id(可空)</param>
    /// <param name="spuId">产品Id(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>明细行列表</returns>
    public async Task<List<SkuInfoDto>> ReadExcelAsync(
        Stream stream,
        long? salesSpuId = null,
        long? spuId = null,
        CancellationToken cancellationToken = default
    )
    {
        long? effectiveSalesSpuId = spuId is not null ? null : salesSpuId;
        long? effectiveSpuId = salesSpuId is not null ? null : spuId;

        if (effectiveSalesSpuId is null && effectiveSpuId is null)
        {
            throw new UserFriendlyException("产品不存在!");
        }

        List<SkuRangeDto> skus = await GetSkuRangesAsync(
            effectiveSpuId is null ? [] : [effectiveSpuId.Value],
            effectiveSalesSpuId is null ? [] : [effectiveSalesSpuId.Value],
            cancellationToken
        );

        return string.Equals(
            skus.FirstOrDefault()?.ProductType,
            nameof(ProductTypeEnum.EndProduct),
            StringComparison.Ordinal
        )
            ? ReadEndProductRangesExcel(stream, skus)
            : ReadSemiProductRangesExcel(stream, skus);
    }

    /// <summary>
    /// 按产品Id或销售产品Id批量取 Sku 度数区间
    /// </summary>
    /// <param name="spuIds">产品Id集合</param>
    /// <param name="salesSpuIds">销售产品Id集合</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>Sku 区间列表</returns>
    private async Task<List<SkuRangeDto>> GetSkuRangesAsync(
        IReadOnlyList<long> spuIds,
        IReadOnlyList<long> salesSpuIds,
        CancellationToken cancellationToken = default
    )
    {
        List<SkuRangeDto> skus = [];

        if (spuIds.Count > 0)
        {
            skus.AddRange(
                await _skuQueryService.GetSkuRangesBySpuIdsAsync(spuIds, cancellationToken)
            );
        }

        if (salesSpuIds.Count > 0)
        {
            skus.AddRange(
                await _skuQueryService.GetSkuRangeBySalesSpuIdsAsync(salesSpuIds, cancellationToken)
            );
        }

        return skus;
    }

    /// <summary>
    /// 生成成品矩阵 sheet: SPH 为行、CYL 为列, 负散 + 正散最多两张
    /// </summary>
    /// <param name="skuInfos">明细行</param>
    /// <param name="skuRanges">合并后的区间</param>
    /// <param name="sheetName">sheet 名(可空, 缺省取首个产品代码)</param>
    /// <param name="isShowEmpty">是否生成数量全为 0 的 sheet</param>
    /// <param name="qtyType">数量口径</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>工作表列表</returns>
    private async Task<List<ExcelSheet>> BuildEndProductSheetsAsync(
        IReadOnlyList<SkuInfoDto> skuInfos,
        IReadOnlyList<SkuRangeDto> skuRanges,
        string? sheetName,
        bool isShowEmpty,
        QtyTypeEnum qtyType,
        CancellationToken cancellationToken
    )
    {
        // 默认 sheet 名: 产品代码优先, 否则取销售产品代码, 取不到兜底「成品」
        sheetName = sheetName.IsNullOrWhiteSpace()
            ? skuRanges
                .Select(x => x.SpuCode)
                .Concat(skuRanges.Select(x => x.SalesSpuCode))
                .FirstOrDefault(x => !x.IsNullOrWhiteSpace())
                ?? "成品"
            : sheetName;

        // 1. 直径颜色表: 同一 Size 只认第一条
        List<DiameterDto> diameters = await _diameterQueryService.GetListAsync(cancellationToken);
        Dictionary<int, string> colorBySize = [];

        foreach (DiameterDto diameter in diameters)
        {
            colorBySize.TryAdd(diameter.Size, diameter.Color);
        }

        // 2. 构建成品矩阵: SPH/CYL 区间取自 skuRanges(区间表), 明细按 (SPH, CYL) 分桶取自 skuInfos(明细),
        // 与度数类型无关只算一次; SPH/CYL 全空的非成品行不进矩阵, 区间外的明细格静默丢弃
        // (区间为空时 min/max 各留 0, 与旧首元素种子语义一致: 会产出 1×1 空 sheet)
        int minSph = skuRanges.Select(x => x.SpecAttributes?.Sph ?? 0).DefaultIfEmpty(0).Min();
        int maxSph = skuRanges.Select(x => x.SpecAttributes?.Sph ?? 0).DefaultIfEmpty(0).Max();
        int minCyl = skuRanges.Select(x => x.SpecAttributes?.Cyl ?? 0).DefaultIfEmpty(0).Min();
        int maxCyl = skuRanges.Select(x => x.SpecAttributes?.Cyl ?? 0).DefaultIfEmpty(0).Max();

        Dictionary<(int Sph, int Cyl), List<SkuInfoDto>> matchedBySphCyl = [];

        foreach (SkuInfoDto skuInfo in skuInfos)
        {
            if (skuInfo.SpecAttributes?.Sph is null && skuInfo.SpecAttributes?.Cyl is null)
            {
                continue;
            }

            var key = (
                Sph: skuInfo.SpecAttributes?.Sph ?? 0,
                Cyl: skuInfo.SpecAttributes?.Cyl ?? 0
            );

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

        foreach (
            DegreesTypeEnum degreesType in new[] { DegreesTypeEnum.FuSan, DegreesTypeEnum.ZhengSan }
        )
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
                sheet.Cell(rowIndex, 1).Value = $"S{suffix}{Math.Abs(sphTitle):000}";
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
                sheet.Cell(1, columnIndex).Value = $"C{Math.Abs(cylTitle):000}";

                string columnLetter = ExcelAddress.GetColumnLetter(columnIndex);
                sheet.Cell(totalRowIndex, columnIndex).Formula =
                    $"=SUM({columnLetter}2:{columnLetter}{lastDataRowIndex})";
                columnIndex++;
            }

            sheet.Cell(1, columnIndex).Value = "Total";

            string totalColumnLetter = ExcelAddress.GetColumnLetter(columnIndex - 1);
            sheet.Cell(totalRowIndex, columnIndex).Formula =
                $"=SUM(B2:{totalColumnLetter}{lastDataRowIndex})";

            // 3.4 数据格 + 行合计: 单遍计算并写入
            double totalQty = 0;
            string rowColumnLetter = ExcelAddress.GetColumnLetter(cylTitles.Count + 1);

            for (int rowOffset = 0; rowOffset < sphTitles.Count; rowOffset++)
            {
                int sph = sphTitles[rowOffset];
                int rowNumber = rowOffset + 2;

                for (int columnOffset = 0; columnOffset < cylTitles.Count; columnOffset++)
                {
                    ExcelCell cell = sheet.Cell(rowNumber, columnOffset + 2);
                    var key = (Sph: sph, Cyl: cylTitles[columnOffset]);

                    if (
                        !matchedBySphCyl.TryGetValue(key, out List<SkuInfoDto>? matched)
                        || matched.Count == 0
                    )
                    {
                        continue;
                    }

                    int? size = matched
                        .Select(x =>
                            x.OtherAttributes is null
                                ? null
                                : AttributeValueReader.Get(x.OtherAttributes, "Size").ToInt()
                        )
                        .Where(x => x is not null)
                        .Max();

                    double qty = matched.Sum(x => PickQty(x, qtyType));
                    string? color = size is null ? null : colorBySize.GetValueOrDefault(size.Value);

                    if (qty != 0)
                    {
                        cell.Value = qty;
                    }

                    cell.Style.SetBackgroundColor(color);
                    totalQty += qty;
                }

                sheet.Cell(rowNumber, cylTitles.Count + 2).Formula =
                    $"=SUM(B{rowNumber}:{rowColumnLetter}{rowNumber})";
            }

            // isShowEmpty=false 时, 总数量<=0 的 sheet 丢弃
            if (!isShowEmpty && totalQty <= 0)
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
    /// <param name="skuRanges">Sku 度数区间</param>
    /// <returns>明细行列表</returns>
    private List<SkuInfoDto> ReadEndProductRangesExcel(
        Stream stream,
        IReadOnlyList<SkuRangeDto> skuRanges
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
            Dictionary<(int Sph, int Cyl), SkuRangeDto> skuBySphCyl = [];

            foreach (SkuRangeDto skuRange in skuRanges)
            {
                skuBySphCyl.TryAdd(
                    (
                        Sph: skuRange.SpecAttributes?.Sph ?? 0,
                        Cyl: skuRange.SpecAttributes?.Cyl ?? 0
                    ),
                    skuRange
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
                            : 0;
                        int.TryParse(sph[1..], out int sphValue);
                        int.TryParse(cyl[1..], out int cylValue);

                        if (cylValue > 0)
                        {
                            cylValue = -cylValue;
                        }

                        if (
                            skuBySphCyl.TryGetValue(
                                (Sph: sphValue, Cyl: cylValue),
                                out SkuRangeDto? skuRange
                            )
                        )
                        {
                            skuInfos.Add(BuildSkuInfoDto(skuRange, qty));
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

            List<SemiProductRangeDto> semiProductRanges = _excelReader.Read<SemiProductRangeDto>(
                workbook
            );
            List<(int Diameter, int Base, int Add)> distinctKeys = skus.Select(x =>
                    (
                        Diameter: x.SpecAttributes?.Diameter ?? 0,
                        Base: x.SpecAttributes?.Base ?? 0,
                        Add: x.SpecAttributes?.Add ?? 0
                    )
                )
                .Distinct()
                .OrderBy(x => x.Diameter)
                .ThenBy(x => x.Base)
                .ThenBy(x => x.Add)
                .ToList();

            Dictionary<(int Diameter, int Base, int Add), SemiProductRangeDto> rowByKey = [];

            foreach (SemiProductRangeDto row in semiProductRanges)
            {
                rowByKey.TryAdd(
                    (Diameter: row.Diameter ?? 0, Base: row.Base ?? 0, Add: row.Add ?? 0),
                    row
                );
            }

            Dictionary<(int Diameter, int Base, int Add), List<SkuRangeDto>> skusByKey = [];

            foreach (SkuRangeDto sku in skus)
            {
                var key = (
                    Diameter: sku.SpecAttributes?.Diameter ?? 0,
                    Base: sku.SpecAttributes?.Base ?? 0,
                    Add: sku.SpecAttributes?.Add ?? 0
                );

                if (!skusByKey.TryGetValue(key, out List<SkuRangeDto>? bucket))
                {
                    bucket = [];
                    skusByKey[key] = bucket;
                }

                bucket.Add(sku);
            }

            List<SkuInfoDto> ranges = [];

            foreach (var key in distinctKeys)
            {
                if (!rowByKey.TryGetValue(key, out SemiProductRangeDto? row))
                {
                    continue;
                }

                List<SkuRangeDto> query = skusByKey.GetValueOrDefault(key) ?? [];

                AddSemiSkuInfo(ranges, query, EyeTypeEnum.RL, row.RlQty);
                AddSemiSkuInfo(ranges, query, EyeTypeEnum.R, row.RQty);
                AddSemiSkuInfo(ranges, query, EyeTypeEnum.L, row.LQty);
            }

            return ranges;
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"Excel 解析失败: {exception.Message}");
        }
    }

    private static void AddSemiSkuInfo(
        List<SkuInfoDto> ranges,
        List<SkuRangeDto> query,
        EyeTypeEnum eyeType,
        double? qty
    )
    {
        if (qty is not double quantity || quantity == 0)
        {
            return;
        }

        string eyeTypeName = eyeType.ToString();
        SkuRangeDto? skuRange = query.FirstOrDefault(x =>
            string.Equals(x.SpecAttributes?.EyeType, eyeTypeName, StringComparison.Ordinal)
        );

        if (skuRange is not null)
        {
            ranges.Add(BuildSkuInfoDto(skuRange, quantity));
        }
    }

    /// <summary>
    /// Sku 区间转明细: SpecAttributes 用 SpecAttributes 回填
    /// </summary>
    /// <param name="skuRange">Sku 区间</param>
    /// <param name="qty">数量</param>
    /// <returns>明细行</returns>
    private static SkuInfoDto BuildSkuInfoDto(SkuRangeDto skuRange, double qty)
    {
        return new SkuInfoDto
        {
            SalesSpuId = skuRange.SalesSpuId,
            SalesSpuCode = skuRange.SalesSpuCode,
            SalesSpuName = skuRange.SalesSpuName,
            SkuId = skuRange.SkuId,
            SpuId = skuRange.SpuId,
            SpuCode = skuRange.SpuCode,
            SpuName = skuRange.SpuName,
            Qty = qty,
            SpecAttributes = skuRange.SpecAttributes,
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
            QtyTypeEnum.FreezeQty => skuInfo.FreezeQty ?? 0,
            QtyTypeEnum.UpperLimitQty => skuInfo.UpperLimitQty ?? 0,
            QtyTypeEnum.LowerLimitQty => skuInfo.LowerLimitQty ?? 0,
            QtyTypeEnum.EnterStockQty => skuInfo.EnterStockQty ?? 0,
            QtyTypeEnum.LeaveStockQty => skuInfo.LeaveStockQty ?? 0,
            QtyTypeEnum.PurchaseQty => skuInfo.PurchaseQty ?? 0,
            QtyTypeEnum.ProfitQty => skuInfo.ProfitQty ?? 0,
            QtyTypeEnum.LossQty => skuInfo.LossQty ?? 0,
            QtyTypeEnum.DeductQty => skuInfo.DeductQty ?? 0,
            QtyTypeEnum.CustomizedQty => skuInfo.CustomizedQty ?? 0,
            QtyTypeEnum.OweQty => skuInfo.OweQty ?? 0,
            QtyTypeEnum.ActualQty => skuInfo.ActualQty ?? 0,
            QtyTypeEnum.ReversalQty => skuInfo.ReversalQty ?? 0,
            QtyTypeEnum.PendingLeaveStockQty => skuInfo.PendingLeaveStockQty ?? 0,
            QtyTypeEnum.CanLeaveStockQty => skuInfo.CanLeaveStockQty ?? 0,
            _ => skuInfo.Qty,
        };
    }
}
