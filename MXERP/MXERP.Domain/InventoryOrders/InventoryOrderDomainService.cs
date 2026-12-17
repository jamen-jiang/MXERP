using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MXERP.Domain.Common.Dtos;
using MXERP.Domain.Skus;
using MXERP.Domain.Spus;
using MXERP.Domain.Stocks;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.InventoryOrders;

/// <summary>
/// 盘点单领域服务
/// </summary>
[ScopedService]
public class InventoryOrderDomainService
{
    private readonly IInventoryOrderRepository _inventoryOrderRepository;
    private readonly ISkuRepository _skuRepository;
    private readonly ISpuRepository _spuRepository;
    private readonly IStockRepository _stockRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="inventoryOrderRepository">盘点单仓储</param>
    /// <param name="skuRepository">产品Sku仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    /// <param name="stockRepository">库存仓储</param>
    public InventoryOrderDomainService(
        IInventoryOrderRepository inventoryOrderRepository,
        ISkuRepository skuRepository,
        ISpuRepository spuRepository,
        IStockRepository stockRepository)
    {
        _inventoryOrderRepository = inventoryOrderRepository;
        _skuRepository = skuRepository;
        _spuRepository = spuRepository;
        _stockRepository = stockRepository;
    }

    /// <summary>
    /// 同步盘点单项列表
    /// </summary>
    /// <param name="inventoryOrder">盘点单聚合</param>
    /// <param name="skuInfos">SKU信息列表(可空)</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public async Task SyncInventoryOrderItemsAsync(InventoryOrder inventoryOrder, IReadOnlyCollection<SkuInfoData>? skuInfos, CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<SkuInfoData> target = skuInfos ?? [];

        HashSet<SkuWarehouse> keys = [];
        foreach (SkuInfoData item in target)
        {
            SkuWarehouse key = new(item.SkuId, item.WarehouseId);
            if (!keys.Add(key))
            {
                throw new UserFriendlyException($"产品Sku {item.SkuId}仓库 {item.WarehouseId}已存在!");
            }
        }

        foreach (InventoryOrderItem item in inventoryOrder.InventoryOrderItems)
        {
            if (!keys.Contains(new SkuWarehouse(item.SkuId, item.WarehouseId)))
            {
                inventoryOrder.DeleteItem(item.Id);
            }
        }

        Dictionary<SkuWarehouse, long> existingDict = inventoryOrder.InventoryOrderItems
            .ToDictionary(x => new SkuWarehouse(x.SkuId, x.WarehouseId), x => x.Id);

        foreach (SkuInfoData item in target)
        {
            SkuWarehouse key = new(item.SkuId, item.WarehouseId);
            if (existingDict.TryGetValue(key, out long existingId))
            {
                inventoryOrder.ModifyItem(existingId, item.Qty);
            }
            else
            {
                Sku? sku = await _skuRepository.FindAsync(item.SkuId, cancellationToken);
                if (sku is null)
                {
                    throw new UserFriendlyException($"产品Sku {item.SkuId}不存在!");
                }

                Spu? spu = await _spuRepository.FindAsync(sku.SpuId, cancellationToken);
                if (spu is null)
                {
                    throw new UserFriendlyException($"产品 {sku.SpuId}不存在!");
                }

                inventoryOrder.AddItem(sku.SpuId, item.SkuId, item.WarehouseId, item.Qty, sku.SpecAttributes, null);
            }
        }
    }

    /// <summary>
    /// 审核盘点单
    /// </summary>
    /// <param name="id">盘点单Id</param>
    /// <param name="userId">审核人Id</param>
    /// <param name="name">审核人名称</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>盘点单聚合</returns>
    public async Task<InventoryOrder> CheckAsync(long id, long userId, string name, CancellationToken cancellationToken = default)
    {
        InventoryOrder? model = await _inventoryOrderRepository.FindAsync(id, cancellationToken);
        if (model is null)
        {
            throw new UserFriendlyException($"盘点单:{id}不存在!");
        }

        model.Check(userId, name);
        foreach (InventoryOrderItem item in model.InventoryOrderItems)
        {
            Stock? stock = await _stockRepository.GetBySkuIdAndWarehouseIdAsync(item.SkuId, item.WarehouseId, cancellationToken);
            double stockQty = 0;
            if (stock != null)
            {
                stockQty = stock.Qty;
            }

            model.TaskStock(item.SkuId, item.WarehouseId, stockQty);
        }

        return model;
    }

    /// <summary>
    /// Sku + 仓库组合(用于去重)
    /// </summary>
    /// <param name="SkuId">产品SkuId</param>
    /// <param name="WarehouseId">仓库Id</param>
    private sealed record SkuWarehouse(long SkuId, long WarehouseId);
}
