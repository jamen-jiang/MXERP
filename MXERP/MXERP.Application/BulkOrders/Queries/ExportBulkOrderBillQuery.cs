using System.Globalization;
using ClosedXML.Excel;
using MXERP.Application.Common.Excel;
using MXERP.Common.Exceptions;
using MXERP.Common.Responses;
using MXERP.Domain.Diameters;
using Snow.Messaging;

namespace MXERP.Application.BulkOrders.Queries;

/// <summary>
/// 导出批量订单捡料单(对应 Java ExportBulkOrderBillQuery)
/// </summary>
/// <remarks>
/// Java 侧用 FastReport(ReportGateway.exportFastReport + "EndProductPickingBill"/"SemiProductPickingBill" .fpx 模板) 输出;
/// .NET 侧没有报表网关, 这里按同一份数据直接生成 xlsx, 提示语保持一致。
/// </remarks>
public sealed class ExportBulkOrderBillQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    public ExportBulkOrderBillQuery()
    {
    }

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="id">批量订单Id</param>
    public ExportBulkOrderBillQuery(long id)
    {
        Id = id;
    }

    /// <summary>批量订单Id</summary>
    public long Id { get; set; }
}

/// <summary>
/// 导出批量订单捡料单处理器
/// </summary>
public sealed class ExportBulkOrderBillQueryHandler : IQueryHandler<ExportBulkOrderBillQuery, FileDto>
{
    private static readonly string[] Headers =
    [
        "批量订单号", "产品代码", "产品名称", "仓库代码", "仓库名称", "度数类型", "SPH", "CYL", "直径", "颜色", "数量",
    ];

    private readonly IBulkOrderQueryService _bulkOrderQueryService;
    private readonly IDiameterRepository _diameterRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="bulkOrderQueryService">批量订单查询服务</param>
    /// <param name="diameterRepository">直径仓储</param>
    public ExportBulkOrderBillQueryHandler(IBulkOrderQueryService bulkOrderQueryService, IDiameterRepository diameterRepository)
    {
        _bulkOrderQueryService = bulkOrderQueryService;
        _diameterRepository = diameterRepository;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportBulkOrderBillQuery query, CancellationToken cancellationToken = default)
    {
        var detailQuery = new GetBulkOrderByIdOrNumberQuery(query.Id);
        BulkOrderDto model = await _bulkOrderQueryService.GetByIdOrNumberAsync(detailQuery, cancellationToken)
            ?? throw new ApiException("批量订单不存在!");

        if (model.IsAssign is false)
        {
            throw new ApiException("批量订单未分配不支持打印捡料单!");
        }

        List<Diameter> diameters = await _diameterRepository.GetListAsync(cancellationToken: cancellationToken);
        Dictionary<int, string> colors = [];
        foreach (Diameter diameter in diameters)
        {
            colors[diameter.Size] = diameter.Color;
        }

        List<PickingBillRow> rows = BuildRows(model, colors);
        rows.Sort((left, right) => Math.Abs(left.Sph).CompareTo(Math.Abs(right.Sph)));

        using var workbook = new XLWorkbook();
        IXLWorksheet sheet = workbook.Worksheets.Add("捡料单");

        for (var index = 0; index < Headers.Length; index++)
        {
            sheet.Cell(1, index + 1).Value = Headers[index];
        }

        var rowNumber = 2;
        foreach (PickingBillRow row in rows)
        {
            sheet.Cell(rowNumber, 1).Value = row.Number;
            sheet.Cell(rowNumber, 2).Value = row.SpuCode;
            sheet.Cell(rowNumber, 3).Value = row.SpuName;
            sheet.Cell(rowNumber, 4).Value = row.WarehouseCode;
            sheet.Cell(rowNumber, 5).Value = row.WarehouseName;
            sheet.Cell(rowNumber, 6).Value = row.DegreesType;
            sheet.Cell(rowNumber, 7).Value = row.Sph;
            sheet.Cell(rowNumber, 8).Value = row.Cyl;
            sheet.Cell(rowNumber, 9).Value = row.Size;
            sheet.Cell(rowNumber, 10).Value = row.Color;
            sheet.Cell(rowNumber, 11).Value = row.Qty;
            rowNumber++;
        }

        ExcelUtils.ApplyCalibriFont(workbook);
        ExcelUtils.AutoSetWidth(sheet);
        ExcelUtils.AutoSetBorder(sheet);

        string stamp = DateTime.Now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture);

        return new FileDto("捡料单" + stamp + ".xlsx", ExcelUtils.ToBytes(workbook), "application/octet-stream");
    }

    /// <summary>
    /// 构建捡料单行(成品按产品+仓库分组, 非成品按销售产品展开)
    /// </summary>
    /// <param name="model">批量订单</param>
    /// <param name="colors">直径颜色表</param>
    /// <returns>捡料单行列表</returns>
    private static List<PickingBillRow> BuildRows(BulkOrderDto model, IReadOnlyDictionary<int, string> colors)
    {
        var rows = new List<PickingBillRow>();

        foreach (BulkOrderItemDto item in model.BulkOrderItems)
        {
            foreach (BulkOrderItemSalesSkuInfoDto sku in item.SkuInfos)
            {
                double qty = sku.Qty;

                if (qty <= 0)
                {
                    continue;
                }

                int sph = GetInt(sku.SkuAttributes, "SPH");
                int cyl = GetInt(sku.SkuAttributes, "CYL");
                int size = GetInt(sku.OtherAttributes, "Size");

                rows.Add(new PickingBillRow(
                    model.Number,
                    item.SpuCode ?? string.Empty,
                    item.SpuName ?? string.Empty,
                    item.WarehouseCode ?? string.Empty,
                    item.WarehouseName ?? string.Empty,
                    sph > 0 ? "正散" : "负散",
                    sph,
                    cyl,
                    size,
                    colors.TryGetValue(size, out string? color) ? color : string.Empty,
                    qty));
            }
        }

        return rows;
    }

    /// <summary>
    /// 从属性表取整数, 取不到或解析失败返回 0
    /// </summary>
    /// <param name="attributes">属性表</param>
    /// <param name="key">键</param>
    /// <returns>整数值</returns>
    private static int GetInt(IDictionary<string, object?>? attributes, string key)
    {
        if (attributes is null || !attributes.TryGetValue(key, out object? value) || value is null)
        {
            return 0;
        }

        if (value is int intValue)
        {
            return intValue;
        }

        return int.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out int parsed)
            ? parsed
            : 0;
    }

    /// <summary>
    /// 捡料单行
    /// </summary>
    /// <param name="Number">批量订单号</param>
    /// <param name="SpuCode">产品代码</param>
    /// <param name="SpuName">产品名称</param>
    /// <param name="WarehouseCode">仓库代码</param>
    /// <param name="WarehouseName">仓库名称</param>
    /// <param name="DegreesType">度数类型</param>
    /// <param name="Sph">SPH</param>
    /// <param name="Cyl">CYL</param>
    /// <param name="Size">直径</param>
    /// <param name="Color">颜色</param>
    /// <param name="Qty">数量</param>
    private sealed record PickingBillRow(string Number, string SpuCode, string SpuName, string WarehouseCode, string WarehouseName, string DegreesType, int Sph, int Cyl, int Size, string Color, double Qty);
}
