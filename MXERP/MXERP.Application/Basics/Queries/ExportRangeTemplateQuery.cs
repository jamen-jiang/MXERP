using System.Globalization;
using System.Text.Json;
using ClosedXML.Excel;
using MXERP.Application.Common.Contracts;
using MXERP.Application.Common.Excel;
using MXERP.Application.Skus.Queries;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Spus;
using Snow.Domain.Repositories;
using Snow.Messaging;

namespace MXERP.Application.Basics.Queries;

/// <summary>
/// 导出范围模版: 对应 Java 侧 ExportRangeTemplateQuery
/// </summary>
/// <remarks>成品输出两张全 0 的 SPH x CYL 矩阵 sheet, 半成品按 (Diameter, Base, Add) 去重后输出空数量行。</remarks>
public sealed class ExportRangeTemplateQuery : IQuery<FileDto>
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// 销售产品Id
    /// </summary>
    public long? SalesSpuId { get; set; }

    /// <summary>
    /// 产品Id
    /// </summary>
    public long? SpuId { get; set; }
}

/// <summary>
/// 导出范围模版处理器
/// </summary>
public sealed class ExportRangeTemplateQueryHandler : IQueryHandler<ExportRangeTemplateQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssSSS";

    private readonly ISkuInfoService _skuInfoService;
    private readonly ISkuQueryService _skuQueryService;
    private readonly IExcelAccessor _excelAccessor;
    private readonly IReadOnlyRepository<SalesSpu> _salesSpuRepository;
    private readonly IReadOnlyRepository<Spu> _spuRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="skuInfoService">Sku 明细服务</param>
    /// <param name="skuQueryService">Sku 区间查询服务</param>
    /// <param name="excelAccessor">Excel 读写端口</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    public ExportRangeTemplateQueryHandler(
        ISkuInfoService skuInfoService,
        ISkuQueryService skuQueryService,
        IExcelAccessor excelAccessor,
        IReadOnlyRepository<SalesSpu> salesSpuRepository,
        IReadOnlyRepository<Spu> spuRepository)
    {
        _skuInfoService = skuInfoService;
        _skuQueryService = skuQueryService;
        _excelAccessor = excelAccessor;
        _salesSpuRepository = salesSpuRepository;
        _spuRepository = spuRepository;
    }

    /// <summary>
    /// 处理
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件</returns>
    public async Task<FileDto> HandleAsync(ExportRangeTemplateQuery query, CancellationToken cancellationToken)
    {
        string code = await ResolveCodeAsync(query.SalesSpuId, query.SpuId, cancellationToken);

        byte[] buffer = string.Equals(query.ProductType, nameof(ProductTypeEnum.SemiProduct), StringComparison.Ordinal)
            ? await GetSemiProductTemplateAsync(query.SalesSpuId, query.SpuId, cancellationToken)
            : await GetEndProductTemplateAsync(query.SalesSpuId, query.SpuId, cancellationToken);

        string fileName = code + "_" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".xlsx";

        return new FileDto(fileName, buffer, ExcelContentType.Xlsx);
    }

    /// <summary>
    /// 导出成品范围模版
    /// </summary>
    /// <param name="salesSpuId">销售产品Id(可空)</param>
    /// <param name="spuId">产品Id(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>.xlsx 字节内容</returns>
    private async Task<byte[]> GetEndProductTemplateAsync(long? salesSpuId, long? spuId, CancellationToken cancellationToken)
    {
        try
        {
            using XLWorkbook workbook = new();

            await _skuInfoService.GenerateEndProductSheetsAsync(
                workbook,
                [],
                salesSpuId,
                spuId,
                null,
                isZeroGenerate: true,
                QtyTypeEnum.Qty,
                cancellationToken);

            return ExcelUtils.ToBytes(workbook);
        }
        catch (Exception exception) when (exception is not ApiException)
        {
            throw new ApiException("Excel 生成失败: " + exception.Message);
        }
    }

    /// <summary>
    /// 导出半成品范围模版
    /// </summary>
    /// <param name="salesSpuId">销售产品Id(可空)</param>
    /// <param name="spuId">产品Id(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>.xlsx 字节内容</returns>
    private async Task<byte[]> GetSemiProductTemplateAsync(long? salesSpuId, long? spuId, CancellationToken cancellationToken)
    {
        List<SkuRangeDto> skus = salesSpuId.HasValue
            ? await _skuQueryService.GetListBySalesSpuIdsAsync(salesSpuId.Value, cancellationToken)
            : await _skuQueryService.GetListBySpuIdsAsync(spuId ?? 0L, cancellationToken);

        List<(int Diameter, int Base, int Add)> keys = [.. skus
            .Select(x => (
                Diameter: ToInt(GetAttribute(x.KeyAttributes, "Diameter")),
                Base: ToInt(GetAttribute(x.KeyAttributes, "Base")),
                Add: ToInt(GetAttribute(x.KeyAttributes, "Add"))))
            .Distinct()
            .OrderBy(x => x.Diameter)
            .ThenBy(x => x.Base)
            .ThenBy(x => x.Add)];

        List<SemiProductRangeDto> ranges = [.. keys.Select(x => new SemiProductRangeDto
        {
            Diameter = x.Diameter,
            Base = x.Base,
            Add = x.Add,
            CustomerOrderCode = null,
            RlQty = null,
            RQty = null,
            LQty = null,
        })];

        return _excelAccessor.WriteExcel(ranges);
    }

    /// <summary>
    /// 解析文件代码: 优先销售产品代码, 其次产品代码
    /// </summary>
    /// <param name="salesSpuId">销售产品Id(可空)</param>
    /// <param name="spuId">产品Id(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>代码, 解析不到返回空串</returns>
    private async Task<string> ResolveCodeAsync(long? salesSpuId, long? spuId, CancellationToken cancellationToken)
    {
        if (salesSpuId.HasValue)
        {
            SalesSpu? salesSpu = await _salesSpuRepository.FindAsync(salesSpuId.Value, includeDetails: false, cancellationToken);

            if (salesSpu is not null)
            {
                return salesSpu.Code;
            }
        }

        if (spuId.HasValue)
        {
            Spu? spu = await _spuRepository.FindAsync(spuId.Value, includeDetails: false, cancellationToken);

            if (spu is not null)
            {
                return spu.Code;
            }
        }

        return string.Empty;
    }

    /// <summary>
    /// 取属性值
    /// </summary>
    /// <param name="attributes">属性字典</param>
    /// <param name="name">属性名</param>
    /// <returns>属性值, 不存在返回 null</returns>
    private static object? GetAttribute(SortedDictionary<string, object?>? attributes, string name)
    {
        if (attributes is null)
        {
            return null;
        }

        if (attributes.TryGetValue(name, out object? value))
        {
            return value;
        }

        // JSON 落库时键名可能被转成 camelCase(SPH -> sph), 这里按忽略大小写再兜一次
        foreach (KeyValuePair<string, object?> pair in attributes)
        {
            if (string.Equals(pair.Key, name, StringComparison.OrdinalIgnoreCase))
            {
                return pair.Value;
            }
        }

        return null;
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

        if (value is JsonElement element)
        {
            return element.ValueKind switch
            {
                JsonValueKind.Number => element.TryGetInt32(out int number) ? number : 0,
                JsonValueKind.String => int.TryParse(element.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed) ? parsed : 0,
                _ => 0,
            };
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
}
