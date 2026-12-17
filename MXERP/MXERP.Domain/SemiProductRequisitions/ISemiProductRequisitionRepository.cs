using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Snow.Domain.Repositories;

namespace MXERP.Domain.SemiProductRequisitions;

/// <summary>
/// SemiProductRequisition仓储接口
/// </summary>
public interface ISemiProductRequisitionRepository : IRepository<SemiProductRequisition>
{
    /// <summary>
    /// 按Id查询聚合(含明细)
    /// </summary>
    Task<SemiProductRequisition?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按Id列表查询聚合(含明细)
    /// </summary>
    Task<List<SemiProductRequisition>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default);

    /// <summary>
    /// 是否已存在该销售预估对应的半成品备货申请
    /// </summary>
    Task<bool> ExistsBySalesForecastIdAsync(long salesForecastId, CancellationToken cancellationToken = default);
}