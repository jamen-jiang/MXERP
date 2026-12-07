using Microsoft.EntityFrameworkCore;
using MXERP.Domain.PurchasePlans;
using MXERP.Domain.Common.Enums;
using Snow.DependencyInjection;

using Snow.EntityFrameworkCore;

using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.PurchasePlans;

/// <summary>
/// 采购计划仓储
/// </summary>
[ScopedService]
public class PurchasePlanRepository : EfRepository<MXERPDbContext, PurchasePlan>, IPurchasePlanRepository
{
    /// <summary>
    /// 构造器
    /// </summary>
        /// <param name="unitOfWorkManager">工作单元管理器</param>
    /// <param name="serviceProvider">服务提供器</param>
    public PurchasePlanRepository(Snow.Uow.IUnitOfWorkManager unitOfWorkManager, IServiceProvider serviceProvider)
        : base(unitOfWorkManager, serviceProvider)
    {
    }

    /// <inheritdoc />
    public async Task<PurchasePlan?> GetByRelationAsync(string relationType, long relationId, long? relationItemId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).Include(x => x.PurchasePlanItems).FirstOrDefaultAsync(x => x.RelationType == relationType && x.RelationId == relationId && x.RelationItemId == relationItemId, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> IsExistByRelationAsync(string relationType, long relationId, long? relationItemId, CancellationToken cancellationToken = default)
    {
        return await (await GetQueryableAsync()).AnyAsync(x => x.RelationType == relationType && x.RelationId == relationId && x.RelationItemId == relationItemId, cancellationToken);
    }
}
