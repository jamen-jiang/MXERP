using MXERP.Application.Attachments.Queries;
using MXERP.Application.Common.Reports;
using MXERP.Application.Abstractions.Reports;
using MXERP.Common.Responses;
using MXERP.Domain.Attachments;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// 导出散镜订单捡料单: 对齐 Java 侧 ExportRetailOrderBillQueryHandler
/// </summary>
/// <remarks>
/// 用 FastReport 渲染 wwwroot/Reports 下的 RetailOrderBill.frx(A5 时用 RetailOrderBillA5.frx),
/// 输出 .fpx 预编译报表, 文件名与异常文案与 Java 侧一致。
/// </remarks>
public sealed class ExportRetailOrderBillQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">散镜订单Id列表</param>
    /// <param name="type">类型(A5 或 默认)</param>
    public ExportRetailOrderBillQuery(List<long>? ids, string? type)
    {
        Ids = ids ?? [];
        Type = type ?? string.Empty;
    }

    /// <summary>
    /// 散镜订单Id列表
    /// </summary>
    public List<long> Ids { get; private set; }

    /// <summary>
    /// 类型(A5 或 默认)
    /// </summary>
    public string Type { get; private set; }
}

/// <summary>
/// 导出散镜订单捡料单处理器
/// </summary>
[TransientService]
public sealed class ExportRetailOrderBillQueryHandler : IQueryHandler<ExportRetailOrderBillQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const string ContentType = "application/octet-stream";
    private const string A5Template = "RetailOrderBillA5";
    private const string DefaultTemplate = "RetailOrderBill";

    private readonly IRetailOrderQueryService _queryService;
    private readonly IFastReportRenderer _renderer;
    private readonly IAttachmentFileReader _attachmentFileReader;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">散镜订单查询服务</param>
    /// <param name="renderer">报表渲染器</param>
    /// <param name="attachmentFileReader">附件文件读取器</param>
    public ExportRetailOrderBillQueryHandler(IRetailOrderQueryService queryService, IFastReportRenderer renderer, IAttachmentFileReader attachmentFileReader)
    {
        _queryService = queryService;
        _renderer = renderer;
        _attachmentFileReader = attachmentFileReader;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportRetailOrderBillQuery query, CancellationToken cancellationToken)
    {
        List<RetailOrderDto> list = await _queryService.GetListByIdsAsync(query.Ids, cancellationToken);
        if (list.Count == 0)
        {
            throw new UserFriendlyException("捡料单生成失败!");
        }

        bool isA5 = string.Equals(query.Type, "A5", StringComparison.OrdinalIgnoreCase);
        List<RetailOrderBillRow> rows = [];
        foreach (RetailOrderDto order in list)
        {
            rows.Add(await BuildRowAsync(order, cancellationToken));
        }
        MemoryStream stream = _renderer.Render(isA5 ? A5Template : DefaultTemplate, rows);

        if (stream.Length == 0)
        {
            throw new UserFriendlyException("捡料单生成失败!");
        }

        string fileName = "捡料单" + DateTime.Now.ToString(FileTimeFormat) + ".fpx";
        return new FileDto(fileName, stream.ToArray(), ContentType);
    }

    /// <summary>
    /// 组装捡料单行
    /// </summary>
    /// <param name="order">散镜订单</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>捡料单行</returns>
    private async Task<RetailOrderBillRow> BuildRowAsync(RetailOrderDto order, CancellationToken cancellationToken)
    {
        var row = new RetailOrderBillRow()
        {
            Number = order.Number,
            OutArea = order.OutArea,
            SequenceNumber = order.SequenceNumber,
            CustomerOrderNumber = order.CustomerOrderNumber,
            CustomerPONumber = order.CustomerPONumber,
            DocumentaryBarCode = order.DocumentaryBarCode,
            OutGood = order.OutGood,
            OutGoodTime = order.OutGoodTime,
            Material = order.Material,
            StoreCode = order.StoreCode,
            StoreName = order.StoreName,
            StoreCityCode = order.StoreCityCode,
            CompanyCode = order.CustomerGroupCode,
            CompanyName = order.CustomerGroupName,

            SalesSpuCodeR = order.SalesSpuCodeR,
            SalesSpuNameR = order.SalesSpuNameR,
            SalesSpuDescriptionR = order.SalesSpuDescriptionR,
            SalesSpuPacketInfoR = order.SalesSpuPacketInfoR,
            CustomerSpuCodeR = order.CustomerSpuCodeR,
            CustomerSpuBagNumberR = order.CustomerSpuBagNumberR,
            BrandCodeR = order.BrandCodeR,
            BrandNameR = order.BrandNameR,
            SpuCodeR = order.SpuCodeR,
            SpuNameR = order.SpuNameR,
            SpuDescriptionR = order.SpuDescriptionR,
            SupplierCodeR = order.SupplierCodeR,
            SupplierNameR = order.SupplierNameR,
            SupplierNumberR = order.SupplierNumberR,
            WarehouseCodeR = order.WarehouseCodeR,
            WarehouseNameR = order.WarehouseNameR,
            DegreesTypeR = DegreesTypeEnumExtensions.FromSph(order.SphR).ToValue(),
            SPHR = order.SphR,
            SPHRDecimal = order.SphRDecimal,
            CYLR = order.CylR,
            CYLRDecimal = order.CylRDecimal,
            ADDR = order.AddR ?? 0,
            ADDRDecimal = order.AddRDecimal,
            DiameterR = order.DiameterR ?? 0,
            AXISR = order.AxisR ?? 0,
            PDR = order.PdR ?? 0,
            PHR = order.PhR ?? 0,
            BaseR = order.BaseR,
            CenterThicknessR = order.CenterThicknessR ?? 0,
            KnifeSideR = order.KnifeSideR ?? false,
            DecenterR = order.DecenterR,
            PrismR = order.PrismR,
            ShelfR = order.ShelfR,
            QtyR = ToInt(order.QtyR),

            SalesSpuCodeL = order.SalesSpuCodeL,
            SalesSpuNameL = order.SalesSpuNameL,
            SalesSpuDescriptionL = order.SalesSpuDescriptionL,
            SalesSpuPacketInfoL = order.SalesSpuPacketInfoL,
            CustomerSpuCodeL = order.CustomerSpuCodeL,
            CustomerSpuBagNumberL = order.CustomerSpuBagNumberL,
            BrandCodeL = order.BrandCodeL,
            BrandNameL = order.BrandNameL,
            SpuCodeL = order.SpuCodeL,
            SpuNameL = order.SpuNameL,
            SpuDescriptionL = order.SpuDescriptionL,
            SupplierCodeL = order.SupplierCodeL,
            SupplierNameL = order.SupplierNameL,
            SupplierNumberL = order.SupplierNumberL,
            WarehouseCodeL = order.WarehouseCodeL,
            WarehouseNameL = order.WarehouseNameL,
            DegreesTypeL = DegreesTypeEnumExtensions.FromSph(order.SphL).ToValue(),
            SPHL = order.SphL,
            SPHLDecimal = order.SphLDecimal,
            CYLL = order.CylL,
            CYLLDecimal = order.CylLDecimal,
            ADDL = order.AddL ?? 0,
            ADDLDecimal = order.AddLDecimal,
            DiameterL = order.DiameterL ?? 0,
            AXISL = order.AxisL ?? 0,
            PDL = order.PdL ?? 0,
            PHL = order.PhL ?? 0,
            BaseL = order.BaseL,
            CenterThicknessL = order.CenterThicknessL ?? 0,
            KnifeSideL = order.KnifeSideL ?? false,
            DecenterL = order.DecenterL,
            PrismL = order.PrismL,
            ShelfL = order.ShelfL,
            QtyL = ToInt(order.QtyL),

            Coating = order.Coating,
            TintingColor = order.TintingColor,
            Mirror = order.Mirror,
            TintingCode = order.TintingCode,
            TintingName = order.TintingName,
            UV = order.Uv ?? false,
            PaoGuang = order.Polish ?? false,
            Hard = order.Hard ?? false,
            ZuanKong = order.ZuanKong,
            Frame = order.Frame,
            Auro = order.Auro,
            Edge = order.Edge,
            Super = order.SuperHole,
            Special = order.Special,
            SpecialCode = order.SpecialCode,
            Remark = order.Remark,
            Creator = order.Creator,
            CreationTime = order.CreationTime,
            DocumentaryBarCodeNumber = order.DocumentaryBarCodeNumber,
        };

        row.MarkingAttachmentR = await _attachmentFileReader.GetFirstContentAsync(nameof(AttachmentOwnerTypeEnum.SalesLensMarking), order.SalesSpuIdR, cancellationToken);
        row.MarkingAttachmentL = await _attachmentFileReader.GetFirstContentAsync(nameof(AttachmentOwnerTypeEnum.SalesLensMarking), order.SalesSpuIdL, cancellationToken);

        return row;
    }

    /// <summary>
    /// 数量取整(模板为 Int32)
    /// </summary>
    /// <param name="value">数量</param>
    /// <returns>整数数量</returns>
    private static int ToInt(double value)
    {
        return (int)Math.Round(value, MidpointRounding.AwayFromZero);
    }
}
