using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MXERP.Domain.Common.Enums;
using MXERP.Domain.PurchaseBatches;
using MXERP.Domain.Skus;
using MXERP.Domain.Spus;
using MXERP.Domain.Suppliers;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.PurchaseOrders;

/// <summary>
/// 采购订单领域服务
/// </summary>
[ScopedService]
public class PurchaseOrderDomainService
{
    private readonly IPurchaseBatchRepository _purchaseBatchRepository;
    private readonly ISkuRepository _skuRepository;
    private readonly ISpuRepository _spuRepository;
    private readonly ISupplierRepository _supplierRepository;
    private readonly PurchaseOrderFactory _purchaseOrderFactory;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="purchaseBatchRepository">采购批次仓储</param>
    /// <param name="skuRepository">产品Sku仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="supplierRepository">供应商仓储</param>
    /// <param name="purchaseOrderFactory">采购单工厂</param>
    public PurchaseOrderDomainService(
        IPurchaseBatchRepository purchaseBatchRepository,
        ISkuRepository skuRepository,
        ISpuRepository spuRepository,
        ISupplierRepository supplierRepository,
        PurchaseOrderFactory purchaseOrderFactory)
    {
        _purchaseBatchRepository = purchaseBatchRepository;
        _skuRepository = skuRepository;
        _spuRepository = spuRepository;
        _supplierRepository = supplierRepository;
        _purchaseOrderFactory = purchaseOrderFactory;
    }

