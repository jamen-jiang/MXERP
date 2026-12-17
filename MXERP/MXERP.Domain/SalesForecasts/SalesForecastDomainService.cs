using MXERP.Domain.SerialNumbers;
using Snow.DependencyInjection;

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
}
