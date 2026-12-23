using MXERP.Application.Abstractions.Reports;
using MXERP.Application.Attachments.Queries;
using MXERP.Application.BulkOrderItems.Queries;
using MXERP.Application.BulkOrders.Queries;
using MXERP.Application.Common.Attributes;
using MXERP.Application.Common.Dtos;
using MXERP.Application.Common.Reports;
using MXERP.Application.Diameters.Queries;
using MXERP.Application.SalesSpus.Queries;
using MXERP.Application.Skus.Queries;
using MXERP.Application.Spus.Queries;
using MXERP.Application.Warehouses.Queries;
using MXERP.Common.Responses;
using MXERP.Domain.Attachments;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.LeaveStockBatches.Queries;

/// <summary>
/// 导出出库批次捡料单
/// </summary>
/// <remarks>
/// 与 Java 侧 ExportLeaveStockBatchBillQueryHandler 对齐: 用 FastReport 渲染 wwwroot/Reports 下的
/// EndProductPickingBill.frx(成品) 或 SemiProductPickingBill.frx(半成品), 输出 .fpx 预编译报表。
/// </remarks>
public sealed class ExportLeaveStockBatchBillQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="ids">出库批次Id列表</param>
    public ExportLeaveStockBatchBillQuery(List<long> ids)
    {
        Ids = ids ?? [];
    }

    /// <summary>
    /// 出库批次Id列表
    /// </summary>
    public List<long> Ids { get; private set; }
}

