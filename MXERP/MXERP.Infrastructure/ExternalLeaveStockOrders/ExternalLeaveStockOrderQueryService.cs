using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.AuditLogs.Queries;
using MXERP.Application.ExternalLeaveStockOrders.Queries;
using MXERP.Application.Views;
using MXERP.Domain.ExternalLeaveStockOrders;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.ExternalLeaveStockOrders;

/// <summary>
/// 外部出库单查询服务
/// </summary>
/// <remarks>
/// 与 Java 侧 ExternalLeaveStockOrderQueryServiceImpl + ExternalLeaveStockOrderQueryMapper.xml 对齐:
/// 主表与门店/公司/销售产品/产品/供应商由 <see cref="ExternalLeaveStockOrderView"/> 的标量列带出;
/// 工序跟踪与审计日志仍按单据批量回填。
/// </remarks>
[ScopedService]
public sealed class ExternalLeaveStockOrderQueryService : IExternalLeaveStockOrderQueryService
{
    private readonly MXERPReadOnlyDbContext _context;
    private readonly IAuditLogQueryService _auditLogQueryService;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    /// <param name="auditLogQueryService">审计日志查询服务</param>
    public ExternalLeaveStockOrderQueryService(MXERPReadOnlyDbContext context, IAuditLogQueryService auditLogQueryService)
    {
        _context = context;
        _auditLogQueryService = auditLogQueryService;
    }

