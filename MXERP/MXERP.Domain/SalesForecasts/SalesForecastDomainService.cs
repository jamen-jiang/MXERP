using MXERP.Domain.Common.Dtos;
using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Domain.SalesForecasts;

/// <summary>
/// 销售预估领域服务
/// </summary>
[ScopedService]
public class SalesForecastDomainService
{
    private readonly ISerialNumberGenerator _serialNumberGenerator;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="serialNumberGenerator">流水号生成器</param>
    public SalesForecastDomainService(ISerialNumberGenerator serialNumberGenerator)
    {
        _serialNumberGenerator = serialNumberGenerator;
    }

    /// <summary>
    /// 创建销售预估
    /// </summary>
    public async Task<SalesForecast> CreateAsync(
        long departmentId,
        long customerId,
        string? projectName,
        string salesRegion,
        DateTime launchTime,
        CancellationToken cancellationToken = default)
    {
        var model = new SalesForecast(departmentId, customerId, projectName, salesRegion, launchTime);
        model.AssignNumber(await _serialNumberGenerator.NextAsync(model.GetSerialNumberType(), cancellationToken));
        return model;
    }

    /// <summary>
    /// 同步销售预估产品行列表
    /// </summary>
    /// <param name="salesForecast">销售预估</param>
    /// <param name="salesForecastItems">销售预估产品行数据列表(可空)</param>
    public void SyncSalesForecastItems(SalesForecast salesForecast, IReadOnlyCollection<SalesForecastItemData>? salesForecastItems)
    {
        IReadOnlyCollection<SalesForecastItemData> target = salesForecastItems ?? [];

        HashSet<string> salesCodes = new(StringComparer.Ordinal);
        foreach (SalesForecastItemData data in target)
        {
            if (!salesCodes.Add(data.SalesCode))
            {
                throw new UserFriendlyException($"销售代码 {data.SalesCode} 已存在!");
            }
        }

        foreach (SalesForecastItem item in salesForecast.SalesForecastItems)
        {
            if (!salesCodes.Contains(item.SalesCode))
            {
                salesForecast.DeleteItem(item.Id);
            }
        }

        Dictionary<string, SalesForecastItem> existingMap = salesForecast.SalesForecastItems
            .ToDictionary(x => x.SalesCode, StringComparer.Ordinal);

        foreach (SalesForecastItemData data in target)
        {
            if (existingMap.TryGetValue(data.SalesCode, out SalesForecastItem? existing))
            {
                salesForecast.ModifyItem(
                    existing.Id,
                    data.SalesCode,
                    data.SalesName,
                    data.BrandCode,
                    data.Type,
                    data.Month1Qty,
                    data.Month2Qty,
                    data.Month3Qty,
                    data.Month4Qty,
                    data.Month5Qty,
                    data.Month6Qty);
            }
            else
            {
                salesForecast.AddItem(
                    data.SalesCode,
                    data.SalesName,
                    data.BrandCode,
                    data.Type,
                    data.Month1Qty,
                    data.Month2Qty,
                    data.Month3Qty,
                    data.Month4Qty,
                    data.Month5Qty,
                    data.Month6Qty);
            }
        }
    }
}
