using System.Globalization;
using ClosedXML.Excel;
using MXERP.Application.Attachments.Queries;
using MXERP.Application.Common.Excel;
using MXERP.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using MXERP.Domain.Attachments;
using Snow.Messaging;

namespace MXERP.Application.RetailOrders.Queries;

/// <summary>
/// 导出散镜订单捡料单: 对齐 Java 侧 ExportRetailOrderBillQueryHandler
/// <para>Java 走 FastReport(.fpx) 模板, .NET 无报表网关, 降级为 xlsx 汇总表。</para>
/// </summary>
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

    /// <summary>散镜订单Id列表</summary>
    public List<long> Ids { get; private set; }

    /// <summary>类型(A5 或 默认)</summary>
    public string Type { get; private set; }
}

/// <summary>
/// 导出散镜订单捡料单处理器
/// </summary>
public sealed class ExportRetailOrderBillQueryHandler : IQueryHandler<ExportRetailOrderBillQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const string FontName = "Calibri";

    private static readonly string[] Headers =
    [
        "单号", "客户单号", "客户PO号", "跟单条码", "门店", "公司", "状态",
        "眼别", "销售产品", "客人产品", "SPH", "CYL", "ADD", "直径", "轴位", "PD", "数量", "镭射标记附件",
    ];

    private readonly IRetailOrderQueryService _queryService;
    private readonly IAttachmentQueryService _attachmentQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">散镜订单查询服务</param>
    /// <param name="attachmentQueryService">附件查询服务</param>
    public ExportRetailOrderBillQueryHandler(IRetailOrderQueryService queryService, IAttachmentQueryService attachmentQueryService)
    {
        _queryService = queryService;
        _attachmentQueryService = attachmentQueryService;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportRetailOrderBillQuery query, CancellationToken cancellationToken)
    {
        try
        {
            List<RetailOrderDto> list = await _queryService.GetListByIdsAsync(query.Ids, cancellationToken);
            bool isA5 = string.Equals(query.Type, "A5", StringComparison.OrdinalIgnoreCase);

            using XLWorkbook workbook = new();
            ExcelUtils.ApplyCalibriFont(workbook);
            IXLWorksheet sheet = workbook.Worksheets.Add(isA5 ? "捡料单A5" : "捡料单");

            for (int i = 0; i < Headers.Length; i++)
            {
                IXLCell cell = sheet.Cell(1, i + 1);
                cell.Value = Headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontName = FontName;
            }

            int rowIndex = 2;
            foreach (RetailOrderDto order in list)
            {
                string attachmentR = await GetMarkingAsync(order.SalesSpuIdR, cancellationToken);
                string attachmentL = await GetMarkingAsync(order.SalesSpuIdL, cancellationToken);

                rowIndex = WriteEye(sheet, rowIndex, order, "R", order.SalesSpuCodeR, order.CustomerSpuCodeR, order.SphR, order.CylR, order.AddR, order.DiameterR, order.AxisR, order.PdR, order.QtyR, attachmentR);
                rowIndex = WriteEye(sheet, rowIndex, order, "L", order.SalesSpuCodeL, order.CustomerSpuCodeL, order.SphL, order.CylL, order.AddL, order.DiameterL, order.AxisL, order.PdL, order.QtyL, attachmentL);
            }

            ExcelUtils.AutoSetBorder(sheet);
            ExcelUtils.AutoSetWidth(sheet);

            string fileName = "捡料单" + DateTime.Now.ToString(FileTimeFormat, CultureInfo.InvariantCulture) + ".xlsx";
            return new FileDto(fileName, ExcelUtils.ToBytes(workbook), ExcelContentType.Xlsx);
        }
        catch (Exception exception) when (exception is not ApiException)
        {
            throw new ApiException($"捡料单生成失败: {exception.Message}");
        }
    }

    /// <summary>
    /// 写一行眼别明细
    /// </summary>
    private static int WriteEye(IXLWorksheet sheet, int rowIndex, RetailOrderDto order, string eyeType, string? salesSpuCode, string? customerSpuCode, int sph, int cyl, int? add, int? diameter, int? axis, double? pd, double qty, string attachment)
    {
        sheet.Cell(rowIndex, 1).Value = order.Number;
        sheet.Cell(rowIndex, 2).Value = order.CustomerOrderNumber;
        sheet.Cell(rowIndex, 3).Value = order.CustomerPONumber ?? string.Empty;
        sheet.Cell(rowIndex, 4).Value = order.DocumentaryBarCode ?? string.Empty;
        sheet.Cell(rowIndex, 5).Value = order.StoreCode;
        sheet.Cell(rowIndex, 6).Value = order.CompanyCode;
        sheet.Cell(rowIndex, 7).Value = order.Status;
        sheet.Cell(rowIndex, 8).Value = eyeType;
        sheet.Cell(rowIndex, 9).Value = salesSpuCode ?? string.Empty;
        sheet.Cell(rowIndex, 10).Value = customerSpuCode ?? string.Empty;
        sheet.Cell(rowIndex, 11).Value = sph;
        sheet.Cell(rowIndex, 12).Value = cyl;
        sheet.Cell(rowIndex, 13).Value = add?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        sheet.Cell(rowIndex, 14).Value = diameter?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        sheet.Cell(rowIndex, 15).Value = axis?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        sheet.Cell(rowIndex, 16).Value = pd?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        sheet.Cell(rowIndex, 17).Value = qty;
        sheet.Cell(rowIndex, 18).Value = attachment;
        return rowIndex + 1;
    }

    /// <summary>
    /// 取销售产品镭射标记附件(无附件返回空串)
    /// </summary>
    private async Task<string> GetMarkingAsync(long? salesSpuId, CancellationToken cancellationToken)
    {
        if (salesSpuId is null)
        {
            return string.Empty;
        }

        List<AttachmentDto> list = await _attachmentQueryService.GetListByOwnerAsync(nameof(AttachmentOwnerTypeEnum.SalesLensMarking), salesSpuId.Value, cancellationToken);
        AttachmentDto? attachment = list.FirstOrDefault();
        return attachment?.SavePath ?? string.Empty;
    }
}
