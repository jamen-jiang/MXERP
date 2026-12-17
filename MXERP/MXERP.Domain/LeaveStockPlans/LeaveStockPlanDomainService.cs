using MXERP.Domain.Skus;
using MXERP.Domain.Spus;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.LeaveStockPlans;

/// <summary>
/// 出库计划领域服务
/// </summary>
[ScopedService]
public class LeaveStockPlanDomainService
{
    private readonly ISkuRepository _skuRepository;
    private readonly ISpuRepository _spuRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="skuRepository">SKU仓储</param>
    /// <param name="spuRepository">产品仓储</param>
    public LeaveStockPlanDomainService(ISkuRepository skuRepository, ISpuRepository spuRepository)
    {
        _skuRepository = skuRepository;
        _spuRepository = spuRepository;
    }

    /// <summary>
    /// 同步出库计划项列表
    /// </summary>
    /// <param name="leaveStockPlan">出库计划</param>
    /// <param name="skuInfos">出库计划项数据列表（可空）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>任务</returns>
    public async Task SyncLeaveStockPlanItemsAsync(LeaveStockPlan leaveStockPlan, IReadOnlyCollection<LeaveStockPlanItemData>? skuInfos, CancellationToken cancellationToken = default)
    {
        List<LeaveStockPlanItemData> target = skuInfos is null ? [] : skuInfos.ToList();

        HashSet<ItemKey> keys = [];
        foreach (LeaveStockPlanItemData data in target)
        {
            if (!keys.Add(new ItemKey(data.SalesSpuId, data.SkuId, data.WarehouseId)))
            {
                throw new UserFriendlyException($"产品Sku {data.SkuId}仓库 {data.WarehouseId}已存在!");
            }
        }

        IEnumerable<LeaveStockPlanItem> toRemoves = leaveStockPlan.LeaveStockPlanItems.Where(a => !keys.Contains(new ItemKey(a.SalesSpuId, a.SkuId, a.WarehouseId)));
        foreach (LeaveStockPlanItem item in toRemoves)
        {
            leaveStockPlan.DeleteItem(item.Id);
        }

        Dictionary<ItemKey, long> existingDict = leaveStockPlan.LeaveStockPlanItems
            .GroupBy(x => new ItemKey(x.SalesSpuId, x.SkuId, x.WarehouseId))
            .ToDictionary(g => g.Key, g => g.First().Id);

        foreach (LeaveStockPlanItemData item in target)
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

            var key = new ItemKey(item.SalesSpuId, item.SkuId, item.WarehouseId);
            if (existingDict.TryGetValue(key, out long existingId))
            {
                leaveStockPlan.DeleteItem(existingId);
            }

            if (item.SalesSpuId is not null && !item.SalesSpuCode.IsNullOrWhiteSpace())
            {
                leaveStockPlan.AddItem(item.RelationItemId, item.SalesSpuId.Value, item.SalesSpuCode, item.CustomerSpuId, item.CustomerSpuCode, sku.SpuId, item.SkuId, item.WarehouseId, item.Qty, sku.SpecAttributes, item.OtherAttributes);
            }
            else
            {
                leaveStockPlan.AddItem(item.RelationItemId, sku.SpuId, item.SkuId, item.WarehouseId, item.Qty, sku.SpecAttributes, item.OtherAttributes);
            }
        }
    }

    /// <summary>
    /// 复合业务键
    /// </summary>
    /// <param name="SalesSpuId">销售产品Id（可空）</param>
    /// <param name="SkuId">SKU Id</param>
    /// <param name="WarehouseId">仓库Id</param>
    private sealed record ItemKey(long? SalesSpuId, long SkuId, long WarehouseId);
}
