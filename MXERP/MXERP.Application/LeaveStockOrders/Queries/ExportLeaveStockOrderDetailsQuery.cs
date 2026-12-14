using MXERP.Application.Common.Excel;
using MXERP.Application.Warehouses.Queries;
using MXERP.Common.Compression;
using MXERP.Common.Responses;
using Snow.DependencyInjection;
using Snow.Excel;
using Snow.Exceptions;
using Snow.Http;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockOrders.Queries;

/// <summary>
/// 导出出库单明细列表: 对应 Java 侧 ExportLeaveStockOrderDetailsQuery
/// </summary>
/// <remarks>
/// 与 Java 一致: 逐单据逐 (产品, 仓库) 组合生成成品度数矩阵 sheet, 一个组合一个 zip 条目,
/// 条目名为 单号-产品代码-产品名称-仓库代码-(数量).xlsx。
/// </remarks>
public sealed class ExportLeaveStockOrderDetailsQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">出库单Id列表</param>
    public ExportLeaveStockOrderDetailsQuery(List<long> ids)
    {
        Ids = ids ?? [];
    }

    /// <summary>
    /// 出库单Id列表
    /// </summary>
    public List<long> Ids { get; private set; }
}

/// <summary>
/// 导出出库单明细列表处理器
/// </summary>
[TransientService]
public sealed class ExportLeaveStockOrderDetailsQueryHandler : IQueryHandler<ExportLeaveStockOrderDetailsQuery, FileDto>
{
    private readonly ILeaveStockOrderQueryService _queryService;
    private readonly ISkuInfoService _skuInfoService;
    private readonly IWarehouseQueryService _warehouseQueryService;
    private readonly IExcelWriter _excelWriter;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出库单查询服务</param>
    /// <param name="skuInfoService">Sku 明细 Excel 服务</param>
    /// <param name="warehouseQueryService">仓库查询服务</param>
    /// <param name="excelWriter">Excel 写入器</param>
    public ExportLeaveStockOrderDetailsQueryHandler(
        ILeaveStockOrderQueryService queryService,
        ISkuInfoService skuInfoService,
        IWarehouseQueryService warehouseQueryService,
        IExcelWriter excelWriter)
    {
        _queryService = queryService;
        _skuInfoService = skuInfoService;
        _warehouseQueryService = warehouseQueryService;
        _excelWriter = excelWriter;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportLeaveStockOrderDetailsQuery query, CancellationToken cancellationToken = default)
    {
        List<LeaveStockOrderDto> orders = await _queryService.GetListByIdsAsync(query.Ids, cancellationToken);

        try
        {
            using var zipPackage = new ZipPackage();

            foreach (LeaveStockOrderDto order in orders)
            {
                // 同一单据内按 (SpuId, WarehouseId) 分组, 每个组合一份 xlsx
                foreach (var group in order.SkuInfos.GroupBy(x => (x.SpuId, x.WarehouseId)))
                {
                    if (group.Key.SpuId is null)
                    {
                        continue;
                    }

                    List<LeaveStockOrderItemDto> items = [.. group];
                    List<ExcelSheet> sheets = await _skuInfoService.WriteEndProductSheetsAsync(
                        items,
                        sheetName: null,
                        isShowEmpty: false,
                        cancellationToken: cancellationToken);

                    if (sheets.Count == 0)
                    {
                        continue;
                    }

                    var workbook = new ExcelWorkbook();
                    foreach (ExcelSheet sheet in sheets)
                    {
                        workbook.AddSheet(sheet);
                        sheet.Cell(1, 1).Value = order.Number;
                        sheet.Cell(1, 13).Value = items[0].SpuCode ?? string.Empty;
                        sheet.Cell(1, 16).Value = items[0].SpuName ?? string.Empty;
                        sheet.AutoBorder = true;
                    }

                    byte[] content = _excelWriter.Write(workbook);
                    string warehouseCode = string.Empty;

                    if (group.Key.WarehouseId is not null)
                    {
                        WarehouseDto? warehouse = await _warehouseQueryService.GetByIdAsync(
                            group.Key.WarehouseId.Value, cancellationToken);
                        warehouseCode = warehouse?.Code ?? string.Empty;
                    }

                    string entryName = string.Concat(
                        order.Number, "-",
                        items[0].SpuCode ?? string.Empty, "-",
                        items[0].SpuName ?? string.Empty, "-",
                        warehouseCode, "-(",
                        items.Sum(x => x.Qty).ToString("0.####"), ").xlsx");

                    await zipPackage.AddEntryAsync(entryName, content, cancellationToken);
                }
            }

            string fileName = $"出库单明细列表{DateTime.Now.ToString("yyyyMMddHHmmssfff")}.zip";

            return new FileDto(fileName, zipPackage.ToArray(), MimeTypes.GetByFileName(fileName));
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"导出出库单明细失败: {exception.Message}");
        }
    }
}
