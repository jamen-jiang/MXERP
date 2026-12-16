using Snow.DependencyInjection;
using Snow.Excel;
using MXERP.Application.Common.Excel;
using MXERP.Application.EndProductCodeConfigs.Queries;
using Snow.Http;
using MXERP.Common.Responses;
using MXERP.Domain.Common.Enums;
using Snow.Exceptions;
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
[TransientService]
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
    private readonly IEndProductCodeConfigQueryService _endProductCodeConfigQueryService;
    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">统计查询服务</param>
    /// <param name="skuInfoService">SKU 信息 Excel 服务</param>
    /// <param name="endProductCodeConfigQueryService">成品代码配置查询服务</param>
    /// <param name="excelWriter">Excel 写端口</param>
    public ExportFixedEndProductStockActionLogStatisticsQueryHandler(
        IEndProductStockActionLogStatisticsQueryService queryService,
        ISkuInfoService skuInfoService,
        IEndProductCodeConfigQueryService endProductCodeConfigQueryService,
        IExcelWriter excelWriter)
    {
        _queryService = queryService;
        _skuInfoService = skuInfoService;
        _endProductCodeConfigQueryService = endProductCodeConfigQueryService;
        _excelWriter = excelWriter;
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

            var workbook = new ExcelWorkbook();

            foreach (EndProductStockActionLogStatisticsExportSheet sheet in sheets)
            {
                workbook.AddSheet(sheet.Table, sheet.Name);
            }

            await AppendSkuSheetsAsync(workbook, query, cancellationToken);

            byte[] buffer = _excelWriter.Write(workbook);
            string fileName = FileNamePrefix + DateTime.Now.ToString(FileTimeFormat) + ".xlsx";
            return new FileDto(fileName, buffer, MimeTypes.GetByFileName(fileName));
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"Excel 生成失败: {exception.Message}");
        }
    }

    /// <summary>
    /// 按成品代码配置逐条钻取库存明细并追加成品矩阵 sheet
    /// </summary>
    private async Task AppendSkuSheetsAsync(
        ExcelWorkbook workbook,
        ExportFixedEndProductStockActionLogStatisticsQuery query,
        CancellationToken cancellationToken)
    {
        List<EndProductCodeConfigDto> configs = await _endProductCodeConfigQueryService.GetListAsync(cancellationToken);

        foreach (EndProductCodeConfigDto config in configs)
        {
            var skuQuery = new GetEndProductStockActionLogStatisticsSkuInfosQuery(
                config.SpuId,
                config.DegreesType,
                StockType,
                query.FinishedTimeStart,
                query.FinishedTimeEnd);

            List<Common.Dtos.SkuInfoDto> skuInfos = await _queryService.GetSkuInfosAsync(skuQuery, cancellationToken);
            if (skuInfos.Count == 0)
            {
                continue;
            }

            List<ExcelSheet> sheets = await _skuInfoService.WriteEndProductSheetsAsync(
                skuInfos,
                isShowEmpty: false,
                cancellationToken: cancellationToken
            );

            foreach (ExcelSheet sheet in sheets)
            {
                workbook.AddSheet(sheet);
            }
        }
    }
}