/// <summary>
/// 导出出库批次捡料单处理器
/// </summary>
[TransientService]
public sealed class ExportLeaveStockBatchBillQueryHandler
    : IQueryHandler<ExportLeaveStockBatchBillQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const int DegreesStep = 25;
    private const string ContentType = "application/octet-stream";
    private const string EndProductTemplate = "EndProductPickingBill";
    private const string SemiProductTemplate = "SemiProductPickingBill";

    private readonly ILeaveStockBatchQueryService _queryService;
    private readonly IDiameterQueryService _diameterQueryService;
    private readonly ISkuQueryService _skuQueryService;
    private readonly IFastReportRenderer _renderer;
    private readonly IBulkOrderQueryService _bulkOrderQueryService;
    private readonly IBulkOrderItemQueryService _bulkOrderItemQueryService;
    private readonly ISpuQueryService _spuQueryService;
    private readonly IWarehouseQueryService _warehouseQueryService;
    private readonly IAttachmentFileReader _attachmentFileReader;
    private readonly ISalesSpuQueryService _salesSpuQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="queryService">出库批次查询服务</param>
    /// <param name="diameterQueryService">直径查询服务</param>
    /// <param name="skuQueryService">Sku 查询服务</param>
    /// <param name="renderer">报表渲染器</param>
    /// <param name="bulkOrderQueryService">批量订单查询服务</param>
    /// <param name="bulkOrderItemQueryService">批量订单项查询服务</param>
    /// <param name="spuQueryService">产品查询服务</param>
    /// <param name="warehouseQueryService">仓库查询服务</param>
    /// <param name="attachmentFileReader">附件文件读取器</param>
    /// <param name="salesSpuQueryService">销售产品查询服务</param>
    public ExportLeaveStockBatchBillQueryHandler(
        ILeaveStockBatchQueryService queryService,
        IDiameterQueryService diameterQueryService,
        ISkuQueryService skuQueryService,
        IFastReportRenderer renderer,
        IBulkOrderQueryService bulkOrderQueryService,
        IBulkOrderItemQueryService bulkOrderItemQueryService,
        ISpuQueryService spuQueryService,
        IWarehouseQueryService warehouseQueryService,
        IAttachmentFileReader attachmentFileReader,
        ISalesSpuQueryService salesSpuQueryService
    )
    {
        _queryService = queryService;
        _diameterQueryService = diameterQueryService;
        _skuQueryService = skuQueryService;
        _renderer = renderer;
        _bulkOrderQueryService = bulkOrderQueryService;
        _bulkOrderItemQueryService = bulkOrderItemQueryService;
        _spuQueryService = spuQueryService;
        _warehouseQueryService = warehouseQueryService;
        _attachmentFileReader = attachmentFileReader;
        _salesSpuQueryService = salesSpuQueryService;
    }

    /// <inheritdoc />
    public async Task<FileDto> HandleAsync(
        ExportLeaveStockBatchBillQuery query,
        CancellationToken cancellationToken
    )
    {
        List<LeaveStockBatchDto> list = await _queryService.GetListByIdsAsync(
            query.Ids,
            cancellationToken
        );
        if (list.Count == 0)
        {
            throw new UserFriendlyException("出库批次不存在!");
        }

        List<DiameterDto> diameters = await _diameterQueryService.GetListAsync(cancellationToken);
        bool isEndProduct = string.Equals(
            list[0].ProductType,
            nameof(ProductTypeEnum.EndProduct),
            StringComparison.Ordinal
        );

        MemoryStream stream;
        if (isEndProduct)
        {
            List<EndProductPickingBillRow> bills = await BuildEndProductBillsAsync(
                list,
                diameters,
                cancellationToken
            );
            stream = _renderer.Render(EndProductTemplate, bills);
        }
        else
        {
            List<SemiProductPickingBillRow> bills = await BuildSemiProductBillsAsync(
                list,
                cancellationToken
            );
            stream = _renderer.Render(SemiProductTemplate, bills);
        }

        if (stream.Length == 0)
        {
            throw new UserFriendlyException("出库单生成失败!");
        }

        string fileName = "出库单" + DateTime.Now.ToString(FileTimeFormat) + ".fpx";
        return new FileDto(fileName, stream.ToArray(), ContentType);
    }

    // ==================== 成品 ====================

    /// <summary>
    /// 构建成品捡料单
    /// </summary>
    /// <param name="list">出库批次列表</param>
    /// <param name="diameters">直径列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>成品捡料单列表</returns>
    private async Task<List<EndProductPickingBillRow>> BuildEndProductBillsAsync(
        List<LeaveStockBatchDto> list,
        List<DiameterDto> diameters,
        CancellationToken cancellationToken
    )
    {
        List<EndProductPickingBillRow> bills = [];

        foreach (LeaveStockBatchDto batch in list)
        {
            if (batch.SkuInfos.Count == 0)
            {
                continue;
            }

            LeaveStockBatchItemDto salesBatchItem = batch.SkuInfos[0];
            BulkOrderDto? bulkOrder = await FindBulkOrderAsync(batch.RelationId, cancellationToken);
            BulkOrderItemDto bulkOrderItem = await FindBulkOrderItemAsync(
                batch,
                bulkOrder,
                salesBatchItem,
                cancellationToken
            );
            List<PickingGlassesBagRow> glassesBags = await LoadGlassesBagsAsync(
                bulkOrderItem,
                salesBatchItem,
                cancellationToken
            );

            foreach (
                IGrouping<
                    (long? SalesSpuId, long? SpuId, long? WarehouseId),
                    LeaveStockBatchItemDto
                > group in batch.SkuInfos.GroupBy(x => (x.SalesSpuId, x.SpuId, x.WarehouseId))
            )
            {
                List<LeaveStockBatchItemDto> items = group.ToList();
                if (items.Sum(x => x.Qty) <= 0)
                {
                    continue;
                }

                long spuId = group.Key.SpuId ?? 0;
                long warehouseId = group.Key.WarehouseId ?? 0;
                long salesSpuId = group.Key.SalesSpuId ?? 0;
                var salesSpu = await _salesSpuQueryService.GetByIdAsync(
                    salesSpuId,
                    cancellationToken
                );
                if (salesSpu is null)
                {
                    throw new UserFriendlyException("销售产品不存在!");
                }

                SpuDto? spu = await _spuQueryService.GetByIdAsync(spuId, cancellationToken);
                if (spu is null)
                {
                    throw new UserFriendlyException("产品不存在!");
                }

                WarehouseDto? warehouse = await _warehouseQueryService.GetByIdAsync(
                    warehouseId,
                    cancellationToken
                );
                if (warehouse is null)
                {
                    throw new UserFriendlyException("仓库不存在!");
                }

                List<SkuRangeDto> skus = await _skuQueryService.GetSkuRangesBySpuIdsAsync(
                    [spuId],
                    cancellationToken
                );

                List<EndProductCell> endProducts = [];
                foreach (LeaveStockBatchItemDto item in items)
                {
                    SkuRangeDto? sku = skus.FirstOrDefault(x => x.SkuId == item.SkuId);
                    if (sku is null)
                    {
                        continue;
                    }

                    int sph = (sku.SpecAttributes?.Sph ?? 0);
                    int cyl = (sku.SpecAttributes?.Cyl ?? 0);
                    int? size = AttributeValueReader.Get(item.OtherAttributes, "Size").ToInt();
                    endProducts.Add(
                        new EndProductCell(
                            DegreesTypeEnumExtensions.FromSph(sph),
                            sph,
                            cyl,
                            size,
                            FindDiameterColor(diameters, size),
                            item.Qty
                        )
                    );
                }

                List<DegreesTypeEnum> degreesTypes = endProducts
                    .Select(x => x.DegreesType)
                    .Distinct()
                    .OrderByDescending(x => x)
                    .ToList();

                foreach (DegreesTypeEnum degreesType in degreesTypes)
                {
                    List<EndProductCell> degreesGroup = endProducts
                        .Where(x => x.DegreesType == degreesType)
                        .ToList();
                    EndProductPickingBillRow bill = BuildEndProductBill(
                        batch,
                        salesBatchItem,
                        bulkOrder,
                        bulkOrderItem,
                        salesSpu,
                        spu,
                        warehouse,
                        degreesType,
                        degreesGroup.Min(x => x.Sph),
                        degreesGroup.Max(x => x.Sph),
                        degreesGroup.Min(x => x.Cyl),
                        degreesGroup.Max(x => x.Cyl),
                        degreesGroup,
                        diameters
                    );

                    bill.GlassesBags.AddRange(glassesBags);
                    if (bill.SkuInfos.Sum(x => x.Qty ?? 0) > 0)
                    {
                        bills.Add(bill);
                    }
                }
            }
        }

        foreach (EndProductPickingBillRow bill in bills)
        {
            bill.SkuInfos = bill.SkuInfos.OrderBy(x => Math.Abs(x.SPH)).ToList();
        }

        return bills;
    }

    /// <summary>
    /// 组装单个成品捡料单
    /// </summary>
    private static EndProductPickingBillRow BuildEndProductBill(
        LeaveStockBatchDto batch,
        LeaveStockBatchItemDto salesBatchItem,
        BulkOrderDto? bulkOrder,
        BulkOrderItemDto bulkOrderItem,
        SalesSpuDto salesSpu,
        SpuDto spu,
        WarehouseDto warehouse,
        DegreesTypeEnum degreesType,
        int minSph,
        int maxSph,
        int minCyl,
        int maxCyl,
        List<EndProductCell> group,
        List<DiameterDto> diameters
    )
    {
        var bill = new EndProductPickingBillRow()
        {
            Id = Guid.NewGuid().ToString(),
            Type = batch.LeaveStockPlanId is null ? "订购" : "抽仓",
            BatchNumber = batch.Number,
            OrderNumber = batch.RelationNumber,
            CustomerOrderNumber = batch.RelationCustomerOrderNumber,
            OrderRef = batch.RelationOrderRef,
            CustomerPONumber = batch.RelationCustomerPONumber,
            TransportWay = bulkOrder?.TransportWay,
            StoreCode = batch.StoreCode,
            StoreName = batch.StoreName,
            CustomerGroupCode = batch.CustomerGroupCode,
            CustomerGroupName = batch.CustomerGroupName,
            SupplierCode = spu.SupplierCode,
            SupplierName = spu.SupplierName,
            SupplierNumber = spu.SupplierNumber,
            SalesSpuCode = salesBatchItem.SalesSpuCode,
            SalesSpuName = salesBatchItem.SalesSpuName,
            SalesSpuDescription = salesBatchItem.SalesSpuDescription,
            CustomerSpuCode = salesBatchItem.CustomerSpuCode,
            CustomerSpuBagNumber = salesBatchItem.CustomerSpuBagNumber,
            BrandCode = salesBatchItem.BrandCode,
            BrandName = salesBatchItem.BrandName,
            SpuCode = spu.Code,
            SpuName = spu.Name,
            WarehouseCode = warehouse.Code,
            WarehouseName = warehouse.Name,
            DegreesType = degreesType.ToValue(),
            PacketInfo = bulkOrderItem.PacketInfo.IsNullOrWhiteSpace()
                ? salesSpu.BulkOrderPacketInfo
                : bulkOrderItem.PacketInfo,
            Remark = bulkOrder?.Remark,
            DetailRemark = bulkOrderItem.Remark,
            DeliveryOn = bulkOrder?.DeliveryOn,
            OrderOn = bulkOrder?.CreationTime,
            Qty = ToIntRound(bulkOrderItem.Qty),
            DeductQty = ToIntRound(bulkOrderItem.DeductQty),
            CustomizedQty = ToIntRound(bulkOrderItem.CustomizedQty),
            LeaveStockQty = ToIntRound(bulkOrderItem.LeaveStockQty),
            OweQty = ToIntRound(bulkOrderItem.OweQty),
            Shelf =
                degreesType == DegreesTypeEnum.FuSan
                    ? Str(AttributeValueReader.Get(spu.Attributes, "Shelf1"))
                    : Str(AttributeValueReader.Get(spu.Attributes, "Shelf2")),
        };

        bill.WorkSteps = batch
            .LeaveStockBatchWorkSteps.Select(x => new PickingWorkStepRow
            {
                Sequence = x.Sequence,
                WorkStepCode = x.WorkStepCode,
                WorkStepName = x.WorkStepName,
            })
            .ToList();

        if (batch.LeaveStockPlanId is null)
        {
            bill.Type = bill.Type + " " + (batch.Remark ?? string.Empty);
        }

        for (int sph = minSph; sph <= maxSph; sph += DegreesStep)
        {
            for (int cyl = minCyl; cyl <= maxCyl; cyl += DegreesStep)
            {
                var row = new EndProductPickingSkuRow()
                {
                    DegreesType = degreesType.ToValue(),
                    SPH = sph,
                    CYL = cyl,
                };
                EndProductCell? matched = group.FirstOrDefault(x => x.Sph == sph && x.Cyl == cyl);
                if (matched is not null && matched.Qty > 0)
                {
                    row.Qty = ToIntRound(matched.Qty);
                    if (matched.Color is not null)
                    {
                        row.Color = matched.Color;
                        DiameterDto? diameter = diameters.FirstOrDefault(x =>
                            x.Size == matched.Size
                        );
                        if (
                            diameter is not null
                            && bill.Diameters.All(x => x.Size != diameter.Size)
                        )
                        {
                            bill.Diameters.Add(
                                new PickingDiameterRow
                                {
                                    Size = diameter.Size,
                                    Color = diameter.Color,
                                    FontColor = diameter.FontColor,
                                }
                            );
                        }
                    }
                }

                bill.SkuInfos.Add(row);
            }
        }

        if (degreesType == DegreesTypeEnum.FuSan)
        {
            bill.SkuInfos = bill
                .SkuInfos.OrderByDescending(x => x.SPH)
                .ThenByDescending(x => x.CYL)
                .ToList();
        }

        bill.Total = bill.SkuInfos.Sum(x => x.Qty ?? 0);
        return bill;
    }

    // ==================== 半成品 ====================

    /// <summary>
    /// 构建半成品捡料单
    /// </summary>
    /// <param name="list">出库批次列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>半成品捡料单列表</returns>
    private async Task<List<SemiProductPickingBillRow>> BuildSemiProductBillsAsync(
        List<LeaveStockBatchDto> list,
        CancellationToken cancellationToken
    )
    {
        List<SemiProductPickingBillRow> bills = [];

        foreach (LeaveStockBatchDto batch in list)
        {
            if (batch.SkuInfos.Count == 0)
            {
                continue;
            }

            LeaveStockBatchItemDto salesBatchItem = batch.SkuInfos[0];
            BulkOrderDto? bulkOrder = await FindBulkOrderAsync(batch.RelationId, cancellationToken);
            BulkOrderItemDto bulkOrderItem = await FindBulkOrderItemAsync(
                batch,
                bulkOrder,
                salesBatchItem,
                cancellationToken
            );
            List<PickingGlassesBagRow> glassesBags = await LoadGlassesBagsAsync(
                bulkOrderItem,
                salesBatchItem,
                cancellationToken
            );

            foreach (
                IGrouping<
                    (long? SalesSpuId, long? SpuId, long? WarehouseId),
                    LeaveStockBatchItemDto
                > group in batch.SkuInfos.GroupBy(x => (x.SalesSpuId, x.SpuId, x.WarehouseId))
            )
            {
                List<LeaveStockBatchItemDto> items = group.ToList();
                if (items.Sum(x => x.Qty) <= 0)
                {
                    continue;
                }

                long spuId = group.Key.SpuId ?? 0;
                long warehouseId = group.Key.WarehouseId ?? 0;
                long salesSpuId = group.Key.SalesSpuId ?? 0;
                var salesSpu = await _salesSpuQueryService.GetByIdAsync(
                    salesSpuId,
                    cancellationToken
                );
                if (salesSpu is null)
                {
                    throw new UserFriendlyException("销售产品不存在!");
                }
                SpuDto? spu = await _spuQueryService.GetByIdAsync(spuId, cancellationToken);
                if (spu is null)
                {
                    throw new UserFriendlyException("产品不存在!");
                }

                WarehouseDto? warehouse = await _warehouseQueryService.GetByIdAsync(
                    warehouseId,
                    cancellationToken
                );
                if (warehouse is null)
                {
                    throw new UserFriendlyException("仓库不存在!");
                }

                List<SkuRangeDto> skus = await _skuQueryService.GetSkuRangesBySpuIdsAsync(
                    [spuId],
                    cancellationToken
                );

                List<SemiProductCell> semiProducts = [];
                foreach (LeaveStockBatchItemDto item in items)
                {
                    SkuRangeDto? sku = skus.FirstOrDefault(x => x.SkuId == item.SkuId);
                    if (sku is null)
                    {
                        continue;
                    }

                    semiProducts.Add(
                        new SemiProductCell(
                            (sku.SpecAttributes?.Diameter ?? 0),
                            (sku.SpecAttributes?.Base ?? 0),
                            (sku.SpecAttributes?.Add ?? 0),
                            sku.SpecAttributes?.EyeType,
                            Str(
                                AttributeValueReader.Get(item.OtherAttributes, "CustomerOrderCode")
                            ),
                            item.Qty
                        )
                    );
                }

                var bill = new SemiProductPickingBillRow()
                {
                    Id = Guid.NewGuid().ToString(),
                    Type = batch.LeaveStockPlanId is null ? "订购" : "抽仓",
                    BatchNumber = batch.Number,
                    OrderNumber = batch.RelationNumber,
                    CustomerOrderNumber = batch.RelationCustomerOrderNumber,
                    OrderRef = batch.RelationOrderRef,
                    CustomerPONumber = batch.RelationCustomerPONumber,
                    TransportWay = bulkOrder?.TransportWay,
                    StoreCode = batch.StoreCode,
                    StoreName = batch.StoreName,
                    CustomerGroupCode = batch.CustomerGroupCode,
                    CustomerGroupName = batch.CustomerGroupName,
                    SupplierCode = spu.SupplierCode,
                    SupplierName = spu.SupplierName,
                    SupplierNumber = spu.SupplierNumber,
                    SalesSpuCode = salesBatchItem.SalesSpuCode,
                    SalesSpuName = salesBatchItem.SalesSpuName,
                    SalesSpuDescription = salesBatchItem.SalesSpuDescription,
                    CustomerSpuCode = salesBatchItem.CustomerSpuCode,
                    CustomerSpuBagNumber = salesBatchItem.CustomerSpuBagNumber,
                    BrandCode = salesBatchItem.BrandCode,
                    BrandName = salesBatchItem.BrandName,
                    SpuCode = spu.Code,
                    SpuName = spu.Name,
                    WarehouseCode = warehouse.Code,
                    WarehouseName = warehouse.Name,
                    PacketInfo = bulkOrderItem.PacketInfo.IsNullOrWhiteSpace()
                        ? salesSpu.BulkOrderPacketInfo
                        : bulkOrderItem.PacketInfo,
                    Remark = bulkOrder?.Remark,
                    DetailRemark = bulkOrderItem.Remark,
                    DeliveryOn = bulkOrder?.DeliveryOn,
                    OrderOn = bulkOrder?.CreationTime,
                    Qty = ToIntRound(bulkOrderItem.Qty),
                    DeductQty = ToIntRound(bulkOrderItem.DeductQty),
                    CustomizedQty = ToIntRound(bulkOrderItem.CustomizedQty),
                    LeaveStockQty = ToIntRound(bulkOrderItem.LeaveStockQty),
                    OweQty = ToIntRound(bulkOrderItem.OweQty),
                };

                bill.WorkSteps = batch
                    .LeaveStockBatchWorkSteps.Select(x => new PickingWorkStepRow
                    {
                        Sequence = x.Sequence,
                        WorkStepCode = x.WorkStepCode,
                        WorkStepName = x.WorkStepName,
                    })
                    .ToList();

                if (batch.LeaveStockPlanId is null)
                {
                    bill.Type = bill.Type + " " + (batch.Remark ?? string.Empty);
                }

                List<SemiKey> keys = semiProducts
                    .Select(x => new SemiKey(x.Diameter, x.Base, x.Add, x.CustomerOrderCode))
                    .Distinct()
                    .OrderBy(x => x.Diameter)
                    .ThenBy(x => x.Base)
                    .ThenBy(x => x.Add)
                    .ToList();

                foreach (SemiKey key in keys)
                {
                    List<SemiProductCell> rangeGroup = semiProducts
                        .Where(x =>
                            x.Diameter == key.Diameter
                            && x.Base == key.Base
                            && x.Add == key.Add
                            && string.Equals(
                                x.CustomerOrderCode,
                                key.CustomerOrderCode,
                                StringComparison.Ordinal
                            )
                        )
                        .ToList();

                    bill.Ranges.Add(
                        new SemiProductPickingRangeRow
                        {
                            Diameter = key.Diameter,
                            Base = key.Base,
                            Add = key.Add,
                            CustomerOrderCode = key.CustomerOrderCode,
                            RLQty = PickQty(rangeGroup, nameof(EyeTypeEnum.RL)),
                            RQty = PickQty(rangeGroup, nameof(EyeTypeEnum.R)),
                            LQty = PickQty(rangeGroup, nameof(EyeTypeEnum.L)),
                        }
                    );
                }

                bill.GlassesBags.AddRange(glassesBags);
                bill.Total = bill.Ranges.Sum(x => (x.RLQty ?? 0) + (x.RQty ?? 0) + (x.LQty ?? 0));
                if (bill.Total > 0)
                {
                    bills.Add(bill);
                }
            }
        }

        return bills;
    }

    // ==================== 辅助 ====================

    /// <summary>
    /// 查批量订单
    /// </summary>
    private async Task<BulkOrderDto?> FindBulkOrderAsync(
        long relationId,
        CancellationToken cancellationToken
    )
    {
        return await _bulkOrderQueryService.FindByIdAsync(relationId, cancellationToken);
    }

    /// <summary>
    /// 查批量订单项并校验业务单类型
    /// </summary>
    private async Task<BulkOrderItemDto> FindBulkOrderItemAsync(
        LeaveStockBatchDto batch,
        BulkOrderDto? bulkOrder,
        LeaveStockBatchItemDto salesBatchItem,
        CancellationToken cancellationToken
    )
    {
        BulkOrderItemDto? item = null;
        if (bulkOrder is not null)
        {
            List<BulkOrderItemDto> items = await _bulkOrderItemQueryService.GetListByBulkOrderIdAsync(
                bulkOrder.Id,
                cancellationToken
            );
            item = items.FirstOrDefault(x => x.SalesSpuId == salesBatchItem.SalesSpuId);
        }

        if (item is null)
        {
            throw new UserFriendlyException(
                $"批量订单项销售产品{salesBatchItem.SalesSpuId}不存在!"
            );
        }

        if (
            !string.Equals(
                batch.RelationType,
                nameof(BusinessOrderTypeEnum.BulkOrder),
                StringComparison.Ordinal
            )
        )
        {
            throw new UserFriendlyException(
                $"出库批次号{batch.Number}业务单类型不是批量订单,不允许打印!"
            );
        }

        return item;
    }

    /// <summary>
    /// 加载镜袋
    /// </summary>
    /// <remarks>
    /// 对齐 Java 侧口径: 先取批量订单项附件, 没有则客人产品(有 CustomerSpuId 时) 否则销售产品附件;
    /// 仍然没有就给一个空镜袋, 单张图读取失败按没有处理。
    /// </remarks>
    /// <param name="bulkOrderItem">批量订单项</param>
    /// <param name="salesBatchItem">出库批次首项</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>镜袋行列表</returns>
    private async Task<List<PickingGlassesBagRow>> LoadGlassesBagsAsync(
        BulkOrderItemDto bulkOrderItem,
        LeaveStockBatchItemDto salesBatchItem,
        CancellationToken cancellationToken
    )
    {
        List<byte[]> contents = salesBatchItem.CustomerSpuId is not null
            ? await _attachmentFileReader.GetContentsAsync(
                nameof(AttachmentOwnerTypeEnum.CustomerLens),
                salesBatchItem.CustomerSpuId,
                cancellationToken
            )
            : await _attachmentFileReader.GetContentsAsync(
                nameof(AttachmentOwnerTypeEnum.SalesLens),
                salesBatchItem.SalesSpuId,
                cancellationToken
            );

        if (contents.Count == 0)
        {
            return [new PickingGlassesBagRow()];
        }

        return contents.Select(x => new PickingGlassesBagRow { File = x }).ToList();
    }

    /// <summary>
    /// 取分组内某眼别数量
    /// </summary>
    private static int? PickQty(List<SemiProductCell> group, string eyeType)
    {
        SemiProductCell? cell = group.FirstOrDefault(x =>
            string.Equals(x.EyeType, eyeType, StringComparison.Ordinal)
        );
        return cell is null ? null : ToIntRound(cell.Qty);
    }

    /// <summary>
    /// 按直径取颜色
    /// </summary>
    private static string? FindDiameterColor(List<DiameterDto> diameters, int? size)
    {
        if (size is null)
        {
            return null;
        }

        return diameters.FirstOrDefault(x => x.Size == size.Value)?.Color;
    }

    /// <summary>
    /// 转整数字面量
    /// </summary>
    private static int ToIntRound(double value)
    {
        return (int)Math.Round(value, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// 转字符串
    /// </summary>
    private static string? Str(object? value)
    {
        return value?.ToString();
    }

    /// <summary>
    /// 成品度数格
    /// </summary>
    private sealed record EndProductCell(
        DegreesTypeEnum DegreesType,
        int Sph,
        int Cyl,
        int? Size,
        string? Color,
        double Qty
    );

    /// <summary>
    /// 半成品度数格
    /// </summary>
    private sealed record SemiProductCell(
        int Diameter,
        int Base,
        int Add,
        string? EyeType,
        string? CustomerOrderCode,
        double Qty
    );

    /// <summary>
    /// 半成品分组键
    /// </summary>
    private sealed record SemiKey(int Diameter, int Base, int Add, string? CustomerOrderCode);
}
