using System.Globalization;
using ClosedXML.Excel;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.EndProductCodeConfigs;
using Snow.Domain.Repositories;
using Snow.Messaging;

namespace MXERP.Application.EndProductStockActionLogStatistics.Queries;

/// <summary>
/// 导出指定成品出入库记录统计
/// </summary>
/// <remarks>
/// <para>对应 Java 侧 ExportFixedEndProductStockActionLogStatisticsQuery。</para>
/// <para>Java 侧走 FastReport 以外的 POI 直写: 先按分类各写一张 Map sheet, 再按成品代码配置逐条钻取库存明细, 追加成品矩阵 sheet。</para>
/// </remarks>
public sealed class ExportFixedEndProductStockActionLogStatisticsQuery
    : EndProductStockActionLogStatisticsRequest, IQuery<FileDto>
{
}

/// <summary>
/// 导出指定成品出入库记录统计处理器
/// </summary>
public sealed class ExportFixedEndProductStockActionLogStatisticsQueryHandler
    : IQueryHandler<ExportFixedEndProductStockActionLogStatisticsQuery, FileDto>
{
    /// <summary>
    /// 文件名前缀
    /// </summary>
    private const string FileNamePrefix = "指定成品出入库记录统计";

    /// <summary>
    /// 文件名时间戳格式
    /// </summary>
    private const string FileTimeFormat = "yyyyMMddHHmmssSSS";

    /// <summary>
    /// 钻取类型: 库存
    /// </summary>
    private const string StockType = "Stock";

    private readonly IEndProductStockActionLogStatisticsQueryService _queryService;
    private readonly ISkuInfoService _skuInfoService;
    private readonly IReadOnlyRepository<EndProductCodeConfig> _configRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">统计查询服务</param>
    /// <param name="skuInfoService">SKU 信息 Excel 服务</param>
    /// <param name="configRepository">成品代码配置仓储</param>
    public ExportFixedEndProductStockActionLogStatisticsQueryHandler(
        IEndProductStockActionLogStatisticsQueryService queryService,
        ISkuInfoService skuInfoService,
        IReadOnlyRepository<EndProductCodeConfig> configRepository)
    {
        _queryService = queryService;
        _skuInfoService = skuInfoService;
        _configRepository = configRepository;
    }

    /// <summary>
    /// 处理
    /// </summary>
    public async Task<FileDto> HandleAsync(
        ExportFixedEndProductStockActionLogStatisticsQuery query,
        CancellationToken cancellationToken = default)
    {
        try
        {
            List<EndProductStockActionLogStatisticsExportSheet> sheets =
                await _queryService.GetExportSheetsAsync(query, cancellationToken);

            using XLWorkbook workbook = new();

            foreach (EndProductStockActionLogStatisticsExportSheet sheet in sheets)
            {
                ExcelUtils.WriteMapSheet(workbook, sheet.Category, sheet.Headers, sheet.Rows);
            }

            await AppendSkuSheetsAsync(workbook, query, cancellationToken);

            byte[] buffer = ExcelUtils.ToBytes(workbook);
            string fileName = FileNamePrefix + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".xlsx";
            return new FileDto(fileName, buffer, ExcelContentType.Xlsx);
        }
        catch (Exception exception) when (exception is not ApiException)
        {
            throw new ApiException("Excel 生成失败: " + exception.Message);
        }
    }

    /// <summary>
    /// 按成品代码配置逐条钻取库存明细并追加成品矩阵 sheet
    /// </summary>
    private async Task AppendSkuSheetsAsync(
        XLWorkbook workbook,
        ExportFixedEndProductStockActionLogStatisticsQuery query,
        CancellationToken cancellationToken)
    {
        IQueryable<EndProductCodeConfig> configs = await _configRepository.GetQueryableAsync();
        List<EndProductCodeConfig> configList = configs
            .OrderBy(x => x.Category)
            .ThenBy(x => x.Sort)
            .ThenBy(x => x.Id)
            .ToList();

        foreach (EndProductCodeConfig config in configList)
        {
            GetEndProductStockActionLogStatisticsSkuInfosQuery skuQuery = new(
                config.SpuId,
                config.DegreesType,
                StockType,
                query.CreatedOnStart,
                query.CreatedOnEnd);

            List<Common.Contracts.SkuInfoDto> skuInfos = await _queryService.GetSkuInfosAsync(skuQuery, cancellationToken);
            if (skuInfos.Count == 0)
            {
                continue;
            }

            await _skuInfoService.GenerateEndProductSheetAsync(workbook, skuInfos, config.DegreesType, QtyTypeEnum.Qty, cancellationToken);
        }
    }
}
