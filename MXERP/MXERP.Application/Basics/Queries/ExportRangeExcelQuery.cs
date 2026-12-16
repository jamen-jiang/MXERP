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
    private readonly ISalesSpuQueryService _salesSpuQueryService;
    private readonly ISpuQueryService _spuQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="skuInfoService">Sku 明细服务</param>
    /// <param name="salesSpuQueryService">销售产品查询服务</param>
    /// <param name="spuQueryService">产品查询服务</param>
    public ExportRangeExcelQueryHandler(
        ISkuInfoService skuInfoService,
        ISalesSpuQueryService salesSpuQueryService,
        ISpuQueryService spuQueryService)
    {
        _skuInfoService = skuInfoService;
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

        byte[] buffer = await _skuInfoService.WriteExcelAsync(
            query.SkuInfos,
            QtyTypeEnum.Qty,
            cancellationToken
        );

        string code = await ResolveCodeAsync(query.SkuInfos[0], cancellationToken);
        string fileName = code + "_" + DateTime.Now.ToString(FileTimeFormat) + ".xlsx";

        return new FileDto(fileName, buffer, MimeTypes.GetByFileName(fileName));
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
