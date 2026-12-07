using System.Globalization;
using MXERP.Application.Common.Contracts;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.PurchaseOrders.Queries;

/// <summary>
/// 导出采购单明细列表: 对应 Java 侧 ExportPurchaseOrderDetailsQuery
/// </summary>
/// <remarks>
/// 与 Java 一致: 逐单据逐 (产品, 仓库) 组合生成成品度数矩阵 sheet, 一个组合一个 zip 条目。
/// 采购单侧比入库单多一步自动列宽(Java 侧只有采购单调 autoSetWidth)。
/// </remarks>
public sealed class ExportPurchaseOrderDetailsQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">采购单Id列表</param>
    public ExportPurchaseOrderDetailsQuery(List<long> ids)
    {
        Ids = ids ?? [];
    }

    /// <summary>
    /// 采购单Id列表
    /// </summary>
    public List<long> Ids { get; private set; }
}

/// <summary>
/// 导出采购单明细列表处理器
/// </summary>
public sealed class ExportPurchaseOrderDetailsQueryHandler : IQueryHandler<ExportPurchaseOrderDetailsQuery, FileDto>
{
    private readonly IPurchaseOrderQueryService _queryService;
    private readonly IEndProductSheetBuilder _sheetBuilder;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">采购单查询服务</param>
    /// <param name="sheetBuilder">成品度数矩阵导出器</param>
    public ExportPurchaseOrderDetailsQueryHandler(IPurchaseOrderQueryService queryService, IEndProductSheetBuilder sheetBuilder)
    {
        _queryService = queryService;
        _sheetBuilder = sheetBuilder;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportPurchaseOrderDetailsQuery query, CancellationToken cancellationToken = default)
    {
        List<PurchaseOrderDto> orders = await _queryService.GetListByIdsAsync(query.Ids, cancellationToken);
        List<EndProductSheetExportRequest> requests = [];

        try
        {
            foreach (PurchaseOrderDto order in orders)
            {
                foreach ((long? spuId, long? warehouseId) in order.SkuInfos
                    .Select(x => (x.SpuId, x.WarehouseId))
                    .Distinct())
                {
                    List<PurchaseOrderItemDto> items = order.SkuInfos
                        .Where(x => x.SpuId == spuId && x.WarehouseId == warehouseId)
                        .ToList();

                    requests.Add(new EndProductSheetExportRequest(
                        order.Number,
                        spuId,
                        null,
                        warehouseId,
                        items,
                        autoSetColumnWidth: true));
                }
            }

            byte[] buffer = await _sheetBuilder.BuildZipAsync(requests, cancellationToken);
            string fileName = $"采购单明细列表{DateTime.Now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture)}.zip";

            return new FileDto(fileName, buffer, ExcelContentType.Zip);
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"导出采购单明细失败: {exception.Message}");
        }
    }
}
