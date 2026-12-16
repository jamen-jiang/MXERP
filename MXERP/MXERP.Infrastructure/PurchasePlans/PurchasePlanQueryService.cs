using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.PurchasePlans.Queries;
using MXERP.Infrastructure.EFCore;
using Snow.DependencyInjection;

namespace MXERP.Infrastructure.PurchasePlans;

/// <summary>
/// 采购计划查询服务
/// </summary>
/// <remarks>
/// 对应 Java 侧 PurchasePlanQueryMapper + PurchasePlanItemQueryMapper。
/// 采购计划主体和明细统一走 <see cref="MXERP.Application.Summarys.PurchasePlanSummary"/>，
/// 关联摊平与空值兜底写在 <see cref="MXERP.Application.PurchasePlans.PurchasePlanRegister"/> 里。
/// </remarks>
[ScopedService]
public sealed class PurchasePlanQueryService : IPurchasePlanQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    public PurchasePlanQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<PurchasePlanDto?> GetByRelationItemIdAsync(string relationType, long relationItemId, CancellationToken cancellationToken = default)
    {
        return await _context.PurchasePlanSummary
            .Where(x => x.PurchasePlan.RelationType == relationType && x.PurchasePlan.RelationItemId == relationItemId)
            .OrderBy(x => x.PurchasePlan.Id)
            .ProjectToType<PurchasePlanDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<PurchasePlanDto>> GetListByRelationIdAsync(string relationType, long relationId, CancellationToken cancellationToken = default)
    {
        return await _context.PurchasePlanSummary
            .Where(x => x.PurchasePlan.RelationType == relationType && x.PurchasePlan.RelationId == relationId)
            .OrderBy(x => x.PurchasePlan.Id)
            .ProjectToType<PurchasePlanDto>()
            .ToListAsync(cancellationToken);
    }
}
