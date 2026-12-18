using MXERP.Domain.Common.ValueObjects;
using MXERP.Domain.SalesForecasts;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.SemiProductRequisitions;

/// <summary>
/// 半成品备货申请领域服务, 负责规格行的同步
/// </summary>
[ScopedService]
public class SemiProductRequisitionDomainService
{
    private readonly ISerialNumberGenerator _serialNumberGenerator;
    private readonly ISalesForecastRepository _salesForecastRepository;
    private readonly ISemiProductRequisitionRepository _semiProductRequisitionRepository;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="serialNumberGenerator">流水号生成器</param>
    /// <param name="salesForecastRepository">销售预估仓储</param>
    /// <param name="semiProductRequisitionRepository">半成品备货申请仓储</param>
    public SemiProductRequisitionDomainService(
        ISerialNumberGenerator serialNumberGenerator,
        ISalesForecastRepository salesForecastRepository,
        ISemiProductRequisitionRepository semiProductRequisitionRepository)
    {
        _serialNumberGenerator = serialNumberGenerator;
        _salesForecastRepository = salesForecastRepository;
        _semiProductRequisitionRepository = semiProductRequisitionRepository;
    }

    /// <summary>
    /// 创建半成品备货申请
    /// </summary>
    public async Task<SemiProductRequisition> CreateAsync(
        long salesForecastId,
        string storageRegion,
        DateTime deliveryTime,
        string? applicationReason,
        string? remark,
        CancellationToken cancellationToken = default)
    {
        SalesForecast forecast = await GetSalesForecastAsync(salesForecastId, null, cancellationToken);
        var model = new SemiProductRequisition(
            forecast.Id,
            forecast.Number,
            forecast.CustomerId,
            storageRegion,
            deliveryTime,
            applicationReason,
            remark,
            forecast.DepartmentId,
            forecast.CreatorId,
            forecast.Creator,
            forecast.CreationTime);
        model.AssignNumber(await _serialNumberGenerator.NextAsync(model.GetSerialNumberType(), cancellationToken));
        forecast.Finish();
        await _salesForecastRepository.UpdateAsync(forecast, autoSave: true, cancellationToken);
        return model;
    }

    /// <summary>
    /// 修改半成品备货申请
    /// </summary>
    public async Task<SemiProductRequisition> UpdateAsync(
        long id,
        long salesForecastId,
        string storageRegion,
        DateTime deliveryTime,
        string? applicationReason,
        string? remark,
        CancellationToken cancellationToken = default)
    {
        SemiProductRequisition model = await _semiProductRequisitionRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new UserFriendlyException($"半成品备货申请:{id}不存在!");
        SalesForecast forecast = await GetSalesForecastAsync(salesForecastId, id, cancellationToken);
        model.Update(
            forecast.Id,
            forecast.Number,
            forecast.CustomerId,
            storageRegion,
            deliveryTime,
            applicationReason,
            remark,
            forecast.DepartmentId,
            forecast.CreatorId,
            forecast.Creator,
            forecast.CreationTime);
        return model;
    }

    private async Task<SalesForecast> GetSalesForecastAsync(long salesForecastId, long? excludeId, CancellationToken cancellationToken)
    {
        SalesForecast forecast = await _salesForecastRepository.FindAsync(salesForecastId, cancellationToken: cancellationToken)
            ?? throw new UserFriendlyException($"销售预估:{salesForecastId}不存在!");
        if (forecast.Status != nameof(SalesForecastStatusEnum.Submitted))
        {
            throw new UserFriendlyException("只有已提交的销售预估才能生成半成品铺货!");
        }

        if (await _semiProductRequisitionRepository.ExistsBySalesForecastIdAsync(forecast.Id, excludeId, cancellationToken))
        {
            throw new UserFriendlyException($"销售预估:{salesForecastId}已生成半成品备货申请, 不允许再次生成!");
        }

        return forecast;
    }

    /// <summary>
    /// 同步半成品备货申请明细行列表
    /// </summary>
    /// <param name="requisition">半成品备货申请</param>
    /// <param name="items">半成品备货申请明细行数据列表(可空)</param>
    public void SyncSemiProductRequisitionItems(SemiProductRequisition requisition, IReadOnlyCollection<SemiProductRequisitionItemData>? items)
    {
        IReadOnlyCollection<SemiProductRequisitionItemData> target = items ?? [];

        HashSet<string> salesCodes = new(StringComparer.Ordinal);
        foreach (SemiProductRequisitionItemData data in target)
        {
            if (!salesCodes.Add(data.SalesCode))
            {
                throw new UserFriendlyException($"销售代码 {data.SalesCode} 已存在!");
            }
        }

        foreach (SemiProductRequisitionItem item in requisition.SemiProductRequisitionItems.Where(x => !x.IsDeleted).ToList())
        {
            if (!salesCodes.Contains(item.SalesCode))
            {
                requisition.DeleteItem(item.Id);
            }
        }

        Dictionary<string, SemiProductRequisitionItem> existingMap = requisition.SemiProductRequisitionItems
            .Where(x => !x.IsDeleted)
            .ToDictionary(x => x.SalesCode, StringComparer.Ordinal);

        foreach (SemiProductRequisitionItemData data in target)
        {
            if (existingMap.TryGetValue(data.SalesCode, out SemiProductRequisitionItem? existing))
            {
                requisition.ModifyItem(existing.Id, data.SalesCode, data.ForecastQty);
                SyncSkus(requisition, existing, data.Skus);
            }
            else
            {
                SemiProductRequisitionItem item = requisition.AddItem(data.SalesCode, data.ForecastQty);
                SyncSkus(requisition, item, data.Skus);
            }
        }
    }

    /// <summary>
    /// 同步规格行: 按毛料代码+规格签名增删改
    /// </summary>
    /// <param name="requisition">半成品备货申请</param>
    /// <param name="item">半成品备货申请明细项</param>
    /// <param name="skus">规格行数据列表(可空)</param>
    public void SyncSkus(SemiProductRequisition requisition, SemiProductRequisitionItem item, IReadOnlyCollection<SemiProductRequisitionItemSkuData>? skus)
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
                requisition.DeleteSku(item.SalesCode, sku.Id);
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
                requisition.ModifySku(item.SalesCode, existing.Id, data.SpuCode, data.SpuDescription, data.SupplierId, data.SpecAttributes, data.Qty, data.Price);
            }
            else
            {
                requisition.AddSku(
                    item.SalesCode,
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
