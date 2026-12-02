using System.Globalization;
using MXERP.Application.Common.Reports;
using MXERP.Common.Responses;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// 导出散镜订单质保卡: 对齐 Java 侧 ExportRetailOrderWarrantyCardQueryHandler
/// </summary>
/// <remarks>
/// 直接用 RetailOrderDto 作为报表数据源(等同 Java 侧把 RetailOrderResponse 传进 FastReportRequest),
/// 模板里有 [Bills.SPHRDecimal]/[Bills.CYLLDecimal]/[Bills.QtyR] 这类绑定, 属性名与模板一致故不做二次映射。
/// </remarks>
public sealed class ExportRetailOrderWarrantyCardQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="type">质保卡类型(AFC/ASAHI/VAT/HKVAT/SEA/SMD/KH)</param>
    /// <param name="number">散镜订单号</param>
    public ExportRetailOrderWarrantyCardQuery(string? type, string? number)
    {
        Type = type ?? string.Empty;
        Number = number ?? string.Empty;
    }

    /// <summary>
    /// 质保卡类型
    /// </summary>
    public string Type { get; private set; }

    /// <summary>
    /// 散镜订单号
    /// </summary>
    public string Number { get; private set; }
}

/// <summary>
/// 导出散镜订单质保卡处理器
/// </summary>
public sealed class ExportRetailOrderWarrantyCardQueryHandler : IQueryHandler<ExportRetailOrderWarrantyCardQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const string ContentType = "application/octet-stream";
    private const string SeaType = "SEA";
    private const string SmdType = "SMD";
    private const string AsahiType = "ASAHI";
    private const string AfcType = "AFC";
    private const string KhType = "KH";
    private const string SeaTemplate = "SeaWarrantyCardBill";
    private const string SmdTemplate = "SmdWarrantyCardBill";
    private const string AsahiTemplate = "AsahiWarrantyCardBill";
    private const string AfcTemplate = "AfcWarrantyCardBill";
    private const string KhTemplate = "KhWarrantyCardBill";

    private readonly IRetailOrderQueryService _queryService;
    private readonly IFastReportRenderer _renderer;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">散镜订单查询服务</param>
    /// <param name="renderer">报表渲染器</param>
    public ExportRetailOrderWarrantyCardQueryHandler(IRetailOrderQueryService queryService, IFastReportRenderer renderer)
    {
        _queryService = queryService;
        _renderer = renderer;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportRetailOrderWarrantyCardQuery query, CancellationToken cancellationToken)
    {
        RetailOrderDto? model = await _queryService.GetByNumberAsync(query.Number, cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException($"散镜订单{query.Number}不存在!");
        }

        string templateName = ResolveTemplate(query.Type);
        RetailOrderDto[] rows = [model];
        MemoryStream stream = _renderer.Render(
            templateName,
            rows,
            templateName + " 模板不存在!",
            templateName + " 模板加载失败: ");

        if (stream.Length == 0)
        {
            throw new UserFriendlyException("质保卡生成失败!");
        }

        string fileName = "质保卡" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".fpx";

        return new FileDto(fileName, stream.ToArray(), ContentType);
    }

    /// <summary>
    /// 按质保卡类型取模板名
    /// </summary>
    /// <param name="type">质保卡类型</param>
    /// <returns>模板名(不含 .frx)</returns>
    private static string ResolveTemplate(string type)
    {
        if (SeaType.Equals(type, StringComparison.OrdinalIgnoreCase))
        {
            return SeaTemplate;
        }

        if (SmdType.Equals(type, StringComparison.OrdinalIgnoreCase))
        {
            return SmdTemplate;
        }

        if (AsahiType.Equals(type, StringComparison.OrdinalIgnoreCase))
        {
            return AsahiTemplate;
        }

        if (AfcType.Equals(type, StringComparison.OrdinalIgnoreCase))
        {
            return AfcTemplate;
        }

        if (KhType.Equals(type, StringComparison.OrdinalIgnoreCase))
        {
            return KhTemplate;
        }

        throw new UserFriendlyException($"不支持的质保卡类型: {type}");
    }
}
