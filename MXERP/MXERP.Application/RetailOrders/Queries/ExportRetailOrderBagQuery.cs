using MXERP.Application.Abstractions.Reports;
using MXERP.Application.Common.Reports;
using MXERP.Common.Responses;
using MXERP.Domain.SalesSpus;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// 导出散镜订单镜袋: 对齐 Java 侧 ExportRetailOrderBagQueryHandler
/// </summary>
/// <remarks>
/// 用 FastReport 渲染 wwwroot/Reports 下的 RodenstockBagBill.frx(RodenStock) 或 PhBagBill.frx(Common),
/// 输出 .fpx 预编译报表, 文件名、异常文案与 Java 侧一致。
/// </remarks>
public sealed class ExportRetailOrderBagQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="type">镜袋类型(RodenStock 或 Common)</param>
    /// <param name="number">散镜订单号</param>
    public ExportRetailOrderBagQuery(string? type, string? number)
    {
        Type = type ?? string.Empty;
        Number = number ?? string.Empty;
    }

    /// <summary>
    /// 镜袋类型
    /// </summary>
    public string Type { get; private set; }

    /// <summary>
    /// 散镜订单号
    /// </summary>
    public string Number { get; private set; }
}

/// <summary>
/// 导出散镜订单镜袋处理器
/// </summary>
[TransientService]
public sealed class ExportRetailOrderBagQueryHandler
    : IQueryHandler<ExportRetailOrderBagQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const string ContentType = "application/octet-stream";
    private const string RodenStockType = "RodenStock";
    private const string CommonType = "Common";
    private const string RodenStockTemplate = "RodenstockBagBill";
    private const string CommonTemplate = "PhBagBill";

    private readonly IRetailOrderQueryService _queryService;
    private readonly ISalesSpuRepository _salesSpuRepository;
    private readonly IFastReportRenderer _renderer;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">散镜订单查询服务</param>
    /// <param name="salesSpuRepository">销售产品仓储</param>
    /// <param name="renderer">报表渲染器</param>
    public ExportRetailOrderBagQueryHandler(
        IRetailOrderQueryService queryService,
        ISalesSpuRepository salesSpuRepository,
        IFastReportRenderer renderer
    )
    {
        _queryService = queryService;
        _salesSpuRepository = salesSpuRepository;
        _renderer = renderer;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(
        ExportRetailOrderBagQuery query,
        CancellationToken cancellationToken
    )
    {
        RetailOrderDto? model = await _queryService.GetByIdOrNumberAsync(
            null,
            query.Number,
            cancellationToken
        );
        if (model is null)
        {
            throw new UserFriendlyException($"散镜订单{query.Number}不存在!");
        }

        if (model.SalesSpuIdR is not null)
        {
            SalesSpu? salesSpu = await _salesSpuRepository.FindAsync(
                model.SalesSpuIdR.Value,
                cancellationToken
            );
            if (
                salesSpu?.Attributes is not null
                && salesSpu.Attributes.TryGetValue("Type", out object? typeValue)
                && typeValue?.ToString() == "RX"
            )
            {
                throw new UserFriendlyException("不支持RX销售镜种!");
            }
        }

        string templateName = ResolveTemplate(query.Type);
        List<RetailOrderBagRow> rows = [BuildRow(model)];
        MemoryStream stream = _renderer.Render(templateName, rows);

        if (stream.Length == 0)
        {
            throw new UserFriendlyException("镜袋生成失败!");
        }

        string fileName = "镜袋" + DateTime.Now.ToString(FileTimeFormat) + ".fpx";

        return new FileDto(fileName, stream.ToArray(), ContentType);
    }

    /// <summary>
    /// 按镜袋类型取模板名
    /// </summary>
    /// <param name="type">镜袋类型</param>
    /// <returns>模板名(不含 .frx)</returns>
    private static string ResolveTemplate(string type)
    {
        if (RodenStockType.Equals(type, StringComparison.OrdinalIgnoreCase))
        {
            return RodenStockTemplate;
        }

        if (CommonType.Equals(type, StringComparison.OrdinalIgnoreCase))
        {
            return CommonTemplate;
        }

        throw new UserFriendlyException($"不支持的镜袋类型: {type}");
    }

    /// <summary>
    /// 组装镜袋报表行
    /// </summary>
    /// <param name="model">散镜订单</param>
    /// <returns>报表行</returns>
    private static RetailOrderBagRow BuildRow(RetailOrderDto model)
    {
        return new RetailOrderBagRow
        {
            CustomerOrderNumber = model.CustomerOrderNumber,
            StoreCode = model.StoreCode,
            StoreName = model.StoreName,
            SalesSpuCodeR = model.SalesSpuCodeR,
            SalesSpuNameR = model.SalesSpuNameR,
            SalesSpuCodeL = model.SalesSpuCodeL,
            SalesSpuNameL = model.SalesSpuNameL,
            Remark = model.Remark,
            SPHR = model.SphR,
            CYLR = model.CylR,
            AXISR = model.AxisR ?? 0,
            ADDR = model.AddR ?? 0,
            SPHL = model.SphL,
            CYLL = model.CylL,
            AXISL = model.AxisL ?? 0,
            ADDL = model.AddL ?? 0,
            SPHRDecimal = model.SphRDecimal,
            CYLRDecimal = model.CylRDecimal,
            AXISRDecimal = Math.Round((model.AxisR ?? 0) / 100m, 2, MidpointRounding.AwayFromZero),
            ADDRDecimal = model.AddRDecimal,
            SPHLDecimal = model.SphLDecimal,
            CYLLDecimal = model.CylLDecimal,
            AXISLDecimal = Math.Round((model.AxisL ?? 0) / 100m, 2, MidpointRounding.AwayFromZero),
            ADDLDecimal = model.AddLDecimal,
            Creator = model.Creator,
            CreationTime = model.CreationTime,
        };
    }
}
