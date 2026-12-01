using System.Globalization;
using System.Text.Json;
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
/// 导出范围 Excel: 对应 Java 侧 ExportRangeExcelQuery
/// </summary>
/// <remarks>成品走 SPH x CYL 矩阵, 半成品按 (Diameter, Base, Add) 汇总 R / L / RL 三列并追加合计行。</remarks>
public sealed class ExportRangeExcelQuery : IQuery<FileDto>
{
    /// <summary>
    /// 产品类型
    /// </summary>
    public string ProductType { get; set; } = string.Empty;

    /// <summary>
    /// SKU 明细行
    /// </summary>
    public List<SkuInfoDto> SkuInfos { get; set; } = [];
}

/// <summary>
/// 导出范围 Excel 处理器
/// </summary>
public sealed class ExportRangeExcelQueryHandler : IQueryHandler<ExportRangeExcelQuery, FileDto>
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
    public ExportRangeExcelQueryHandler(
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
    public async Task<FileDto> HandleAsync(ExportRangeExcelQuery query, CancellationToken cancellationToken)
    {
        if (query.SkuInfos.Count == 0)
        {
            throw new ApiException("SKU 信息列表不允许为空!");
        }

        byte[] buffer = string.Equals(query.ProductType, nameof(ProductTypeEnum.SemiProduct), StringComparison.Ordinal)
            ? await GetSemiProductBufferAsync(query.SkuInfos, cancellationToken)
            : await _skuInfoService.GenerateEndProductExcelAsync(query.SkuInfos, null, null, null, QtyTypeEnum.Qty, cancellationToken);

        string code = await ResolveCodeAsync(query.SkuInfos[0], cancellationToken);
        string fileName = code + "_" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".xlsx";

        return new FileDto(fileName, buffer, ExcelContentType.Xlsx);
    }

    /// <summary>
    /// 生成半成品范围 Excel
    /// </summary>
    /// <param name="skuInfos">SKU 明细行</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>.xlsx 字节内容</returns>
    private async Task<byte[]> GetSemiProductBufferAsync(IReadOnlyList<SkuInfoDto> skuInfos, CancellationToken cancellationToken)
    {
        SkuInfoDto first = skuInfos[0];

        List<SkuRangeDto> skus = first.SalesSpuId.HasValue
            ? await _skuQueryService.GetListBySalesSpuIdsAsync(first.SalesSpuId.Value, cancellationToken)
            : await _skuQueryService.GetListBySpuIdsAsync(first.SpuId ?? 0L, cancellationToken);

        List<SkuRangeDto> sorted = [.. skus
            .OrderBy(x => ToInt(GetAttribute(x.KeyAttributes, "Diameter")))
            .ThenBy(x => ToInt(GetAttribute(x.KeyAttributes, "Base")))
            .ThenBy(x => ToInt(GetAttribute(x.KeyAttributes, "Add")))];

        List<SemiProductRangeDto> ranges = [];

        foreach (SkuRangeDto sku in sorted)
        {
            string? eyeType = Str(GetAttribute(sku.KeyAttributes, "EyeType"));
            int diameter = ToInt(GetAttribute(sku.KeyAttributes, "Diameter"));
            int baseValue = ToInt(GetAttribute(sku.KeyAttributes, "Base"));
            int add = ToInt(GetAttribute(sku.KeyAttributes, "Add"));

            SkuInfoDto? detail = skuInfos.FirstOrDefault(x =>
                string.Equals(Str(GetAttribute(x.SkuAttributes, "EyeType")), eyeType, StringComparison.Ordinal)
                && ToInt(GetAttribute(x.SkuAttributes, "Diameter")) == diameter
                && ToInt(GetAttribute(x.SkuAttributes, "Base")) == baseValue
                && ToInt(GetAttribute(x.SkuAttributes, "Add")) == add);

            if (detail is null)
            {
                continue;
            }

            SemiProductRangeDto? range = ranges.FirstOrDefault(x => x.Diameter == diameter && x.Base == baseValue && x.Add == add);

            if (range is null)
            {
                range = new SemiProductRangeDto
                {
                    Diameter = diameter,
                    Base = baseValue,
                    Add = add,
                };

                ranges.Add(range);
            }

            if (string.Equals(eyeType, nameof(EyeTypeEnum.R), StringComparison.Ordinal))
            {
                range.RQty = detail.Qty;
            }
            else if (string.Equals(eyeType, nameof(EyeTypeEnum.L), StringComparison.Ordinal))
            {
                range.LQty = detail.Qty;
            }
            else
            {
                range.RlQty = detail.Qty;
            }
        }

        ranges.Add(new SemiProductRangeDto
        {
            RlQty = ranges.Sum(x => x.RlQty ?? 0d),
            RQty = ranges.Sum(x => x.RQty ?? 0d),
            LQty = ranges.Sum(x => x.LQty ?? 0d),
        });

        return _excelAccessor.WriteExcel(ranges);
    }

    /// <summary>
    /// 从首条 SKU 解析文件代码: 优先销售产品代码, 其次产品代码
    /// </summary>
    /// <param name="first">首条 SKU</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>代码, 解析不到返回空串</returns>
    private async Task<string> ResolveCodeAsync(SkuInfoDto first, CancellationToken cancellationToken)
    {
        if (first.SalesSpuId.HasValue)
        {
            SalesSpu? salesSpu = await _salesSpuRepository.FindAsync(first.SalesSpuId.Value, includeDetails: false, cancellationToken);

            if (salesSpu is not null)
            {
                return salesSpu.Code;
            }
        }

        if (first.SpuId.HasValue)
        {
            Spu? spu = await _spuRepository.FindAsync(first.SpuId.Value, includeDetails: false, cancellationToken);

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
    /// 对象转字符串
    /// </summary>
    /// <param name="value">值</param>
    /// <returns>字符串, null 返回 null</returns>
    private static string? Str(object? value)
    {
        return value switch
        {
            null => null,
            JsonElement element => element.ValueKind == JsonValueKind.Null ? null : element.ToString(),
            _ => value.ToString(),
        };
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
