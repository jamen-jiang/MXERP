using MXERP.Application.Abstractions.Reports;
using MXERP.Application.Attachments.Queries;
using MXERP.Application.BulkOrders.Queries;
using MXERP.Application.Common.Attributes;
using MXERP.Application.Common.Dtos;
using MXERP.Application.Common.Reports;
using MXERP.Application.Diameters.Queries;
using MXERP.Application.LeaveStockPlans.Queries;
using MXERP.Application.PurchasePlans.Queries;
using MXERP.Application.Skus.Queries;
using MXERP.Application.Spus.Queries;
using MXERP.Application.Warehouses.Queries;
using MXERP.Common.Responses;
using MXERP.Domain.Attachments;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;
using Snow.Exceptions;
using Snow.Messaging;

namespace MXERP.Application.BulkOrders.Queries;

/// <summary>
/// 导出批量订单捡料单
/// </summary>
/// <remarks>
/// 对应 Java ExportBulkOrderBillQuery: 成品走 EndProductPickingBill、半成品走 SemiProductPickingBill,
/// 由 FastReport 渲染后输出 .fpx。
/// </remarks>
public sealed class ExportBulkOrderBillQuery : IQuery<FileDto>
{
    /// <summary>
    /// 构造导出批量订单捡料单查询
    /// </summary>
    public ExportBulkOrderBillQuery() { }

    /// <summary>
    /// 构造导出批量订单捡料单查询
    /// </summary>
    /// <param name="id">批量订单Id</param>
    public ExportBulkOrderBillQuery(long id)
    {
        Id = id;
    }

    /// <summary>
    /// 批量订单Id
    /// </summary>
    public long Id { get; set; }
}

