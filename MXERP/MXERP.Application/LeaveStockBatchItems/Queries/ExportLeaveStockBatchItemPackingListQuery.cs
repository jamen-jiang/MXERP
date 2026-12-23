using System.Data;
using MXERP.Application.Common.Attributes;
using MXERP.Application.LeaveStockBatches.Queries;
using MXERP.Common.Responses;
using Snow.DependencyInjection;
using Snow.Excel;
using Snow.Exceptions;
using Snow.Http;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockBatchItems.Queries;

/// <summary>
/// 导出出库批次项装箱列表
/// </summary>
public sealed class ExportLeaveStockBatchItemPackingListQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="uniqueKeys">出库批次项唯一键列表</param>
    public ExportLeaveStockBatchItemPackingListQuery(List<string> uniqueKeys)
    {
        UniqueKeys = uniqueKeys ?? [];
    }

    /// <summary>
    /// 出库批次项唯一键列表
    /// </summary>
    public List<string> UniqueKeys { get; private set; }
}

/// <summary>
/// 导出出库批次项装箱列表处理器
/// </summary>
[TransientService]
public sealed class ExportLeaveStockBatchItemPackingListQueryHandler
    : IQueryHandler<ExportLeaveStockBatchItemPackingListQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private const string SheetName = "PackingList";

    private static readonly string[] Headers =
    [
        "PO number", "Diameter", "Sku", "HKO code", "Description", "Shipment qty/pc",
    ];

    private readonly ILeaveStockBatchItemQueryService _itemQueryService;
    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="itemQueryService">出库批次项查询服务</param>
    /// <param name="excelWriter">Excel 写端口</param>
    public ExportLeaveStockBatchItemPackingListQueryHandler(
        ILeaveStockBatchItemQueryService itemQueryService,
        IExcelWriter excelWriter
    )
    {
        _itemQueryService = itemQueryService;
        _excelWriter = excelWriter;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(
        ExportLeaveStockBatchItemPackingListQuery query,
        CancellationToken cancellationToken
    )
    {
        try
        {
            List<LeaveStockBatchItemExpandedDto> list = await _itemQueryService.GetListByUniqueKeysAsync(
                query.UniqueKeys,
                cancellationToken
            );

            DataTable table = BuildDataTable(list);

            var workbook = new ExcelWorkbook();
            ExcelSheet sheet = workbook.AddSheet(table, SheetName);
            sheet.AutoWidth = true;
            sheet.AutoBorder = true;

            byte[] buffer = _excelWriter.Write(workbook);
            string fileName = "出库批次项装箱列表" + DateTime.Now.ToString(FileTimeFormat) + ".xlsx";
            return new FileDto(fileName, buffer, MimeTypes.GetByFileName(fileName));
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"导出出库批次项装箱列表失败: {exception.Message}");
        }
    }

    /// <summary>
    /// 组装数据表: 表头即列名, 数据行按出库批次项分近视/老花两段依次追加
    /// </summary>
    /// <param name="list">出库批次项</param>
    /// <returns>数据表</returns>
    private static DataTable BuildDataTable(List<LeaveStockBatchItemExpandedDto> list)
    {
        var table = new DataTable();

        foreach (string header in Headers)
        {
            table.Columns.Add(header, typeof(object));
        }

        foreach (LeaveStockBatchItemExpandedDto item in list)
        {
            List<LeaveStockBatchItemDto> skuInfos = item.SkuInfos;
            string? number = BuildPoNumber(item);

            // 近视(SPH <= 0): CYL 降序、SPH 降序
            List<LeaveStockBatchItemDto> near = skuInfos
                .Where(x => (x.SpecAttributes?.Sph ?? 0) <= 0)
                .OrderByDescending(x => (x.SpecAttributes?.Cyl ?? 0))
                .ThenByDescending(x => (x.SpecAttributes?.Sph ?? 0))
                .ToList();
            AppendRows(table, near, number);

            // 老花(SPH > 0): CYL 降序、SPH 升序
            List<LeaveStockBatchItemDto> presbyopia = skuInfos
                .Where(x => (x.SpecAttributes?.Sph ?? 0) > 0)
                .OrderByDescending(x => (x.SpecAttributes?.Cyl ?? 0))
                .ThenBy(x => (x.SpecAttributes?.Sph ?? 0))
                .ToList();
            AppendRows(table, presbyopia, number);
        }

        return table;
    }

    /// <summary>
    /// 追加一批明细行
    /// </summary>
    /// <param name="table">数据表</param>
    /// <param name="items">明细</param>
    /// <param name="number">PO number</param>
    private static void AppendRows(
        DataTable table,
        List<LeaveStockBatchItemDto> items,
        string? number
    )
    {
        foreach (LeaveStockBatchItemDto skuInfo in items)
        {
            if (skuInfo.LeaveStockQty <= 0)
            {
                continue;
            }

            int sph = skuInfo.SpecAttributes?.Sph ?? 0;
            int cyl = skuInfo.SpecAttributes?.Cyl ?? 0;
            object? size = AttributeValueReader.Get(skuInfo.OtherAttributes, "Size");

            DataRow row = table.NewRow();
            row[0] = number ?? string.Empty;
            row[1] = (size is null ? string.Empty : size.ToString()) + "mm";
            row[2] = FormatSku(sph, cyl);
            row[3] = skuInfo.SalesSpuCode ?? string.Empty;
            row[4] = skuInfo.SalesSpuDescription ?? string.Empty;
            row[5] = skuInfo.LeaveStockQty;
            table.Rows.Add(row);
        }
    }

    /// <summary>
    /// 组装 PO number
    /// </summary>
    /// <param name="item">出库批次项</param>
    /// <returns>PO number</returns>
    private static string? BuildPoNumber(LeaveStockBatchItemExpandedDto item)
    {
        string? poNumber = item.RelationCustomerPONumber;
        string? customerOrderNumber = item.RelationCustomerOrderNumber;
        if (customerOrderNumber is not null)
        {
            string[] parts = customerOrderNumber.Split('-');
            if (parts.Length > 1)
            {
                return "#" + parts[1] + "(" + (poNumber ?? string.Empty) + ")";
            }
        }

        return poNumber;
    }

    /// <summary>
    /// 格式化 Sku
    /// </summary>
    /// <param name="sph">SPH</param>
    /// <param name="cyl">CYL</param>
    /// <returns>Sku 文本</returns>
    private static string FormatSku(int sph, int cyl)
    {
        string sphText = "S" + (sph > 0 ? "+" : "-") + (Math.Abs(sph) / 100d).ToString("0.00");
        string cylText = "C-" + (Math.Abs(cyl) / 100d).ToString("0.00");
        return sphText + ";" + cylText;
    }
}
