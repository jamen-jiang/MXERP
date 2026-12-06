using Microsoft.EntityFrameworkCore;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;
using Snow.Domain.Repositories.EntityFrameworkCore;
using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.LeaveStockBatches;

/// <summary>
/// 出库批次仓储
/// </summary>
[Dependency(ServiceLifetime.Scoped)]
public class LeaveStockBatchRepository : EfCoreRepository<MXERPDbContext, LeaveStockBatch>, ILeaveStockBatchRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="dbContextProvider">上下文提供器</param>
    public LeaveStockBatchRepository(IDbContextProvider<MXERPDbContext> dbContextProvider)
        : base(dbContextProvider)
    {
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockBatch>> GetListByIdsAsync(IEnumerable<long> ids, CancellationToken cancellationToken = default)
    {
        List<long> idList = ids.ToList();
        return await (await GetQueryableAsync()).Where(x => idList.Contains(x.Id)).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<LeaveStockBatch?> GetByNumberAsync(string number, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).FirstOrDefaultAsync(x => x.Number == number && x.Status != nameof(LeaveStockBatchStatusEnum.Canceled), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<LeaveStockBatch?> GetWithItemsAsync(long id, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Include(x => x.LeaveStockBatchItems)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockBatch>> GetListByRelationAsync(string relationType, long relationId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).Where(x => x.RelationType == relationType && x.RelationId == relationId && x.Status != nameof(LeaveStockBatchStatusEnum.Canceled)).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockBatch>> GetListByPurchaseBatchIdAsync(long purchaseBatchId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).Where(x => x.PurchaseBatchId == purchaseBatchId && x.Status != nameof(LeaveStockBatchStatusEnum.Canceled)).ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByRelationAsync(string relationType, long relationId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.RelationType == relationType && x.RelationId == relationId && x.Status != nameof(LeaveStockBatchStatusEnum.Canceled), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByRelationAsync(string relationType, long relationId, long relationItemId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.RelationType == relationType && x.RelationId == relationId && x.RelationItemId == relationItemId && x.Status != nameof(LeaveStockBatchStatusEnum.Canceled), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByPurchaseBatchIdAsync(long purchaseBatchId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.PurchaseBatchId == purchaseBatchId && x.Status != nameof(LeaveStockBatchStatusEnum.Canceled), cancellationToken);
    }
}