/// <summary>
/// 导出批量订单捡料单查询处理器
/// </summary>
[TransientService]
public sealed class ExportBulkOrderBillQueryHandler
    : IQueryHandler<ExportBulkOrderBillQuery, FileDto>
{
    private const string FileTimeFormat = "yyyyMMddHHmmssfff";
    private const string ContentType = "application/octet-stream";
    private const string EndProductTemplate = "EndProductPickingBill";
    private const string SemiProductTemplate = "SemiProductPickingBill";
    private const int DegreesStep = 25;

    private readonly IBulkOrderQueryService _bulkOrderQueryService;
    private readonly IDiameterQueryService _diameterQueryService;
    private readonly ISpuQueryService _spuQueryService;
    private readonly IWarehouseQueryService _warehouseQueryService;
    private readonly ISkuQueryService _skuQueryService;
    private readonly ILeaveStockPlanQueryService _leaveStockPlanQueryService;
    private readonly IPurchasePlanQueryService _purchasePlanQueryService;
    private readonly IAttachmentFileReader _attachmentFileReader;
    private readonly IFastReportRenderer _renderer;

    /// <summary>
    /// 构造导出批量订单捡料单查询处理器
    /// </summary>
    public ExportBulkOrderBillQueryHandler(
        IBulkOrderQueryService bulkOrderQueryService,
        IDiameterQueryService diameterQueryService,
        ISpuQueryService spuQueryService,
        IWarehouseQueryService warehouseQueryService,
        ISkuQueryService skuQueryService,
        ILeaveStockPlanQueryService leaveStockPlanQueryService,
        IPurchasePlanQueryService purchasePlanQueryService,
        IAttachmentFileReader attachmentFileReader,
        IFastReportRenderer renderer
    )
    {
        _bulkOrderQueryService = bulkOrderQueryService;
        _diameterQueryService = diameterQueryService;
        _spuQueryService = spuQueryService;
        _warehouseQueryService = warehouseQueryService;
        _skuQueryService = skuQueryService;
        _leaveStockPlanQueryService = leaveStockPlanQueryService;
        _purchasePlanQueryService = purchasePlanQueryService;
        _attachmentFileReader = attachmentFileReader;
        _renderer = renderer;
    }

    /// <summary>
    /// 处理导出批量订单捡料单
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>文件响应</returns>
    public async Task<FileDto> HandleAsync(
        ExportBulkOrderBillQuery query,
        CancellationToken cancellationToken = default
    )
    {
        BulkOrderDto? model = await _bulkOrderQueryService.GetByIdOrNumberAsync(
            new GetBulkOrderByIdOrNumberQuery(query.Id),
            cancellationToken
        );
        if (model is null)
        {
            throw new UserFriendlyException("批量订单不存在!");
        }

        if (model.IsAssign == false)
        {
            throw new UserFriendlyException("批量订单未分配不支持打印捡料单!");
        }

        List<DiameterDto> diameters = await _diameterQueryService.GetListAsync(cancellationToken);
        bool isEndProduct = string.Equals(
            model.ProductType,
            nameof(ProductTypeEnum.EndProduct),
            StringComparison.Ordinal
        );

        MemoryStream stream;
        if (isEndProduct)
        {
            List<EndProductPickingBillRow> endProductBills = await BuildEndProductBillsAsync(
                model,
                diameters,
                cancellationToken
            );
            stream = _renderer.Render(EndProductTemplate, endProductBills);
        }
        else
        {
            List<SemiProductPickingBillRow> semiProductBills = await BuildSemiProductBillsAsync(
                model,
                diameters,
                cancellationToken
            );
            stream = _renderer.Render(SemiProductTemplate, semiProductBills);
        }

        if (stream is null || stream.Length == 0)
        {
            throw new UserFriendlyException("捡料单生成失败!");
        }

        string fileName = "捡料单" + DateTime.Now.ToString(FileTimeFormat) + ".fpx";
        return new FileDto(fileName, stream.ToArray(), ContentType);
    }

    // ==================== 成品 ====================

    /// <summary>
    /// 构建成品捡料单
    /// </summary>
    /// <param name="model">批量订单</param>
    /// <param name="diameters">直径列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>成品捡料单列表</returns>
    private async Task<List<EndProductPickingBillRow>> BuildEndProductBillsAsync(
        BulkOrderDto model,
        List<DiameterDto> diameters,
        CancellationToken cancellationToken
    )
    {
        List<EndProductPickingBillRow> bills = [];

        foreach (BulkOrderItemDto item in model.BulkOrderItems)
        {
            List<PickingGlassesBagRow> glassesBags = await LoadGlassesBagsAsync(
                item,
                cancellationToken
            );
            List<LeaveStockPlanDto> leaveStockPlans =
                await _leaveStockPlanQueryService.GetByRelationItemIdAsync(
                    nameof(BusinessOrderTypeEnum.BulkOrder),
                    item.Id,
                    cancellationToken
                );
            PurchasePlanDto? purchasePlan =
                await _purchasePlanQueryService.GetByRelationItemIdAsync(
                    nameof(BusinessOrderTypeEnum.BulkOrder),
                    item.Id,
                    cancellationToken
                );

            if (leaveStockPlans.Count > 0)
            {
                List<SkuInfoDto> planItems = leaveStockPlans
                    .SelectMany(x => x.SkuInfos)
                    .Select(x => (SkuInfoDto)x)
                    .ToList();
                bills.AddRange(
                    await BuildEndProductBillsFromPlanAsync(
                        model,
                        item,
                        planItems,
                        glassesBags,
                        diameters,
                        "抽仓",
                        cancellationToken
                    )
                );
            }

            if (purchasePlan is not null)
            {
                List<SkuInfoDto> planItems = purchasePlan
                    .SkuInfos.Select(x => (SkuInfoDto)x)
                    .ToList();
                bills.AddRange(
                    await BuildEndProductBillsFromPlanAsync(
                        model,
                        item,
                        planItems,
                        glassesBags,
                        diameters,
                        "订购",
                        cancellationToken
                    )
                );
            }
        }

        foreach (EndProductPickingBillRow bill in bills)
        {
            bill.SkuInfos = bill.SkuInfos.OrderBy(x => Math.Abs(x.SPH)).ToList();
        }

        return bills;
    }

    /// <summary>
    /// 按计划构建成品捡料单
    /// </summary>
    private async Task<List<EndProductPickingBillRow>> BuildEndProductBillsFromPlanAsync(
        BulkOrderDto model,
        BulkOrderItemDto item,
        List<SkuInfoDto> planItems,
        List<PickingGlassesBagRow> glassesBags,
        List<DiameterDto> diameters,
        string type,
        CancellationToken cancellationToken
    )
    {
        List<EndProductPickingBillRow> bills = [];

        foreach (
            IGrouping<(long? SpuId, long? WarehouseId), SkuInfoDto> group in planItems.GroupBy(x =>
                (x.SpuId, x.WarehouseId)
            )
        )
        {
            List<SkuInfoDto> items = group.ToList();
            if (items.Sum(x => x.Qty) <= 0)
            {
                continue;
            }

            long spuId = group.Key.SpuId ?? 0;
            long warehouseId = group.Key.WarehouseId ?? 0;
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
            foreach (SkuInfoDto planItem in items)
            {
                SkuRangeDto? sku = skus.FirstOrDefault(x => x.SkuId == planItem.SkuId);
                if (sku is null)
                {
                    continue;
                }

                int sph = (sku.SpecAttributes?.Sph ?? 0);
                int cyl = (sku.SpecAttributes?.Cyl ?? 0);
                int? size = AttributeValueReader.Get(planItem.OtherAttributes, "Size").ToInt();
                endProducts.Add(
                    new EndProductCell(
                        DegreesTypeEnumExtensions.FromSph(sph),
                        sph,
                        cyl,
                        size,
                        FindDiameterColor(diameters, size),
                        planItem.Qty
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
                    model,
                    item,
                    spu,
                    warehouse,
                    type,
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

        return bills;
    }

    /// <summary>
    /// 组装单个成品捡料单
    /// </summary>
    private static EndProductPickingBillRow BuildEndProductBill(
        BulkOrderDto model,
        BulkOrderItemDto item,
        SpuDto spu,
        WarehouseDto warehouse,
        string type,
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
            Type = type,
            BatchNumber = string.Empty,
            OrderNumber = model.Number,
            CustomerOrderNumber = model.CustomerOrderNumber,
            OrderRef = model.OrderRef,
            CustomerPONumber = model.CustomerPONumber,
            TransportWay = model.TransportWay,
            StoreCode = model.StoreCode,
            StoreName = model.StoreName,
            CustomerGroupCode = model.CustomerGroupCode,
            CustomerGroupName = model.CustomerGroupName,
            SupplierCode = spu.SupplierCode,
            SupplierName = spu.SupplierName,
            SupplierNumber = spu.SupplierNumber,
            SalesSpuCode = item.SalesSpuCode,
            SalesSpuName = item.SalesSpuName,
            SalesSpuDescription = item.SalesSpuDescription,
            CustomerSpuCode = item.CustomerSpuCode,
            CustomerSpuBagNumber = item.CustomerSpuBagNumber,
            BrandCode = item.BrandCode,
            BrandName = item.BrandName,
            SpuCode = spu.Code,
            SpuName = spu.Name,
            WarehouseCode = warehouse.Code,
            WarehouseName = warehouse.Name,
            DegreesType = degreesType.ToValue(),
            PacketInfo = item.PacketInfo,
            Remark = model.Remark,
            DetailRemark = item.Remark,
            DeliveryOn = model.DeliveryOn,
            OrderOn = model.CreationTime,
            Qty = ToIntRound(item.Qty),
            DeductQty = ToIntRound(item.DeductQty),
            CustomizedQty = ToIntRound(item.CustomizedQty),
            LeaveStockQty = ToIntRound(item.LeaveStockQty),
            OweQty = ToIntRound(item.OweQty),
        };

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

        return bill;
    }

    // ==================== 半成品 ====================

    /// <summary>
    /// 构建半成品捡料单
    /// </summary>
    private async Task<List<SemiProductPickingBillRow>> BuildSemiProductBillsAsync(
        BulkOrderDto model,
        List<DiameterDto> diameters,
        CancellationToken cancellationToken
    )
    {
        List<SemiProductPickingBillRow> bills = [];

        foreach (BulkOrderItemDto item in model.BulkOrderItems)
        {
            List<PickingGlassesBagRow> glassesBags = await LoadGlassesBagsAsync(
                item,
                cancellationToken
            );
            List<LeaveStockPlanDto> leaveStockPlans =
                await _leaveStockPlanQueryService.GetByRelationItemIdAsync(
                    nameof(BusinessOrderTypeEnum.BulkOrder),
                    item.Id,
                    cancellationToken
                );
            PurchasePlanDto? purchasePlan =
                await _purchasePlanQueryService.GetByRelationItemIdAsync(
                    nameof(BusinessOrderTypeEnum.BulkOrder),
                    item.Id,
                    cancellationToken
                );

            if (leaveStockPlans.Count > 0)
            {
                List<SkuInfoDto> planItems = leaveStockPlans
                    .SelectMany(x => x.SkuInfos)
                    .Select(x => (SkuInfoDto)x)
                    .ToList();
                bills.AddRange(
                    await BuildSemiProductBillsFromPlanAsync(
                        model,
                        item,
                        planItems,
                        glassesBags,
                        "抽仓",
                        cancellationToken
                    )
                );
            }

            if (purchasePlan is not null)
            {
                List<SkuInfoDto> planItems = purchasePlan
                    .SkuInfos.Select(x => (SkuInfoDto)x)
                    .ToList();
                bills.AddRange(
                    await BuildSemiProductBillsFromPlanAsync(
                        model,
                        item,
                        planItems,
                        glassesBags,
                        "订购",
                        cancellationToken
                    )
                );
            }
        }

        return bills;
    }

    /// <summary>
    /// 按计划构建半成品捡料单
    /// </summary>
    private async Task<List<SemiProductPickingBillRow>> BuildSemiProductBillsFromPlanAsync(
        BulkOrderDto model,
        BulkOrderItemDto item,
        List<SkuInfoDto> planItems,
        List<PickingGlassesBagRow> glassesBags,
        string type,
        CancellationToken cancellationToken
    )
    {
        List<SemiProductPickingBillRow> bills = [];

        foreach (
            IGrouping<(long? SpuId, long? WarehouseId), SkuInfoDto> group in planItems.GroupBy(x =>
                (x.SpuId, x.WarehouseId)
            )
        )
        {
            List<SkuInfoDto> items = group.ToList();
            if (items.Sum(x => x.Qty) <= 0)
            {
                continue;
            }

            long spuId = group.Key.SpuId ?? 0;
            long warehouseId = group.Key.WarehouseId ?? 0;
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
            foreach (SkuInfoDto planItem in items)
            {
                SkuRangeDto? sku = skus.FirstOrDefault(x => x.SkuId == planItem.SkuId);
                if (sku is null)
                {
                    continue;
                }

                string? eyeType =
                    Str(AttributeValueReader.Get(planItem.OtherAttributes, "EyeType"))
                    ?? sku.SpecAttributes?.EyeType;
                semiProducts.Add(
                    new SemiProductCell(
                        (sku.SpecAttributes?.Diameter ?? 0),
                        (sku.SpecAttributes?.Base ?? 0),
                        (sku.SpecAttributes?.Add ?? 0),
                        eyeType,
                        Str(
                            AttributeValueReader.Get(planItem.OtherAttributes, "CustomerOrderCode")
                        ),
                        planItem.Qty
                    )
                );
            }

            var bill = new SemiProductPickingBillRow()
            {
                Id = Guid.NewGuid().ToString(),
                Type = type,
                BatchNumber = string.Empty,
                OrderNumber = model.Number,
                CustomerOrderNumber = model.CustomerOrderNumber,
                OrderRef = model.OrderRef,
                CustomerPONumber = model.CustomerPONumber,
                TransportWay = model.TransportWay,
                StoreCode = model.StoreCode,
                StoreName = model.StoreName,
                CustomerGroupCode = model.CustomerGroupCode,
                CustomerGroupName = model.CustomerGroupName,
                SupplierCode = spu.SupplierCode,
                SupplierName = spu.SupplierName,
                SupplierNumber = spu.SupplierNumber,
                SalesSpuCode = item.SalesSpuCode,
                SalesSpuName = item.SalesSpuName,
                SalesSpuDescription = item.SalesSpuDescription,
                CustomerSpuCode = item.CustomerSpuCode,
                CustomerSpuBagNumber = item.CustomerSpuBagNumber,
                BrandCode = item.BrandCode,
                BrandName = item.BrandName,
                SpuCode = spu.Code,
                SpuName = spu.Name,
                WarehouseCode = warehouse.Code,
                WarehouseName = warehouse.Name,
                PacketInfo = item.PacketInfo,
                Remark = model.Remark,
                DetailRemark = item.Remark,
                DeliveryOn = model.DeliveryOn,
                OrderOn = model.CreationTime,
                Qty = ToIntRound(item.Qty),
                DeductQty = ToIntRound(item.DeductQty),
                CustomizedQty = ToIntRound(item.CustomizedQty),
                LeaveStockQty = ToIntRound(item.LeaveStockQty),
                OweQty = ToIntRound(item.OweQty),
            };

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
                        x.Diameter == key.Diameter && x.Base == key.Base && x.Add == key.Add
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

        return bills;
    }

    // ==================== 辅助 ====================

    /// <summary>
    /// 加载镜袋
    /// </summary>
    /// <remarks>
    /// 对齐 Java 侧口径: 先取批量订单项附件, 没有则客人产品(有 CustomerSpuId 时) 否则销售产品附件;
    /// 仍然没有就给一个空镜袋。
    /// </remarks>
    private async Task<List<PickingGlassesBagRow>> LoadGlassesBagsAsync(
        BulkOrderItemDto item,
        CancellationToken cancellationToken
    )
    {
        List<byte[]> contents = await _attachmentFileReader.GetContentsAsync(
            nameof(AttachmentOwnerTypeEnum.BulkOrderItem),
            item.Id,
            cancellationToken
        );

        if (contents.Count == 0)
        {
            contents = item.CustomerSpuId is not null
                ? await _attachmentFileReader.GetContentsAsync(
                    nameof(AttachmentOwnerTypeEnum.CustomerLens),
                    item.CustomerSpuId.Value,
                    cancellationToken
                )
                : await _attachmentFileReader.GetContentsAsync(
                    nameof(AttachmentOwnerTypeEnum.SalesLens),
                    item.SalesSpuId,
                    cancellationToken
                );
        }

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
