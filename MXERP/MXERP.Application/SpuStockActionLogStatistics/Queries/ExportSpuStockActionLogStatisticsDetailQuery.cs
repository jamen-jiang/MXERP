using Snow.DependencyInjection;
using Snow.Excel;
using Snow.Http;
using MXERP.Common.Responses;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.SpuStockActionLogStatistics.Queries;

/// <summary>
/// 导出出入库统计明细
/// </summary>
/// <remarks>
/// 对应 Java 侧 ExportSpuStockActionLogStatisticsDetailQuery。
/// Java 用 excelAccessor.writeMultiSheetMapExcel 一次写多张 sheet, 这里改用 Snow.Excel 的 AddSheet(DataTable) 逐张写。
/// </remarks>
public sealed class ExportSpuStockActionLogStatisticsDetailQuery
    : SpuStockActionLogStatisticsRequest, IQuery<FileDto>
{
}

/// <summary>
/// 导出出入库统计明细处理器
/// </summary>
[TransientService]
public sealed class ExportSpuStockActionLogStatisticsDetailQueryHandler
    : IQueryHandler<ExportSpuStockActionLogStatisticsDetailQuery, FileDto>
{
    /// <summary>
    /// 文件名前缀
    /// </summary>
    private const string FileNamePrefix = "出入库记录项统计报表列表";

    /// <summary>
    /// 文件名时间戳格式
    /// </summary>
    private const string FileTimeFormat = "yyyyMMddHHmmssSSS";

    private readonly ISpuStockActionLogStatisticsQueryService _queryService;
    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">查询服务</param>
    /// <param name="excelWriter">Excel 写端口</param>
    public ExportSpuStockActionLogStatisticsDetailQueryHandler(
        ISpuStockActionLogStatisticsQueryService queryService,
        IExcelWriter excelWriter)
    {
        _queryService = queryService;
        _excelWriter = excelWriter;
    }

    /// <summary>
    /// 处理
    /// </summary>
    public async Task<FileDto> HandleAsync(
        ExportSpuStockActionLogStatisticsDetailQuery query,
        CancellationToken cancellationToken = default)
    {
        List<SpuStockActionLogStatisticsExportSheet> sheets =
            await _queryService.GetDetailSheetsAsync(query, cancellationToken);

        if (sheets.Count == 0)
        {
            throw new UserFriendlyException("没有可导出的数据");
        }

        try
        {
            var workbook = new ExcelWorkbook();
            foreach (SpuStockActionLogStatisticsExportSheet sheet in sheets)
            {
                workbook.AddSheet(sheet.Table, sheet.Name);
            }

            byte[] buffer = _excelWriter.Write(workbook);
            string fileName = FileNamePrefix + DateTime.Now.ToString(FileTimeFormat) + ".xlsx";
            return new FileDto(fileName, buffer, MimeTypes.GetByFileName(fileName));
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"Excel 生成失败: {exception.Message}");
        }
    }
}
