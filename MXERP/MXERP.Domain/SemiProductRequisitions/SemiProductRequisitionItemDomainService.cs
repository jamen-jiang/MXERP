using MXERP.Domain.Common.ValueObjects;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.SemiProductRequisitions;

/// <summary>
/// 半成品备货申请明细项领域服务, 负责规格行的同步
/// </summary>
[ScopedService]
public class SemiProductRequisitionItemDomainService
{
    /// <summary>
    /// 同步规格行: 按毛料代码+规格签名增删改
    /// </summary>
    /// <param name="item">半成品备货申请明细项</param>
    /// <param name="skus">规格行数据列表(可空)</param>
    public void SyncSkus(SemiProductRequisitionItem item, IReadOnlyCollection<SemiProductRequisitionItemSkuData>? skus)
    {
        IReadOnlyCollection<SemiProductRequisitionItemSkuData> target = skus ?? [];

        HashSet<string> targetSignatures = new(StringComparer.Ordinal);
        foreach (SemiProductRequisitionItemSkuData data in target)
        {
            string signature = GetSignature(data.SpuCode, data.SpecAttributes);
            if (!targetSignatures.Add(signature))
            {
                throw new UserFriendlyException($"毛料代码 {data.SpuCode} 规格 {data.SpecAttributes?.ToSignature()} 已存在!");
            }
        }

        foreach (SemiProductRequisitionItemSku sku in item.Skus.Where(x => !x.IsDeleted).ToList())
        {
            if (!targetSignatures.Contains(GetSignature(sku.SpuCode, sku.SpecAttributes)))
            {
                item.DeleteSku(sku.Id);
            }
        }

        Dictionary<string, SemiProductRequisitionItemSku> existingMap = item.Skus
            .Where(x => !x.IsDeleted)
            .ToDictionary(x => GetSignature(x.SpuCode, x.SpecAttributes), StringComparer.Ordinal);

        foreach (SemiProductRequisitionItemSkuData data in target)
        {
            string signature = GetSignature(data.SpuCode, data.SpecAttributes);
            if (existingMap.TryGetValue(signature, out SemiProductRequisitionItemSku? existing))
            {
                item.ModifySku(existing.Id, data.SpuCode, data.SpuDescription, data.SupplierId, data.SpecAttributes, data.Qty, data.Price);
            }
            else
            {
                item.AddSku(
                    data.SpuCode,
                    data.SpuDescription,
                    data.SupplierId,
                    data.SpecAttributes?.EyeType,
                    data.SpecAttributes?.Diameter ?? 0,
                    data.SpecAttributes?.Base ?? 0,
                    data.SpecAttributes?.Add ?? 0,
                    data.Qty,
                    data.Price);
            }
        }
    }

    private static string GetSignature(string spuCode, SpecAttributeVO? specAttributes)
    {
        return $"{spuCode}|{specAttributes?.ToSignature()}";
    }
}
