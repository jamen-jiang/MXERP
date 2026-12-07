using Microsoft.EntityFrameworkCore;
using MXERP.Domain.PurchaseOrders;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.PurchaseOrders;

/// <summary>
/// 采购单仓储
/// </summary>
[ScopedService]
public class PurchaseOrderRepository : EfRepository<MXERPDbContext, PurchaseOrder>, IPurchaseOrderRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public PurchaseOrderRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<List<PurchaseOrder>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default)
    {
        List<long> idList = ids.ToList();
        if (idList.Count == 0)
        {
            return new List<PurchaseOrder>();
        }

        return await (await GetQueryableAsync())
            .Include(x => x.PurchaseOrderItems)
            .ThenInclude(x => x.PurchaseOrderRelations)
            .Where(x => idList.Contains(x.Id))
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PurchaseOrder?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Include(x => x.PurchaseOrderItems)
            .ThenInclude(x => x.PurchaseOrderRelations)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PurchaseOrder?> GetByNumberAsync(string number, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Include(x => x.PurchaseOrderItems)
            .ThenInclude(x => x.PurchaseOrderRelations)
            .FirstOrDefaultAsync(x => x.Number == number, cancellationToken);
    }
}
