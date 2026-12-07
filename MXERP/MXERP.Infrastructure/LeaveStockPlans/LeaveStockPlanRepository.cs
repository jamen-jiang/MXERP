using Microsoft.EntityFrameworkCore;
using MXERP.Domain.LeaveStockPlans;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.LeaveStockPlans;

/// <summary>
/// 出库计划仓储
/// </summary>
[ScopedService]
public class LeaveStockPlanRepository : EfRepository<MXERPDbContext, LeaveStockPlan>, ILeaveStockPlanRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public LeaveStockPlanRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<LeaveStockPlan?> GetByRelationAsync(string relationType, long relationId, long? relationItemId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).FirstOrDefaultAsync(x => x.RelationType == relationType && x.RelationId == relationId && x.RelationItemId == relationItemId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<LeaveStockPlan?> GetWithItemsByRelationAsync(string relationType, long relationId, long? relationItemId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync())
            .Include(x => x.LeaveStockPlanItems)
            .FirstOrDefaultAsync(x => x.RelationType == relationType && x.RelationId == relationId && x.RelationItemId == relationItemId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByRelationAsync(string relationType, long relationId, long? relationItemId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.RelationType == relationType && x.RelationId == relationId && x.RelationItemId == relationItemId, cancellationToken);
    }
}
