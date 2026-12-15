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
/// 导出范围模版: 对应 Java 侧 ExportRangeTemplateQuery
/// </summary>
/// <remarks>
/// 成品输出两张全 0 的 SPH x CYL 矩阵 sheet, 半成品按 (Diameter, Base, Add) 去重后输出空数量行。
/// </remarks>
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
[TransientService]
public sealed class ExportRangeTemplateQueryHandler : IQueryHandler<ExportRangeTemplateQuery, FileDto>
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
    public ExportRangeTemplateQueryHandler(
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
    public async Task<FileDto> HandleAsync(ExportRangeTemplateQuery query, CancellationToken cancellationToken)
    {
        string code = await ResolveCodeAsync(query.SalesSpuId, query.SpuId, cancellationToken);

        byte[] buffer = string.Equals(query.ProductType, nameof(ProductTypeEnum.SemiProduct), StringComparison.Ordinal)
            ? await GetSemiProductTemplateAsync(query.SalesSpuId, query.SpuId, cancellationToken)
            : await GetEndProductTemplateAsync(query.SalesSpuId, query.SpuId, cancellationToken);

        string fileName = code + "_" + DateTime.Now.ToString(FileTimeFormat) + ".xlsx";

        return new FileDto(fileName, buffer, MimeTypes.GetByFileName(fileName));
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
            // 空明细无法推导产品归属, 用只带产品 Id 的占位行让服务解析
            List<SkuInfoDto> product = [];

            if (spuId is not null)
            {
                product.Add(new SkuInfoDto { SpuId = spuId });
            }
            else if (salesSpuId is not null)
            {
                product.Add(new SkuInfoDto { SalesSpuId = salesSpuId });
            }

            List<ExcelSheet> sheets = await _skuInfoService.WriteEndProductSheetsAsync(
                product,
                null,
                isShowEmpty: true,
                QtyTypeEnum.Qty,
                cancellationToken);
            var workbook = new ExcelWorkbook();
            foreach (ExcelSheet sheet in sheets)
            {
                workbook.AddSheet(sheet);
            }

            return _excelWriter.Write(workbook);
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"Excel 生成失败: {exception.Message}");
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
            ? await _skuQueryService.GetSkuRangeBySalesSpuIdsAsync([salesSpuId.Value], cancellationToken)
            : await _skuQueryService.GetSkuRangesBySpuIdsAsync([spuId ?? 0L], cancellationToken);

        List<(int Diameter, int Base, int Add)> keys = [.. skus
            .Select(x => (
                Diameter: x.SpecAttributes?.Diameter ?? 0,
                Base: x.SpecAttributes?.Base ?? 0,
                Add: x.SpecAttributes?.Add ?? 0))
            .Distinct()
            .OrderBy(x => x.Diameter)
            .ThenBy(x => x.Base)
            .ThenBy(x => x.Add)];

        List<SemiProductRangeDto> ranges = [.. keys.Select(x => new SemiProductRangeDto
        {
            Diameter = x.Diameter,
            Base = x.Base,
            Add = x.Add,
            RlQty = null,
            RQty = null,
            LQty = null,
        })];

        return _excelWriter.Write(ranges);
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
            SalesSpuDto? salesSpu = await _salesSpuQueryService.GetByIdAsync(salesSpuId.Value, cancellationToken);

            if (salesSpu is not null)
            {
                return salesSpu.Code;
            }
        }

        if (spuId.HasValue)
        {
            SpuDto? spu = await _spuQueryService.GetByIdAsync(spuId.Value, cancellationToken);

            if (spu is not null)
            {
                return spu.Code;
            }
        }

        return string.Empty;
    }

}
