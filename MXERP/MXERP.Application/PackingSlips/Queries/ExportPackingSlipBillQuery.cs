using MXERP.Common.Responses;
using Snow.Messaging;

namespace MXERP.Application.PackingSlips.Queries;

/// <summary>
/// 导出 AS501 镜袋贴纸(对应 Java ExportPackingSlipBillQuery)
/// </summary>
/// <remarks>
/// Java 侧用 FastReport(ReportGateway.exportFastReport + "As501Bill" .fpx 模板) 输出;
/// .NET 侧没有报表网关, 这里按同一份数据直接生成 xlsx, 文件名与异常文案保持一致。
/// </remarks>
public sealed class ExportPackingSlipBillQuery : PackingSlipQueryRequest, IQuery<FileDto>
{
}

/// <summary>
/// 导出 AS501 镜袋贴纸处理器
/// </summary>
public sealed class ExportPackingSlipBillQueryHandler : IQueryHandler<ExportPackingSlipBillQuery, FileDto>
{
    private readonly IPackingSlipQueryService _packingSlipQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="packingSlipQueryService">装箱单查询服务</param>
    public ExportPackingSlipBillQueryHandler(IPackingSlipQueryService packingSlipQueryService)
    {
        _packingSlipQueryService = packingSlipQueryService;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportPackingSlipBillQuery query, CancellationToken cancellationToken = default)
    {
        List<PackingSlipDto> list = await _packingSlipQueryService.GetListAsync(query, cancellationToken);

        return As501BillExcelWriter.Write(list, "镜袋贴纸");
    }
}
