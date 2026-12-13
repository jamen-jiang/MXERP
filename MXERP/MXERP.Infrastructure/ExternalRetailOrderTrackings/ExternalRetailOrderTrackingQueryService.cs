using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.ExternalRetailOrderTrackings.Queries;
using MXERP.Application.Views;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.ExternalRetailOrderTrackings;

/// <summary>
/// 外部散镜订单跟踪查询服务
/// </summary>
/// <remarks>
/// 对应 Java 侧 ExternalRetailOrderTrackingQueryMapper.xml: 出部门/入部门各 LEFT JOIN 一次
/// Department, 再 LEFT JOIN RetailOrderWorkStep 与 Employee。关联字段由
/// <see cref="ExternalRetailOrderTrackingSummary"/> 带出, 这里直接查询视图并 ProjectToType。
/// </remarks>
[ScopedService]
public sealed class ExternalRetailOrderTrackingQueryService : IExternalRetailOrderTrackingQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    public ExternalRetailOrderTrackingQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<ExternalRetailOrderTrackingDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.ExternalRetailOrderTrackingSummary
            .Where(x => x.ExternalRetailOrderTracking.Id == id)
            .ProjectToType<ExternalRetailOrderTrackingDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<ExternalRetailOrderTrackingDto>> GetPageAsync(GetPageExternalRetailOrderTrackingsQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<ExternalRetailOrderTrackingSummary> queryable = _context.ExternalRetailOrderTrackingSummary;

        queryable = queryable
            .WhereIf(!query.ExternalRetailOrderNumber.IsNullOrWhiteSpace(), x => x.ExternalRetailOrderTracking.ExternalRetailOrderNumber.Contains(query.ExternalRetailOrderNumber!))
            .WhereIf(query.EmployeeId.HasValue, x => x.ExternalRetailOrderTracking.EmployeeId == query.EmployeeId)
            .WhereIf(query.OutDepartmentId.HasValue, x => x.ExternalRetailOrderTracking.OutDepartmentId == query.OutDepartmentId)
            .WhereIf(query.InDepartmentId.HasValue, x => x.ExternalRetailOrderTracking.InDepartmentId == query.InDepartmentId)
            .WhereIf(query.WorkStepId.HasValue, x => x.ExternalRetailOrderTracking.WorkStepId == query.WorkStepId)
            .WhereIf(!query.Reason.IsNullOrWhiteSpace(), x => x.ExternalRetailOrderTracking.Reason == query.Reason)
            .WhereIf(query.CreationTimeStart.HasValue, x => x.ExternalRetailOrderTracking.CreationTime >= query.CreationTimeStart)
            .WhereIf(query.CreationTimeEnd.HasValue, x => x.ExternalRetailOrderTracking.CreationTime <= query.CreationTimeEnd);

        int totalCount = await queryable.CountAsync(cancellationToken);

        List<ExternalRetailOrderTrackingDto> list = await queryable
            .OrderByDescending(x => x.ExternalRetailOrderTracking.CreationTime)
            .PageBy(query)
            .ProjectToType<ExternalRetailOrderTrackingDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<ExternalRetailOrderTrackingDto>(totalCount, list);
    }

    /// <inheritdoc />
    public async Task<List<ExternalRetailOrderTrackingDto>> GetLastDateListAsync(CancellationToken cancellationToken = default)
    {
        // 每个订单号只取创建时间最新的一条: 排除"存在同订单号且创建时间更晚"的记录,
        // 等价 Java 的 ROW_NUMBER() OVER (PARTITION BY ExternalRetailOrderNumber ORDER BY CreationTime DESC) = 1
        IQueryable<ExternalRetailOrderTrackingSummary> latest = _context.ExternalRetailOrderTrackingSummary.Where(x =>
            !_context.ExternalRetailOrderTracking.Any(y => y.ExternalRetailOrderNumber == x.ExternalRetailOrderTracking.ExternalRetailOrderNumber && y.CreationTime > x.ExternalRetailOrderTracking.CreationTime));

        return await latest
            .OrderByDescending(x => x.ExternalRetailOrderTracking.CreationTime)
            .ProjectToType<ExternalRetailOrderTrackingDto>()
            .ToListAsync(cancellationToken);
    }
}
