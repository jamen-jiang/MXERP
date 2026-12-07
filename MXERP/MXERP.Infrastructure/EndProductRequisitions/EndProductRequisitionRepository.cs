using Microsoft.EntityFrameworkCore;
using MXERP.Domain.EndProductRequisitions;
using MXERP.Infrastructure.EFCore;
using Snow.DependencyInjection;
using Snow.EntityFrameworkCore;
using Snow.Uow;

namespace MXERP.Infrastructure.EndProductRequisitions;

/// <summary>
/// EndProductRequisition仓储
/// </summary>
[ScopedService]
public class EndProductRequisitionRepository : EfRepository<MXERPDbContext, EndProductRequisition>, IEndProductRequisitionRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
    public EndProductRequisitionRepository(IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<EndProductRequisition?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Include(x => x.EndProductRequisitionItems)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<EndProductRequisition>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default)
    {
        List<long> idList = ids.ToList();
        if (idList.Count == 0)
        {
            return new List<EndProductRequisition>();
        }

        return await (await GetQueryableAsync())
            .Include(x => x.EndProductRequisitionItems)
            .Where(x => idList.Contains(x.Id))
            .ToListAsync(cancellationToken);
    }
}