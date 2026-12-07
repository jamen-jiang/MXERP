using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Snow.Domain.Repositories;

namespace MXERP.Domain.SalesForecasts;

/// <summary>
/// SalesForecast仓储接口
/// </summary>
public interface ISalesForecastRepository : IRepository<SalesForecast>
{
    /// <summary>
    /// 按Id查询聚合(含明细)
    /// </summary>
    Task<SalesForecast?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按Id列表查询聚合(含明细)
    /// </summary>
    Task<List<SalesForecast>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default);
}