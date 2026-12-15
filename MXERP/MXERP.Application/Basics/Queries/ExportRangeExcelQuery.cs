using MXERP.Application.Common.Dtos;
using MXERP.Application.Common.Excel;
using Snow.DependencyInjection;
using Snow.Excel;
using MXERP.Application.SalesSpus.Queries;
using MXERP.Application.Skus.Queries;
using MXERP.Application.Spus.Queries;
using Snow.Http;
using MXERP.Common.Responses;
using MXERP.Domain.Common.Enums;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.Basics.Queries;

/// <summary>
/// 导出范围 Excel: 对应 Java 侧 ExportRangeExcelQuery
/// </summary>
/// <remarks>
/// 成品走 SPH x CYL 矩阵, 半成品按 (Diameter, Base, Add) 汇总 R / L / RL 三列并追加合计行。
/// </remarks>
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
[TransientService]
public sealed class ExportRangeExcelQueryHandler : IQueryHandler<ExportRangeExcelQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssSSS";

    private readonly ISkuInfoService _skuInfoService;
    private readonly ISkuQueryService _skuQueryService;
    private readonly IExcelWriter _excelWriter;
    private readonly ISalesSpuQueryService _salesSpuQueryService;
    private readonly ISpuQueryService _spuQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="skuInfoService">Sku 明细服务</param>
    /// <param name="skuQueryService">Sku 区间查询服务</param>
    /// <param name="excelWriter">Excel 读写端口</param>
    /// <param name="salesSpuQueryService">销售产品查询服务</param>
    /// <param name="spuQueryService">产品查询服务</param>
    public ExportRangeExcelQueryHandler(
        ISkuInfoService skuInfoService,
        ISkuQueryService skuQueryService,
        IExcelWriter excelWriter,
        ISalesSpuQueryService salesSpuQueryService,
        ISpuQueryService spuQueryService)
    {
        _skuInfoService = skuInfoService;
        _skuQueryService = skuQueryService;
        _excelWriter = excelWriter;
        _salesSpuQueryService = salesSpuQueryService;
        _spuQueryService = spuQueryService;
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
            throw new UserFriendlyException("SKU 信息列表不允许为空!");
        }

        byte[] buffer = string.Equals(query.ProductType, nameof(ProductTypeEnum.SemiProduct), StringComparison.Ordinal)
            ? await GetSemiProductBufferAsync(query.SkuInfos, cancellationToken)
            : await _skuInfoService.WriteEndProductExcelAsync(query.SkuInfos, null, QtyTypeEnum.Qty, cancellationToken);

        string code = await ResolveCodeAsync(query.SkuInfos[0], cancellationToken);
        string fileName = code + "_" + DateTime.Now.ToString(FileTimeFormat) + ".xlsx";

        return new FileDto(fileName, buffer, MimeTypes.GetByFileName(fileName));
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
            ? await _skuQueryService.GetSkuRangeBySalesSpuIdsAsync([first.SalesSpuId.Value], cancellationToken)
            : await _skuQueryService.GetSkuRangesBySpuIdsAsync([first.SpuId ?? 0L], cancellationToken);

        List<SkuRangeDto> sorted = [.. skus
            .OrderBy(x => x.SpecAttributes?.Diameter ?? 0)
            .ThenBy(x => x.SpecAttributes?.Base ?? 0)
            .ThenBy(x => x.SpecAttributes?.Add ?? 0)];

        List<SemiProductRangeDto> ranges = [];

        foreach (SkuRangeDto sku in sorted)
        {
            string? eyeType = sku.SpecAttributes?.EyeType;
            int diameter = sku.SpecAttributes?.Diameter ?? 0;
            int baseValue = sku.SpecAttributes?.Base ?? 0;
            int add = sku.SpecAttributes?.Add ?? 0;

            SkuInfoDto? detail = skuInfos.FirstOrDefault(x =>
                string.Equals(x.SpecAttributes?.EyeType, eyeType, StringComparison.Ordinal)
                && (x.SpecAttributes?.Diameter ?? 0) == diameter
                && (x.SpecAttributes?.Base ?? 0) == baseValue
                && (x.SpecAttributes?.Add ?? 0) == add);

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

        return _excelWriter.Write(ranges);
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
            SalesSpuDto? salesSpu = await _salesSpuQueryService.GetByIdAsync(first.SalesSpuId.Value, cancellationToken);

            if (salesSpu is not null)
            {
                return salesSpu.Code;
            }
        }

        if (first.SpuId.HasValue)
        {
            SpuDto? spu = await _spuQueryService.GetByIdAsync(first.SpuId.Value, cancellationToken);

            if (spu is not null)
            {
                return spu.Code;
            }
        }

        return string.Empty;
    }

}
