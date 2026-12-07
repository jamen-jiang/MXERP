using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Snow.Domain.Repositories;

namespace MXERP.Domain.EndProductRequisitions;

/// <summary>
/// EndProductRequisition仓储接口
/// </summary>
public interface IEndProductRequisitionRepository : IRepository<EndProductRequisition>
{
    /// <summary>
    /// 按Id查询聚合(含明细)
    /// </summary>
    Task<EndProductRequisition?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// 按Id列表查询聚合(含明细)
    /// </summary>
    Task<List<EndProductRequisition>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default);
}