    /// <summary>
    /// 从采购批次生成采购订单
    /// </summary>
    /// <param name="companyId">公司Id</param>
    /// <param name="positionId">仓位Id(可空)</param>
    /// <param name="deliveryOn">收货时间(可空)</param>
    /// <param name="deliveryer">收货人(可空)</param>
    /// <param name="deliveryerTelephone">收货人电话(可空)</param>
    /// <param name="deliveryArea">收货地区(可空)</param>
    /// <param name="deliveryAddress">收货地址(可空)</param>
    /// <param name="remark">备注(可空)</param>
    /// <param name="datas">采购批次生成参数列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>采购订单列表</returns>
    public async Task<List<PurchaseOrder>> GenerateFromBatchesAsync(
        long companyId,
        long? positionId,
        DateTime? deliveryOn,
        string? deliveryer,
        string? deliveryerTelephone,
        string? deliveryArea,
        string? deliveryAddress,
        string? remark,
        IReadOnlyList<GeneratePurchaseOrderFromBatchData> datas,
        CancellationToken cancellationToken = default)
    {
        List<long> purchaseBatchIds = datas.Select(x => x.PurchaseBatchId).Distinct().ToList();
        List<PurchaseBatch> purchaseBatchs = await _purchaseBatchRepository.GetListByIdsAsync(purchaseBatchIds, cancellationToken);
        if (purchaseBatchs.Count == 0)
        {
            return new List<PurchaseOrder>();
        }

        string productType = purchaseBatchs[0].ProductType;

        List<long> skuIds = datas.SelectMany(x => x.SkuInfos).Select(x => x.SkuId).Distinct().ToList();
        List<Sku> skus = await _skuRepository.GetListByIdsAsync(skuIds, cancellationToken);

        List<long> spuIds = skus.Select(x => x.SpuId).Distinct().ToList();
        List<Spu> spus = await _spuRepository.GetByIdsAsync(spuIds, cancellationToken);

        List<long> supplierIds = spus.Select(x => x.SupplierId).Distinct().ToList();

        var list = new List<PurchaseOrder>();

        foreach (long supplierId in supplierIds)
        {
            Supplier? supplier = await _supplierRepository.FindAsync(supplierId, cancellationToken);
            if (supplier is null)
            {
                throw new UserFriendlyException($"供应商{supplierId}不存在!");
            }

            foreach (Spu spu in spus.Where(x => x.SupplierId == supplierId).ToList())
            {
                List<long> skuIdsTemp = skus.Where(x => x.SpuId == spu.Id).Select(x => x.Id).ToList();

                List<GeneratePurchaseOrderFromBatchData> datasTemp = datas
                    .Where(x => x.SkuInfos.Any(a => skuIdsTemp.Contains(a.SkuId)))
                    .ToList();

                List<long> warehouseIds = datasTemp
                    .SelectMany(x => x.SkuInfos)
                    .Where(x => skuIdsTemp.Contains(x.SkuId))
                    .Select(x => x.WarehouseId)
                    .Distinct()
                    .ToList();

                foreach (long warehouseId in warehouseIds)
                {
                    PurchaseOrder model = await _purchaseOrderFactory.CreateAsync(
                        productType,
                        nameof(BusinessOrderTypeEnum.PurchaseBatch),
                        companyId,
                        positionId,
                        supplierId,
                        supplier.PayMode,
                        supplier.DeliveryMode,
                        deliveryOn,
                        deliveryer ?? string.Empty,
                        deliveryerTelephone ?? string.Empty,
                        deliveryArea ?? string.Empty,
                        deliveryAddress ?? string.Empty,
                        remark,
                        cancellationToken);

                    foreach (GeneratePurchaseOrderFromBatchData data in datasTemp
                        .Where(x => x.SkuInfos.Any(a => skuIdsTemp.Contains(a.SkuId) && a.WarehouseId == warehouseId))
                        .ToList())
                    {
                        PurchaseBatch? purchaseBatch = purchaseBatchs.FirstOrDefault(x => x.Id == data.PurchaseBatchId);
                        if (purchaseBatch is null)
                        {
                            continue;
                        }

                        foreach (PurchaseOrderItemData skuInfo in data.SkuInfos
                            .Where(x => skuIdsTemp.Contains(x.SkuId) && x.WarehouseId == warehouseId && x.Qty > 0)
                            .ToList())
                        {
                            PurchaseBatchItem? item = purchaseBatch.PurchaseBatchItems
                                .FirstOrDefault(x => x.SkuId == skuInfo.SkuId && x.WarehouseId == warehouseId);
                            if (item is null)
                            {
                                throw new UserFriendlyException($"采购批次{purchaseBatch.Number}产品Sku {skuInfo.SkuId}仓库{warehouseId}不存在!");
                            }

                            if (item.Qty - item.PurchaseQty - skuInfo.Qty < 0)
                            {
                                throw new UserFriendlyException($"采购批次{purchaseBatch.Number}产品Sku {skuInfo.SkuId}仓库{warehouseId}超出可生成数量!");
                            }

                            model.AddItem(
                                nameof(BusinessOrderTypeEnum.PurchaseBatch),
                                purchaseBatch.Id,
                                item.Id,
                                purchaseBatch.Number,
                                spu.Id,
                                skuInfo.SkuId,
                                skuInfo.WarehouseId,
                                skuInfo.Qty,
                                skuInfo.Price,
                                skuInfo.TaxRate,
                                skuInfo.Discount,
                                item.SpecAttributes,
                                item.OtherAttributes);
                        }
                    }

                    if (model.Qty > 0)
                    {
                        list.Add(model);
                    }
                }
            }
        }

        return list;
    }

    /// <summary>
    /// 修改采购订单项列表(价格/税率/折扣)
    /// </summary>
    /// <param name="purchaseOrder">采购订单聚合</param>
    /// <param name="skuInfos">SKU信息列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public Task ModifyItemsAsync(PurchaseOrder purchaseOrder, IReadOnlyList<PurchaseOrderItemData> skuInfos, CancellationToken cancellationToken = default)
    {
        foreach (PurchaseOrderItem item in purchaseOrder.PurchaseOrderItems)
        {
            PurchaseOrderItemData? purchaseOrderItem = skuInfos
                .FirstOrDefault(x => x.SkuId == item.SkuId && x.WarehouseId == item.WarehouseId);
            if (purchaseOrderItem != null)
            {
                purchaseOrder.ModifyItem(item.Id, purchaseOrderItem.Price, purchaseOrderItem.TaxRate, purchaseOrderItem.Discount);
            }
        }

        return Task.CompletedTask;
    }
}
