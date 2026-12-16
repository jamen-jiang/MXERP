using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.LeaveStockPlans.Queries;
using MXERP.Application.Summarys;
using Snow.DependencyInjection;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.LeaveStockPlans;

/// <summary>
/// 出库计划查询服务
/// </summary>
/// <remarks>
/// 对应 Java 侧 LeaveStockPlanQueryMapper + LeaveStockPlanItemQueryMapper。
/// 出库计划主体、部门/门店/公司以及出库计划项(含客人产品/品牌/销售产品/产品/供应商/仓库)
/// 均由 <see cref="LeaveStockPlanSummary"/> 带出, 不再手工左连或分批回填。
/// </remarks>
[ScopedService]
public sealed class LeaveStockPlanQueryService : ILeaveStockPlanQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    public LeaveStockPlanQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockPlanDto>> GetByRelationItemIdAsync(string relationType, long relationItemId, CancellationToken cancellationToken = default)
    {
        return await _context.LeaveStockPlanSummary
            .Where(x => x.LeaveStockPlan.RelationType == relationType && x.LeaveStockPlan.RelationItemId == relationItemId)
            .OrderBy(x => x.LeaveStockPlan.Id)
            .ProjectToType<LeaveStockPlanDto>()
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<List<LeaveStockPlanDto>> GetListByRelationIdAsync(string relationType, long relationId, CancellationToken cancellationToken = default)
    {
        return await _context.LeaveStockPlanSummary
            .Where(x => x.LeaveStockPlan.RelationType == relationType && x.LeaveStockPlan.RelationId == relationId)
            .OrderBy(x => x.LeaveStockPlan.Id)
            .ProjectToType<LeaveStockPlanDto>()
            .ToListAsync(cancellationToken);
    }
}
