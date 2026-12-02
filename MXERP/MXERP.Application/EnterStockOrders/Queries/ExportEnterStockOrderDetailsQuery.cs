using System.Globalization;
using MXERP.Application.Common.Contracts;
using MXERP.Common.Excel;
using MXERP.Common.Responses;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.EnterStockOrders.Queries;

/// <summary>
/// 导出入库单明细列表: 对应 Java 侧 ExportEnterStockOrderDetailsQuery
/// </summary>
/// <remarks>
/// 与 Java 一致: 逐单据逐 (产品, 仓库) 组合生成成品度数矩阵 sheet, 一个组合一个 zip 条目。
/// </remarks>
public sealed class ExportEnterStockOrderDetailsQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">入库单Id列表</param>
    public ExportEnterStockOrderDetailsQuery(List<long> ids)
    {
        Ids = ids ?? [];
    }

    /// <summary>
    /// 入库单Id列表
    /// </summary>
    public List<long> Ids { get; private set; }
}

/// <summary>
/// 导出入库单明细列表处理器
/// </summary>
public sealed class ExportEnterStockOrderDetailsQueryHandler : IQueryHandler<ExportEnterStockOrderDetailsQuery, FileDto>
{
    private readonly IEnterStockOrderQueryService _queryService;
    private readonly IEndProductSheetBuilder _sheetBuilder;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">入库单查询服务</param>
    /// <param name="sheetBuilder">成品度数矩阵导出器</param>
    public ExportEnterStockOrderDetailsQueryHandler(IEnterStockOrderQueryService queryService, IEndProductSheetBuilder sheetBuilder)
    {
        _queryService = queryService;
        _sheetBuilder = sheetBuilder;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(ExportEnterStockOrderDetailsQuery query, CancellationToken cancellationToken = default)
    {
        List<EnterStockOrderDto> orders = await _queryService.GetListByIdsAsync(query.Ids, cancellationToken);
        List<EndProductSheetExportRequest> requests = [];

        try
        {
            foreach (EnterStockOrderDto order in orders)
            {
                // Java: 同一单据内按 (SpuId, WarehouseId) 去重, 每个组合一份 xlsx
                foreach ((long? spuId, long? warehouseId) in order.SkuInfos
                    .Select(x => (x.SpuId, x.WarehouseId))
                    .Distinct())
                {
                    List<EnterStockOrderItemDto> items = order.SkuInfos
                        .Where(x => x.SpuId == spuId && x.WarehouseId == warehouseId)
                        .ToList();

                    requests.Add(new EndProductSheetExportRequest(
                        order.Number,
                        spuId,
                        null,
                        warehouseId,
                        items,
                        autoSetColumnWidth: false));
                }
            }

            byte[] buffer = await _sheetBuilder.BuildZipAsync(requests, cancellationToken);
            string fileName = $"入库单明细列表{DateTime.Now.ToString("yyyyMMddHHmmssfff", CultureInfo.InvariantCulture)}.zip";

            return new FileDto(fileName, buffer, ExcelContentType.Zip);
        }
        catch (Exception exception) when (exception is not BusinessException)
        {
            throw new UserFriendlyException($"导出入库单明细失败: {exception.Message}");
        }
    }
}
