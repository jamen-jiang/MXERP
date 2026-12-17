using MXERP.Domain.Skus;
using MXERP.Domain.Spus;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.PurchasePlans;

/// <summary>
/// 采购计划领域服务
/// </summary>
[ScopedService]
public class PurchasePlanDomainService
{
    /// <summary>
    /// SKU仓储
    /// </summary>
    private readonly ISkuRepository _skuRepository;

    /// <summary>
    /// 产品仓储
    /// </summary>
    private readonly ISpuRepository _spuRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="skuRepository">SKU仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    public PurchasePlanDomainService(ISkuRepository skuRepository, ISpuRepository spuRepository)
    {
        _skuRepository = skuRepository;
        _spuRepository = spuRepository;
    }

    /// <summary>
    /// 同步采购计划项列表
    /// </summary>
    /// <param name="purchasePlan">采购计划</param>
    /// <param name="skuInfos">采购计划项数据列表（可空）</param>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task SyncPurchasePlanItemsAsync(PurchasePlan purchasePlan, IReadOnlyCollection<PurchasePlanItemData>? skuInfos, CancellationToken cancellationToken = default)
    {
        List<PurchasePlanItemData> target = [];
        if (skuInfos is not null)
        {
            target = skuInfos.ToList();
        }

        HashSet<ItemKey> keys = [];
        foreach (PurchasePlanItemData data in target)
        {
            if (!keys.Add(new ItemKey(data.SkuId, data.WarehouseId)))
            {
                throw new UserFriendlyException($"产品Sku {data.SkuId}仓库 {data.WarehouseId}已存在!");
            }
        }

        IEnumerable<PurchasePlanItem> toRemoves = purchasePlan.PurchasePlanItems.Where(a => !keys.Contains(new ItemKey(a.SkuId, a.WarehouseId)));
        foreach (PurchasePlanItem item in toRemoves)
        {
            purchasePlan.DeleteItem(item.Id);
        }

        Dictionary<ItemKey, long> existingDict = purchasePlan.PurchasePlanItems
            .GroupBy(x => new ItemKey(x.SkuId, x.WarehouseId))
            .ToDictionary(g => g.Key, g => g.First().Id);

        foreach (PurchasePlanItemData item in target)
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

            var key = new ItemKey(item.SkuId, item.WarehouseId);
            if (existingDict.TryGetValue(key, out long existingId))
            {
                purchasePlan.DeleteItem(existingId);
            }

            if (item.SalesSpuId is not null && !item.SalesSpuCode.IsNullOrWhiteSpace())
            {
                purchasePlan.AddItem(item.RelationItemId, item.SalesSpuId.Value, item.SalesSpuCode, item.CustomerSpuId, item.CustomerSpuCode, sku.SpuId, item.SkuId, item.WarehouseId, item.Qty, sku.SpecAttributes, item.OtherAttributes);
            }
            else
            {
                purchasePlan.AddItem(item.RelationItemId, sku.SpuId, item.SkuId, item.WarehouseId, item.Qty, sku.SpecAttributes, item.OtherAttributes);
            }
        }
    }

    /// <summary>
    /// 复合业务键
    /// </summary>
    /// <param name="SkuId">SKU Id</param>
    /// <param name="WarehouseId">仓库Id</param>
    private sealed record ItemKey(long SkuId, long WarehouseId);
}
