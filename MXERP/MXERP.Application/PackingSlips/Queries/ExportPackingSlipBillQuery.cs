using System.Globalization;
using MXERP.Application.Common.Reports;
using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.PackingSlips.Queries;

/// <summary>
/// 导出 AS501 镜袋贴纸(对应 Java ExportPackingSlipBillQuery)
/// </summary>
/// <remarks>Java 侧用 FastReport 渲染 As501Bill.frx 输出 .fpx, 这里走同一个渲染器(As501Bill 模板)。</remarks>
public sealed class ExportPackingSlipBillQuery : PackingSlipQueryRequest, IQuery<FileDto>
{
}

/// <summary>
/// 导出 AS501 镜袋贴纸处理器
/// </summary>
public sealed class ExportPackingSlipBillQueryHandler : IQueryHandler<ExportPackingSlipBillQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const string TemplateName = "As501Bill";
    private const string FileNamePrefix = "镜袋贴纸";

    private readonly IPackingSlipQueryService _packingSlipQueryService;
    private readonly IFastReportRenderer _renderer;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="packingSlipQueryService">装箱单查询服务</param>
    /// <param name="renderer">FastReport 渲染器</param>
    public ExportPackingSlipBillQueryHandler(IPackingSlipQueryService packingSlipQueryService, IFastReportRenderer renderer)
    {
        _packingSlipQueryService = packingSlipQueryService;
        _renderer = renderer;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportPackingSlipBillQuery query, CancellationToken cancellationToken = default)
    {
        List<PackingSlipDto> list = await _packingSlipQueryService.GetListAsync(query, cancellationToken);

        List<As501BillRow> bills = [];
        foreach (PackingSlipDto model in list)
        {
            As501BillRow? right = As501BillRow.Create(model, rightEye: true);
            if (right is not null)
            {
                bills.Add(right);
            }

            As501BillRow? left = As501BillRow.Create(model, rightEye: false);
            if (left is not null)
            {
                bills.Add(left);
            }
        }

        using MemoryStream stream = _renderer.Render(
            TemplateName,
            bills,
            FileNamePrefix + "模板不存在!",
            FileNamePrefix + "模板加载失败: ");

        string fileName = FileNamePrefix + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".fpx";

        return new FileDto(fileName, stream.ToArray(), "application/octet-stream");
    }
}
