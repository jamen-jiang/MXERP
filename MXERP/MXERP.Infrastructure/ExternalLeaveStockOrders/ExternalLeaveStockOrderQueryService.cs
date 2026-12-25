using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.AuditLogs.Queries;
using MXERP.Application.ExternalLeaveStockOrders.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.ExternalLeaveStockOrders;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;

namespace MXERP.Infrastructure.ExternalLeaveStockOrders;

/// <summary>
/// 外部出库单查询服务
/// </summary>
/// <remarks>
/// 与 Java 侧 ExternalLeaveStockOrderQueryServiceImpl + ExternalLeaveStockOrderQueryMapper.xml 对齐:
/// 主表与门店/公司/销售产品/产品/供应商由 <see cref="ExternalLeaveStockOrderSummary"/> 的标量列带出;
/// 工序跟踪与审计日志仍按单据批量回填。
/// </remarks>
[ScopedService]
public sealed class ExternalLeaveStockOrderQueryService : IExternalLeaveStockOrderQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="context">只读数据库上下文</param>
    /// <param name="auditLogQueryService">审计日志查询服务</param>
    public ExternalLeaveStockOrderQueryService(
        MXERPReadOnlyDbContext context,
        IAuditLogQueryService auditLogQueryService
    )
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<ExternalLeaveStockOrderDto?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default
    )
    {
        ExternalLeaveStockOrderDto? dto = await _context
            .ExternalLeaveStockOrderSummary.Where(x => x.ExternalLeaveStockOrder.Id == id)
            .ProjectToType<ExternalLeaveStockOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);

        return dto;
    }

    /// <inheritdoc />
    public async Task<List<ExternalLeaveStockOrderDto>> GetListAsync(
        CancellationToken cancellationToken = default
    )
    {
        List<ExternalLeaveStockOrderDto> list = await _context
            .ExternalLeaveStockOrderSummary.ProjectToType<ExternalLeaveStockOrderDto>()
            .ToListAsync(cancellationToken);
        return list;
    }

    /// <inheritdoc />
    public async Task<List<ExternalLeaveStockOrderDto>> GetListByIdsAsync(
        List<long>? ids,
        CancellationToken cancellationToken = default
    )
    {
        List<long> idList = ids?.Distinct().ToList() ?? [];
        if (idList.Count == 0)
        {
            return [];
        }

        List<ExternalLeaveStockOrderDto> list = await _context
            .ExternalLeaveStockOrderSummary.Where(x =>
                idList.Contains(x.ExternalLeaveStockOrder.Id)
            )
            .OrderBy(x => x.ExternalLeaveStockOrder.CreationTime)
            .ThenBy(x => x.ExternalLeaveStockOrder.Number)
            .ProjectToType<ExternalLeaveStockOrderDto>()
            .ToListAsync(cancellationToken);
        return list;
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<ExternalLeaveStockOrderDto>> GetPageAsync(
        GetPageExternalLeaveStockOrdersQuery query,
        CancellationToken cancellationToken = default
    )
    {
        var queryable = _context
            .ExternalLeaveStockOrderSummary.WhereIf(
                !query.ProductType.IsNullOrWhiteSpace(),
                x => x.ExternalLeaveStockOrder.ProductType == query.ProductType
            )
            .WhereIf(
                !query.Number.IsNullOrWhiteSpace(),
                x => x.ExternalLeaveStockOrder.Number.Contains(query.Number!)
            )
            .WhereIf(
                !query.CustomerOrderNumber.IsNullOrWhiteSpace(),
                x =>
                    x.ExternalLeaveStockOrder.CustomerOrderNumber.Contains(
                        query.CustomerOrderNumber!
                    )
            )
            .WhereIf(
                !query.CustomerPONumber.IsNullOrWhiteSpace(),
                x =>
                    x.ExternalLeaveStockOrder.CustomerPONumber != null
                    && x.ExternalLeaveStockOrder.CustomerPONumber.Contains(query.CustomerPONumber!)
            )
            .WhereIf(
                query.StoreId is not null,
                x => x.ExternalLeaveStockOrder.StoreId == query.StoreId!.Value
            )
            .WhereIf(
                query.CustomerGroupId is not null,
                x => x.ExternalLeaveStockOrder.CustomerGroupId == query.CustomerGroupId!.Value
            )
            .WhereIf(
                !query.SalesSpuCode.IsNullOrWhiteSpace(),
                x => x.ExternalLeaveStockOrder.SalesSpuCode == query.SalesSpuCode
            )
            .WhereIf(
                query.SpuId is not null,
                x => x.ExternalLeaveStockOrder.SpuId == query.SpuId!.Value
            )
            .WhereIf(
                query.OrderOnStart is not null,
                x => x.ExternalLeaveStockOrder.OrderOn >= query.OrderOnStart
            )
            .WhereIf(
                query.OrderOnEnd is not null,
                x => x.ExternalLeaveStockOrder.OrderOn <= query.OrderOnEnd
            )
            .WhereIf(
                query.DeliveryOnStart is not null,
                x => x.ExternalLeaveStockOrder.DeliveryOn >= query.DeliveryOnStart
            )
            .WhereIf(
                query.DeliveryOnEnd is not null,
                x => x.ExternalLeaveStockOrder.DeliveryOn <= query.DeliveryOnEnd
            )
            .WhereIf(
                !query.Creator.IsNullOrWhiteSpace(),
                x => x.ExternalLeaveStockOrder.Creator.Contains(query.Creator!)
            )
            .WhereIf(
                query.CreationTimeStart is not null,
                x => x.ExternalLeaveStockOrder.CreationTime >= query.CreationTimeStart
            )
            .WhereIf(
                query.CreationTimeEnd is not null,
                x => x.ExternalLeaveStockOrder.CreationTime <= query.CreationTimeEnd
            )
            .WhereIf(
                query.FinishedTimeStart is not null,
                x => x.ExternalLeaveStockOrder.FinishedTime >= query.FinishedTimeStart
            )
            .WhereIf(
                query.FinishedTimeEnd is not null,
                x => x.ExternalLeaveStockOrder.FinishedTime <= query.FinishedTimeEnd
            )
            // 状态: 传了就等值过滤, 没传默认排除已取消(与 Java 一致)
            .WhereIf(
                !query.Status.IsNullOrWhiteSpace(),
                x => x.ExternalLeaveStockOrder.Status == query.Status
            )
            .WhereIf(
                query.Status.IsNullOrWhiteSpace(),
                x =>
                    x.ExternalLeaveStockOrder.Status
                    != nameof(ExternalLeaveStockOrderStatusEnum.Canceled)
            )
            // 未录入工序: 跟踪里不存在该工序
            .WhereIf(
                query.NoInputWorkStepId is not null,
                order =>
                    !_context.ExternalLeaveStockOrderTracking.Any(tracking =>
                        tracking.ExternalLeaveStockOrderId == order.ExternalLeaveStockOrder.Id
                        && tracking.WorkStepId == query.NoInputWorkStepId.GetValueOrDefault()
                    )
            )
            // 已录入工序: 跟踪里存在该工序
            .WhereIf(
                query.InputWorkStepId is not null,
                order =>
                    _context.ExternalLeaveStockOrderTracking.Any(tracking =>
                        tracking.ExternalLeaveStockOrderId == order.ExternalLeaveStockOrder.Id
                        && tracking.WorkStepId == query.InputWorkStepId.GetValueOrDefault()
                    )
            );

        int totalCount = await queryable.CountAsync(cancellationToken);

        List<ExternalLeaveStockOrderDto> list = await queryable
            .OrderByDescending(x => x.ExternalLeaveStockOrder.CreationTime)
            .ThenBy(x => x.ExternalLeaveStockOrder.IsPrinted)
            .PageBy(query)
            .ProjectToType<ExternalLeaveStockOrderDto>()
            .ToListAsync(cancellationToken);
        return new PagedResultDto<ExternalLeaveStockOrderDto>(totalCount, list);
    }
}
