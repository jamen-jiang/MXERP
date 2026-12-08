using Microsoft.EntityFrameworkCore;
using MXERP.Application.Routings.Queries;
using MXERP.Domain.SalesSpus;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.Routings;

/// <summary>
/// 按(销售产品, 产品)解析路线工序的查询服务
/// </summary>
/// <remarks>
/// 对应 Java RoutingSalesSpuQueryServiceImpl + SalesSpuRoutingQueryMapper.xml。
/// 唯一索引 UX_SalesSpuRouting_SalesSpuId_SpuId 保证未删除记录里每个 (SalesSpuId, SpuId) 只有一条。
/// </remarks>
[ScopedService]
public sealed class RoutingSalesSpuQueryService : IRoutingSalesSpuQueryService
{
    private readonly MXERPReadOnlyDbContext _context;
    private readonly IRoutingQueryService _routingQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="routingQueryService">路线查询服务</param>
    /// <param name="context">只读数据库上下文</param>
    public RoutingSalesSpuQueryService(
        MXERPReadOnlyDbContext context,
        IRoutingQueryService routingQueryService)
    {
        _context = context;
        _routingQueryService = routingQueryService;
    }

    /// <inheritdoc />
    public async Task<List<RoutingStepDto>> GetRoutingStepsBySalesSpuIdAndSpuIdAsync(long salesSpuId, long spuId, CancellationToken cancellationToken = default)
    {
        long? routingId = await GetRoutingIdBySalesSpuIdAndSpuIdAsync(salesSpuId, spuId, cancellationToken);
        if (routingId is null)
        {
            return [];
        }

        return await _routingQueryService.GetStepsByRoutingIdAsync(routingId.Value, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<long?> GetRoutingIdBySalesSpuIdAndSpuIdAsync(long salesSpuId, long spuId, CancellationToken cancellationToken = default)
    {
        return await _context.SalesSpuRouting
            .AsNoTracking()
            .Where(x => x.SalesSpuId == salesSpuId && x.SpuId == spuId)
            .OrderByDescending(x => x.Id)
            .Select(x => (long?)x.RoutingId)
            .FirstOrDefaultAsync(cancellationToken);
    }
}