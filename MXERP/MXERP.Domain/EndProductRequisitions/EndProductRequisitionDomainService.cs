using MXERP.Domain.Common.Dtos;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.EndProductRequisitions;

/// <summary>
/// 成品备货申请领域服务
/// </summary>
[ScopedService]
public class EndProductRequisitionDomainService
{
    private readonly ISerialNumberGenerator _serialNumberGenerator;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="serialNumberGenerator">流水号生成器</param>
    public EndProductRequisitionDomainService(ISerialNumberGenerator serialNumberGenerator)
    {
        _serialNumberGenerator = serialNumberGenerator;
    }

    /// <summary>
    /// 创建成品备货申请
    /// </summary>
    public async Task<EndProductRequisition> CreateAsync(
        long departmentId,
        long customerId,
        string storageRegion,
        string applicationReason,
        string package,
        string engraving,
        DateTime deliveryTime,
        DateTime launchTime,
        string? remark,
        CancellationToken cancellationToken = default)
    {
        var model = new EndProductRequisition(departmentId, customerId, storageRegion, applicationReason, package, engraving, deliveryTime, launchTime, remark);
        model.AssignNumber(await _serialNumberGenerator.NextAsync(model.GetSerialNumberType(), cancellationToken));
        return model;
    }

    /// <summary>
    /// 同步成品备货申请明细行列表
    /// </summary>
    /// <param name="endProductRequisition">成品备货申请</param>
    /// <param name="endProductRequisitionItems">成品备货申请明细行数据列表(可空)</param>
    public void SyncEndProductRequisitionItems(EndProductRequisition endProductRequisition, IReadOnlyCollection<EndProductRequisitionItemData>? endProductRequisitionItems)
    {
        IReadOnlyCollection<EndProductRequisitionItemData> target = endProductRequisitionItems ?? [];

        HashSet<string> spuCodes = new(StringComparer.Ordinal);
        foreach (EndProductRequisitionItemData data in target)
        {
            if (!spuCodes.Add(data.SpuCode))
            {
                throw new UserFriendlyException($"产品代码 {data.SpuCode} 已存在!");
            }
        }

        foreach (EndProductRequisitionItem item in endProductRequisition.EndProductRequisitionItems)
        {
            if (!spuCodes.Contains(item.SpuCode))
            {
                endProductRequisition.DeleteItem(item.Id);
            }
        }

        Dictionary<string, EndProductRequisitionItem> existingMap = endProductRequisition.EndProductRequisitionItems
            .ToDictionary(x => x.SpuCode, StringComparer.Ordinal);

        foreach (EndProductRequisitionItemData data in target)
        {
            if (existingMap.TryGetValue(data.SpuCode, out EndProductRequisitionItem? existing))
            {
                endProductRequisition.ModifyItem(
                    existing.Id,
                    data.SpuCode,
                    data.SpuDescription,
                    data.MinSph,
                    data.MaxSph,
                    data.MinCyl,
                    data.MaxCyl,
                    data.Month1Qty,
                    data.Month2Qty,
                    data.Month3Qty,
                    data.Month4Qty,
                    data.Month5Qty,
                    data.Month6Qty,
                    data.Price);
            }
            else
            {
                endProductRequisition.AddItem(
                    data.SpuCode,
                    data.SpuDescription,
                    data.MinSph,
                    data.MaxSph,
                    data.MinCyl,
                    data.MaxCyl,
                    data.Month1Qty,
                    data.Month2Qty,
                    data.Month3Qty,
                    data.Month4Qty,
                    data.Month5Qty,
                    data.Month6Qty,
                    data.Price);
            }
        }
    }
}
