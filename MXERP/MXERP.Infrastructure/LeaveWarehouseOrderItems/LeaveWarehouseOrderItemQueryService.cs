using System.Globalization;
using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.AuditLogs.Queries;
using MXERP.Application.LeaveWarehouseOrderItems.Queries;
using MXERP.Application.LeaveWarehouseOrders.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.Companies;
using MXERP.Domain.Currencies;
using MXERP.Domain.CustomerGroups;
using MXERP.Domain.LeaveStockBatches;
using MXERP.Domain.LeaveWarehouseOrders;
using MXERP.Domain.SalesSpus;
using MXERP.Domain.Spus;
using MXERP.Infrastructure.EFCore;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Exceptions;

namespace MXERP.Infrastructure.LeaveWarehouseOrderItems;

/// <summary>
/// 出仓单项查询服务。
/// </summary>
[ScopedService]
public sealed class LeaveWarehouseOrderItemQueryService(MXERPReadOnlyDbContext context)
    : ILeaveWarehouseOrderItemQueryService
{
    private readonly MXERPReadOnlyDbContext _context = context;

    /// <summary>
    /// 分页查询出仓单项
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    public async Task<PagedResultDto<LeaveWarehouseOrderItemExpandedDto>> GetPageAsync(
        GetPageLeaveWarehouseOrderItemsQuery query,
        CancellationToken cancellationToken = default
    )
    {
        var queryable = _context
            .LeaveWarehouseOrderItemExpandedSummary.WhereIf(
                !query.ProductType.IsNullOrWhiteSpace(),
                x => x.LeaveWarehouseOrder.ProductType == query.ProductType!
            )
            .WhereIf(
                !query.Number.IsNullOrWhiteSpace(),
                x => x.LeaveWarehouseOrder.Number.Contains(query.Number!)
            )
            .WhereIf(
                !query.Type.IsNullOrWhiteSpace(),
                x => x.LeaveWarehouseOrder.Type == query.Type!
            )
            .WhereIf(
                query.CustomerGroupId is not null,
                x =>
                    x.LeaveWarehouseOrder.CustomerGroupId
                    == query.CustomerGroupId.GetValueOrDefault()
            )
            .WhereIf(
                !query.LeaveStockBatchNumber.IsNullOrWhiteSpace(),
                x =>
                    x.LeaveWarehouseOrderItem.LeaveStockBatchNumber.Contains(
                        query.LeaveStockBatchNumber!
                    )
            )
            .WhereIf(
                query.WarehouseId is not null,
                x =>
                    x.LeaveWarehouseOrderItem.WarehouseId
                    == query.WarehouseId.GetValueOrDefault()
            )
            .WhereIf(
                !query.RelationType.IsNullOrWhiteSpace(),
                x =>
                    x.LeaveStockBatch != null
                    && x.LeaveStockBatch.RelationType == query.RelationType!
            )
            .WhereIf(
                !query.RelationNumber.IsNullOrWhiteSpace(),
                x =>
                    x.LeaveStockBatch != null
                    && x.LeaveStockBatch.RelationNumber != null
                    && x.LeaveStockBatch.RelationNumber.Contains(query.RelationNumber!)
            )
            .WhereIf(
                !query.RelationCustomerOrderNumber.IsNullOrWhiteSpace(),
                x =>
                    x.LeaveStockBatch != null
                    && x.LeaveStockBatch.RelationCustomerOrderNumber != null
                    && x.LeaveStockBatch.RelationCustomerOrderNumber.Contains(
                        query.RelationCustomerOrderNumber!
                    )
            )
            .WhereIf(
                !query.RelationCustomerPONumber.IsNullOrWhiteSpace(),
                x =>
                    x.LeaveStockBatch != null
                    && x.LeaveStockBatch.RelationCustomerPONumber != null
                    && x.LeaveStockBatch.RelationCustomerPONumber.Contains(
                        query.RelationCustomerPONumber!
                    )
            )
            .WhereIf(
                !query.Creator.IsNullOrWhiteSpace(),
                x => x.LeaveWarehouseOrder.Creator.Contains(query.Creator!)
            )
            .WhereIf(
                query.CreationTimeStart is not null,
                x =>
                    x.LeaveWarehouseOrder.CreationTime
                    >= query.CreationTimeStart.GetValueOrDefault()
            )
            .WhereIf(
                query.CreationTimeEnd is not null,
                x => x.LeaveWarehouseOrder.CreationTime <= query.CreationTimeEnd.GetValueOrDefault()
            )
            .WhereIf(
                query.IsPrinted is not null,
                x => x.LeaveWarehouseOrder.IsPrinted == query.IsPrinted.GetValueOrDefault()
            );

        int totalCount = await queryable.CountAsync(cancellationToken);
        List<LeaveWarehouseOrderItemExpandedDto> list = await queryable
            .OrderByDescending(x => x.LeaveWarehouseOrder.CreationTime)
            .ThenBy(x => x.LeaveWarehouseOrderItem.Id)
            .PageBy(query)
            .ProjectToType<LeaveWarehouseOrderItemExpandedDto>()
            .ToListAsync(cancellationToken);
        return new PagedResultDto<LeaveWarehouseOrderItemExpandedDto>(totalCount, list);
    }
}
