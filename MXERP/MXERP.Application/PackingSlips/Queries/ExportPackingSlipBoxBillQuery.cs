using System.Globalization;
using MXERP.Application.Common.Reports;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.PackingSlips.Queries;

/// <summary>
/// 导出 AS501 盒子贴纸(对应 Java ExportPackingSlipBoxBillQuery)
/// </summary>
/// <remarks>Java 侧用 FastReport 渲染 As501BoxBill.frx 输出 .fpx; 分组键与日期码规则与 Java 完全一致。</remarks>
public sealed class ExportPackingSlipBoxBillQuery : PackingSlipQueryRequest, IQuery<FileDto>
{
}

/// <summary>
/// 导出 AS501 盒子贴纸处理器
/// </summary>
public sealed class ExportPackingSlipBoxBillQueryHandler : IQueryHandler<ExportPackingSlipBoxBillQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const string TemplateName = "As501BoxBill";
    private const string FileNamePrefix = "盒子贴纸";

    private readonly IPackingSlipQueryService _packingSlipQueryService;
    private readonly IFastReportRenderer _renderer;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="packingSlipQueryService">装箱单查询服务</param>
    /// <param name="renderer">FastReport 渲染器</param>
    public ExportPackingSlipBoxBillQueryHandler(IPackingSlipQueryService packingSlipQueryService, IFastReportRenderer renderer)
    {
        _packingSlipQueryService = packingSlipQueryService;
        _renderer = renderer;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportPackingSlipBoxBillQuery query, CancellationToken cancellationToken = default)
    {
        List<PackingSlipDto> list = await _packingSlipQueryService.GetListAsync(query, cancellationToken);

        List<As501BoxBill> bills = [.. list
            .GroupBy(x =>
            {
                int dateCode = BuildDateCode(x.DeliveredOn);
                return x.QrCode + "|" + dateCode.ToString(CultureInfo.InvariantCulture) + "|"
                    + x.StoreId.ToString(CultureInfo.InvariantCulture) + "|" + x.StoreCode + "|" + x.StoreName + "|" + (x.StoreAreaCode ?? string.Empty);
            })
            .Select(group =>
            {
                PackingSlipDto first = group.First();
                int dateCode = BuildDateCode(first.DeliveredOn);

                return new As501BoxBill
                {
                    QrCode = dateCode.ToString(CultureInfo.InvariantCulture) + first.QrCode,
                    StoreId = first.StoreId,
                    StoreCode = first.StoreCode,
                    StoreName = first.StoreName,
                    StoreAreaCode = first.StoreAreaCode,
                    CreationTime = group.Max(x => x.CreationTime),
                    LastModificationTime = group.Max(x => x.LastModificationTime),
                };
            })
            .OrderByDescending(x => x.LastModificationTime.HasValue)
            .ThenByDescending(x => x.LastModificationTime)
            .ThenByDescending(x => x.CreationTime.HasValue)
            .ThenByDescending(x => x.CreationTime)];

        using MemoryStream stream = _renderer.Render(
            TemplateName,
            bills,
            FileNamePrefix + "模板不存在!",
            FileNamePrefix + "模板加载失败: ");

        string fileName = FileNamePrefix + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".fpx";

        return new FileDto(fileName, stream.ToArray(), "application/octet-stream");
    }

    /// <summary>
    /// 日期码: 年份后两位 * 10000 + 月份 * 100 + 日
    /// </summary>
    private static int BuildDateCode(DateTime value)
    {
        return (value.Year % 100) * 10000 + value.Month * 100 + value.Day;
    }
}
