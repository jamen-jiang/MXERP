using MXERP.Application.Common.Dtos;
using MXERP.Application.Common.Excel;
using MXERP.Common.Responses;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;
using Snow.Excel;
using Snow.Exceptions;
using Snow.Http;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockBatches.Queries;

/// <summary>
/// 导出出库批次明细列表: 对齐 Java 侧 ExportLeaveStockBatchDetailsQueryHandler
/// </summary>
/// <remarks>
/// 单文件 xlsx: 总表 + 明细总数 + 逐 (产品, 仓库) 分 sheet。
/// </remarks>
public sealed class ExportLeaveStockBatchDetailsQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">出库批次Id列表</param>
    /// <param name="qtyType">数量类型(可空, 默认 Qty)</param>
    public ExportLeaveStockBatchDetailsQuery(List<long> ids, string? qtyType)
    {
        Ids = ids ?? [];
        QtyType = qtyType;
    }

    /// <summary>
    /// 出库批次Id列表
    /// </summary>
    public List<long> Ids { get; private set; }

    /// <summary>
    /// 数量类型(可空)
    /// </summary>
    public string? QtyType { get; private set; }
}

/// <summary>
/// 导出出库批次明细列表处理器
/// </summary>
[TransientService]
public sealed class ExportLeaveStockBatchDetailsQueryHandler
    : IQueryHandler<ExportLeaveStockBatchDetailsQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";

    private static readonly string[] SummaryHeaders =
    [
        "客人单号",
        "销售产品",
        "客人产品",
        "仓库产品",
        "扣账时间",
        "近视",
        "老花",
        "总数",
    ];

    private readonly ILeaveStockBatchQueryService _queryService;
    private readonly SkuInfoService _skuInfoService;
    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出库批次查询服务</param>
    /// <param name="skuInfoService">Sku信息服务</param>
    /// <param name="excelWriter">Excel 写端口</param>
    public ExportLeaveStockBatchDetailsQueryHandler(
        ILeaveStockBatchQueryService queryService,
        SkuInfoService skuInfoService,
        IExcelWriter excelWriter
    )
    {
        _queryService = queryService;
        _skuInfoService = skuInfoService;
        _excelWriter = excelWriter;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(
        ExportLeaveStockBatchDetailsQuery query,
        CancellationToken cancellationToken
    )
    {
        QtyTypeEnum qtyType = ResolveQtyType(query.QtyType);
        try
        {
            List<LeaveStockBatchDto> list = await _queryService.GetListByIdsAsync(
                query.Ids,
                cancellationToken
            );

            var workbook = new ExcelWorkbook();
            // 1. 总表
            WriteSummarySheet(workbook, list, qtyType);

            // 2. 明细总数
            var allSkuInfos = list.SelectMany(x => x.SkuInfos).ToList();

            if (allSkuInfos.Count > 0)
            {
                List<ExcelSheet> totalSheets = await _skuInfoService.WriteSheetsAsync(
                    allSkuInfos,
                    "明细总数",
                    isShowEmpty: false,
                    qtyType,
                    cancellationToken
                );
                foreach (ExcelSheet sheet in totalSheets)
                {
                    workbook.AddSheet(sheet);
                }
            }

            // 3. 按 (产品, 仓库) 分 sheet
            foreach (LeaveStockBatchDto batch in list)
            {
                var keys = batch
                    .SkuInfos.Select(x => new
                    {
                        x.SalesSpuId,
                        x.CustomerSpuId,
                        x.SpuId,
                        x.WarehouseId,
                        x.SalesSpuCode,
                        x.CustomerSpuCode,
                        x.SpuCode,
                        x.WarehouseCode,
                    })
                    .Distinct()
                    .ToList();
                foreach (var key in keys)
                {
                    var items = batch
                        .SkuInfos.Where(x =>
                            x.SpuId == key.SpuId && x.WarehouseId == key.WarehouseId
                        )
                        .ToList();

                    string sheetName =
                        $"{batch.RelationCustomerOrderNumber}({key.SpuCode})({key.WarehouseCode})";
                    List<ExcelSheet> sheets = await _skuInfoService.WriteSheetsAsync(
                        items,
                        sheetName,
                        isShowEmpty: false,
                        qtyType,
                        cancellationToken
                    );
                    foreach (ExcelSheet sheet in sheets)
                    {
                        workbook.AddSheet(sheet);
                        sheet.InsertRow(1);
                        sheet.Cell(1, 1).Value = "客人单号:";
                        sheet.Cell(1, 2).Value = batch.RelationCustomerOrderNumber;
                        sheet.Cell(1, 4).Value = "销售产品:";
                        sheet.Cell(1, 5).Value = key.SalesSpuCode;
                        sheet.Cell(1, 7).Value = "仓库产品:";
                        sheet.Cell(1, 8).Value = key.SpuCode;
                        sheet.Cell(1, 10).Value = "客人产品:";
                        sheet.Cell(1, 11).Value = key.CustomerSpuCode;
                        sheet.Cell(1, 13).Value = "扣账时间:";
                        sheet.Cell(1, 14).Value =
                            batch.FinishedTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? string.Empty;
                        sheet.AutoBorder = true;
                    }
                }
            }
            byte[] buffer = _excelWriter.Write(workbook);
            string fileName = "出库批次明细列表" + DateTime.Now.ToString(FileTimeFormat) + ".xlsx";
            return new FileDto(fileName, buffer, MimeTypes.GetByFileName(fileName));
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"导出出库批次明细失败: {exception.Message}");
        }
    }

    /// <summary>
    /// 写总表
    /// </summary>
    /// <param name="workbook">工作簿</param>
    /// <param name="list">出库批次列表</param>
    /// <param name="qtyType">数量类型</param>
    private static void WriteSummarySheet(
        ExcelWorkbook workbook,
        List<LeaveStockBatchDto> list,
        QtyTypeEnum qtyType
    )
    {
        ExcelSheet sheet = workbook.AddSheet("总表");
        for (int i = 0; i < SummaryHeaders.Length; i++)
        {
            ExcelCell cell = sheet.Cell(1, i + 1);
            cell.Value = SummaryHeaders[i];
            cell.Style.FontBold = true;
        }

        int rowIndex = 2;
        foreach (LeaveStockBatchDto batch in list)
        {
            string salesSpuCodes = string.Join(
                " , ",
                batch
                    .SkuInfos.Select(x => x.SalesSpuCode)
                    .Where(x => !string.IsNullOrEmpty(x))
                    .Distinct()
            );
            string spuCodes = string.Join(
                " , ",
                batch
                    .SkuInfos.Select(x => x.SpuCode)
                    .Where(x => !string.IsNullOrEmpty(x))
                    .Distinct()
            );
            string customerSpuCodes = string.Join(
                " , ",
                batch
                    .SkuInfos.Select(x => x.CustomerSpuCode)
                    .Where(x => !string.IsNullOrEmpty(x))
                    .Distinct()
            );
            bool isSemiProduct = string.Equals(
                batch.ProductType,
                nameof(ProductTypeEnum.SemiProduct),
                StringComparison.Ordinal
            );
            sheet.Cell(rowIndex, 1).Value = batch.RelationCustomerOrderNumber;
            sheet.Cell(rowIndex, 2).Value = salesSpuCodes;
            sheet.Cell(rowIndex, 3).Value = customerSpuCodes;
            sheet.Cell(rowIndex, 4).Value = spuCodes;
            sheet.Cell(rowIndex, 5).Value =
                batch.FinishedTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? string.Empty;
            if (!isSemiProduct)
            {
                sheet.Cell(rowIndex, 6).Value = batch
                    .SkuInfos.Where(x => (x.SpecAttributes?.Sph ?? 0) <= 0)
                    .Sum(x => PickQty(x, qtyType));
                sheet.Cell(rowIndex, 7).Value = batch
                    .SkuInfos.Where(x => (x.SpecAttributes?.Sph ?? 0) > 0)
                    .Sum(x => PickQty(x, qtyType));
            }
            sheet.Cell(rowIndex, 8).Value = batch.SkuInfos.Sum(x => PickQty(x, qtyType));
            rowIndex++;
        }
    }

    /// <summary>
    /// 取数量类型
    /// </summary>
    /// <param name="qtyType">数量类型文本</param>
    /// <returns>数量类型</returns>
    private static QtyTypeEnum ResolveQtyType(string? qtyType)
    {
        if (
            !qtyType.IsNullOrWhiteSpace()
            && Enum.TryParse(qtyType, ignoreCase: true, out QtyTypeEnum parsed)
        )
        {
            return parsed;
        }

        return QtyTypeEnum.Qty;
    }

    /// <summary>
    /// 按数量类型取数量
    /// </summary>
    /// <param name="skuInfo">产品明细</param>
    /// <param name="qtyType">数量类型</param>
    /// <returns>数量</returns>
    private static double PickQty(SkuInfoDto skuInfo, QtyTypeEnum qtyType)
    {
        return qtyType == QtyTypeEnum.LeaveStockQty ? skuInfo.LeaveStockQty ?? 0 : skuInfo.Qty;
    }
}