    /// <inheritdoc />
    public async Task<ExternalLeaveStockOrderDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        ExternalLeaveStockOrderDto? dto = await _context.ExternalLeaveStockOrderView
            .Where(x => x.Id == id)
            .ProjectToType<ExternalLeaveStockOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is not null)
        {
            await FillDetailsAsync([dto], cancellationToken);
        }

        return dto;
    }

    /// <inheritdoc />
    public async Task<List<ExternalLeaveStockOrderDto>> GetListAsync(CancellationToken cancellationToken = default)
    {
        List<ExternalLeaveStockOrderDto> list = await _context.ExternalLeaveStockOrderView
            .ProjectToType<ExternalLeaveStockOrderDto>()
            .ToListAsync(cancellationToken);

        await FillDetailsAsync(list, cancellationToken);
        return list;
    }

    /// <inheritdoc />
    public async Task<List<ExternalLeaveStockOrderDto>> GetListByIdsAsync(List<long>? ids, CancellationToken cancellationToken = default)
    {
        List<long> idList = ids?.Distinct().ToList() ?? [];
        if (idList.Count == 0)
        {
            return [];
        }

        List<ExternalLeaveStockOrderDto> list = await _context.ExternalLeaveStockOrderView
            .Where(x => idList.Contains(x.Id))
            .OrderBy(x => x.CreationTime)
            .ThenBy(x => x.Number)
            .ProjectToType<ExternalLeaveStockOrderDto>()
            .ToListAsync(cancellationToken);

        await FillDetailsAsync(list, cancellationToken);
        return list;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<ExternalLeaveStockOrderDto>> GetPageAsync(GetPageExternalLeaveStockOrdersQuery query, CancellationToken cancellationToken = default)
    {
        IQueryable<ExternalLeaveStockOrderView> queryable = _context.ExternalLeaveStockOrderView;

        queryable = queryable
            .WhereIf(!string.IsNullOrWhiteSpace(query.ProductType), x => x.ProductType == query.ProductType)
            .WhereIf(!string.IsNullOrWhiteSpace(query.Number), x => x.Number.Contains(query.Number!))
            .WhereIf(!string.IsNullOrWhiteSpace(query.CustomerOrderNumber), x => x.CustomerOrderNumber.Contains(query.CustomerOrderNumber!))
            .WhereIf(!string.IsNullOrWhiteSpace(query.CustomerPONumber), x => x.CustomerPONumber != null && x.CustomerPONumber.Contains(query.CustomerPONumber!))
            .WhereIf(query.StoreId is not null, x => x.StoreId == query.StoreId!.Value)
            .WhereIf(query.CompanyId is not null, x => x.CompanyId == query.CompanyId!.Value)
            .WhereIf(!string.IsNullOrWhiteSpace(query.SalesSpuCode), x => x.SalesSpuCode == query.SalesSpuCode)
            .WhereIf(query.SpuId is not null, x => x.SpuId == query.SpuId!.Value)
            .WhereIf(query.OrderOnStart is not null, x => x.OrderOn >= query.OrderOnStart)
            .WhereIf(query.OrderOnEnd is not null, x => x.OrderOn <= query.OrderOnEnd)
            .WhereIf(query.DeliveryOnStart is not null, x => x.DeliveryOn >= query.DeliveryOnStart)
            .WhereIf(query.DeliveryOnEnd is not null, x => x.DeliveryOn <= query.DeliveryOnEnd)
            .WhereIf(!string.IsNullOrWhiteSpace(query.CreatedByName), x => x.Creator.Contains(query.CreatedByName!))
            .WhereIf(query.CreatedOnStart is not null, x => x.CreationTime >= query.CreatedOnStart)
            .WhereIf(query.CreatedOnEnd is not null, x => x.CreationTime <= query.CreatedOnEnd)
            .WhereIf(query.FinishedTimeStart is not null, x => x.FinishedTime >= query.FinishedTimeStart)
            .WhereIf(query.FinishedTimeEnd is not null, x => x.FinishedTime <= query.FinishedTimeEnd);

        // 状态: 传了就等值过滤, 没传默认排除已取消(与 Java 一致)
        queryable = queryable
            .WhereIf(!string.IsNullOrWhiteSpace(query.Status), x => x.Status == query.Status)
            .WhereIf(string.IsNullOrWhiteSpace(query.Status), x => x.Status != nameof(ExternalLeaveStockOrderStatusEnum.Canceled));

        // 未录入工序: 跟踪里不存在该工序
        queryable = queryable.WhereIf(query.NoInputWorkStepId is not null, order => !_context.ExternalLeaveStockOrderTracking.Any(tracking =>
tracking.ExternalLeaveStockOrderId == order.Id && tracking.WorkStepId == query.NoInputWorkStepId.GetValueOrDefault()));

        // 已录入工序: 跟踪里存在该工序
        queryable = queryable.WhereIf(query.InputWorkStepId is not null, order => _context.ExternalLeaveStockOrderTracking.Any(tracking =>
tracking.ExternalLeaveStockOrderId == order.Id && tracking.WorkStepId == query.InputWorkStepId.GetValueOrDefault()));

        int totalCount = await queryable.CountAsync(cancellationToken);

        List<ExternalLeaveStockOrderDto> list = await queryable
            .OrderByDescending(x => x.CreationTime)
            .ThenBy(x => x.IsPrinted)
            .PageBy(query)
            .ProjectToType<ExternalLeaveStockOrderDto>()
            .ToListAsync(cancellationToken);

        await FillDetailsAsync(list, cancellationToken);
        return new PagedResultDto<ExternalLeaveStockOrderDto>(totalCount, list);
    }

    /// <summary>
    /// 批量回填工序跟踪和审计日志
    /// </summary>
    /// <param name="list">外部出库单列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    private async Task FillDetailsAsync(List<ExternalLeaveStockOrderDto> list, CancellationToken cancellationToken)
    {
        if (list.Count == 0)
        {
            return;
        }

        List<long> ids = list.Select(x => x.Id).ToList();

        List<ExternalLeaveStockOrderTrackingDto> trackings = await _context.ExternalLeaveStockOrderTrackingView
            .Where(x => ids.Contains(x.ExternalLeaveStockOrderTracking.ExternalLeaveStockOrderId))
            .OrderBy(x => x.ExternalLeaveStockOrderTracking.CreationTime)
            .ThenBy(x => x.ExternalLeaveStockOrderTracking.Id)
            .ProjectToType<ExternalLeaveStockOrderTrackingDto>()
            .ToListAsync(cancellationToken);

        ILookup<long, ExternalLeaveStockOrderTrackingDto> trackingLookup = trackings.ToLookup(x => x.ExternalLeaveStockOrderId);

        foreach (ExternalLeaveStockOrderDto dto in list)
        {
            dto.ExternalLeaveStockOrderTrackings = trackingLookup[dto.Id].ToList();
            dto.AuditLogs = await _auditLogQueryService.GetListByAggregateAsync(nameof(ExternalLeaveStockOrder), dto.Id, cancellationToken);
        }
    }
}
