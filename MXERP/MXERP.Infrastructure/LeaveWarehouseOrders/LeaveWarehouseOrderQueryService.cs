using System.Globalization;
using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.AuditLogs.Queries;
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

namespace MXERP.Infrastructure.LeaveWarehouseOrders;

/// <summary>
/// 出仓单查询服务
/// </summary>
/// <remarks>
/// 与 Java 侧 LeaveWarehouseOrderQueryServiceImpl + LeaveWarehouseOrderQueryMapper.xml 对齐:
/// 出仓单项的关联类型/关联号来自出库批次, 币种来自公司 -> 币种, 均在查询侧连接得到。
/// </remarks>
[ScopedService]
public sealed class LeaveWarehouseOrderQueryService : ILeaveWarehouseOrderQueryService
{
    private readonly MXERPReadOnlyDbContext _context;
    private readonly IAuditLogQueryService _auditLogQueryService;

    /// <summary>
    /// 分页查询不返回明细集合, 使用独立的 Mapster 配置忽略明细与审计日志。
    /// </summary>
    private readonly TypeAdapterConfig _pageMapsterConfig = TypeAdapterConfig.GlobalSettings.Fork(
        fork =>
        {
            fork.ForType<LeaveWarehouseOrderSummary, LeaveWarehouseOrderDto>()
                .Ignore(dest => dest.LeaveWarehouseOrderItems)
                .Ignore(dest => dest.AuditLogs);
        }
    );

    /// <summary>
    /// 构造器
    /// </summary>
    /// <param name="auditLogQueryService">审计日志查询服务</param>
    /// <param name="context">只读数据库上下文</param>
    public LeaveWarehouseOrderQueryService(
        MXERPReadOnlyDbContext context,
        IAuditLogQueryService auditLogQueryService
    )
    {
        _context = context;
        _auditLogQueryService = auditLogQueryService;
    }

    /// <summary>
    /// 按Id获取出仓单(含明细)
    /// </summary>
    /// <param name="id">出仓单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出仓单</returns>
    public async Task<LeaveWarehouseOrderDto?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default
    )
    {
        LeaveWarehouseOrderDto? dto = await _context
            .LeaveWarehouseOrderSummary.Where(x => x.LeaveWarehouseOrder.Id == id)
            .ProjectToType<LeaveWarehouseOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);
        return dto;
    }

    /// <summary>
    /// 按Id列表获取出仓单(含明细)
    /// </summary>
    /// <param name="ids">出仓单Id列表</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出仓单列表</returns>
    public async Task<List<LeaveWarehouseOrderDto>> GetListByIdsAsync(
        IEnumerable<long> ids,
        CancellationToken cancellationToken = default
    )
    {
        List<long> idList = ids.Distinct().ToList();
        if (idList.Count == 0)
        {
            return [];
        }
        List<LeaveWarehouseOrderDto> list = await _context
            .LeaveWarehouseOrderSummary.Where(x => idList.Contains(x.LeaveWarehouseOrder.Id))
            .OrderByDescending(x => x.LeaveWarehouseOrder.CreationTime)
            .ProjectToType<LeaveWarehouseOrderDto>()
            .ToListAsync(cancellationToken);
        return list;
    }

    /// <summary>
    /// 获取出仓单项列表
    /// </summary>
    /// <param name="id">出仓单Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>出仓单项列表</returns>
    public async Task<List<LeaveWarehouseOrderItemDto>> GetItemListAsync(
        long id,
        CancellationToken cancellationToken = default
    )
    {
        return await _context
            .LeaveWarehouseOrderItemSummary.Where(x =>
                x.LeaveWarehouseOrderItem.LeaveWarehouseOrderId == id
            )
            .OrderBy(x => x.LeaveWarehouseOrderItem.Id)
            .ProjectToType<LeaveWarehouseOrderItemDto>()
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// 分页查询出仓单
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    public async Task<PagedResultDto<LeaveWarehouseOrderDto>> GetPageAsync(
        GetPageLeaveWarehouseOrdersQuery query,
        CancellationToken cancellationToken = default
    )
    {
        var queryable = _context
            .LeaveWarehouseOrderSummary.WhereIf(
                !query.ProductType.IsNullOrWhiteSpace(),
                x => x.LeaveWarehouseOrder.ProductType == query.ProductType
            )
            .WhereIf(
                !query.Type.IsNullOrWhiteSpace(),
                x => x.LeaveWarehouseOrder.Type == query.Type
            )
            .WhereIf(
                !query.Number.IsNullOrWhiteSpace(),
                x => x.LeaveWarehouseOrder.Number.Contains(query.Number!)
            )
            .WhereIf(
                query.CustomerGroupId is not null,
                x =>
                    x.LeaveWarehouseOrder.CustomerGroupId
                    == query.CustomerGroupId.GetValueOrDefault()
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
            )
            .WhereIf(
                !query.LeaveStockBatchNumber.IsNullOrWhiteSpace(),
                x =>
                    x.LeaveWarehouseOrderItemSummarys.Any(item =>
                        item.LeaveWarehouseOrderItem.LeaveStockBatchNumber.Contains(
                            query.LeaveStockBatchNumber!
                        )
                    )
            )
            .WhereIf(
                !query.RelationType.IsNullOrWhiteSpace(),
                x =>
                    x.LeaveWarehouseOrderItemSummarys.Any(item =>
                        item.LeaveStockBatch != null
                        && item.LeaveStockBatch.RelationType == query.RelationType!
                    )
            )
            .WhereIf(
                !query.RelationNumber.IsNullOrWhiteSpace(),
                x =>
                    x.LeaveWarehouseOrderItemSummarys.Any(item =>
                        item.LeaveStockBatch != null
                        && item.LeaveStockBatch.RelationNumber != null
                        && item.LeaveStockBatch.RelationNumber.Contains(query.RelationNumber!)
                    )
            )
            .WhereIf(
                !query.RelationCustomerOrderNumber.IsNullOrWhiteSpace(),
                x =>
                    x.LeaveWarehouseOrderItemSummarys.Any(item =>
                        item.LeaveStockBatch != null
                        && item.LeaveStockBatch.RelationCustomerOrderNumber != null
                        && item.LeaveStockBatch.RelationCustomerOrderNumber.Contains(
                            query.RelationCustomerOrderNumber!
                        )
                    )
            )
            .WhereIf(
                !query.RelationCustomerPONumber.IsNullOrWhiteSpace(),
                x =>
                    x.LeaveWarehouseOrderItemSummarys.Any(item =>
                        item.LeaveStockBatch != null
                        && item.LeaveStockBatch.RelationCustomerPONumber != null
                        && item.LeaveStockBatch.RelationCustomerPONumber.Contains(
                            query.RelationCustomerPONumber!
                        )
                    )
            );

        int totalCount = await queryable.CountAsync(cancellationToken);
        List<LeaveWarehouseOrderDto> list = await queryable
            .OrderByDescending(x => x.LeaveWarehouseOrder.CreationTime)
            .PageBy(query)
            .ProjectToType<LeaveWarehouseOrderDto>(_pageMapsterConfig)
            .ToListAsync(cancellationToken);
        return new PagedResultDto<LeaveWarehouseOrderDto>(totalCount, list);
    }

    /// <summary>
    /// 构建对账单
    /// </summary>
    /// <param name="month">月份(yyyy-MM)</param>
    /// <param name="customerGroupId">客户组Id</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>对账单; 无数据返回 null</returns>
    public async Task<StatementBillDto?> BuildStatementBillAsync(
        string month,
        long customerGroupId,
        CancellationToken cancellationToken = default
    )
    {
        if (
            month.IsNullOrWhiteSpace()
            || !DateTime.TryParseExact(
                month,
                "yyyy-MM",
                null,
                DateTimeStyles.None,
                out DateTime monthStart
            )
        )
        {
            throw new UserFriendlyException($"月份{month}格式不正确!");
        }
        DateTime monthEnd = monthStart.AddMonths(1);

        List<LeaveWarehouseOrder> orders = await _context
            .LeaveWarehouseOrder.Where(x =>
                x.CustomerGroupId == customerGroupId
                && x.CreationTime >= monthStart
                && x.CreationTime < monthEnd
            )
            .ToListAsync(cancellationToken);
        if (orders.Count == 0)
        {
            return null;
        }

        IQueryable<CustomerGroup> customerGroupQueryable = _context.CustomerGroup;
        CustomerGroup? customerGroup = await customerGroupQueryable
            .Where(x => x.Id == customerGroupId)
            .FirstOrDefaultAsync(cancellationToken);

        var bill = new StatementBillDto()
        {
            Id = orders.Min(x => x.Id),
            CustomerGroupId = customerGroupId,
            CustomerGroupCode = customerGroup is null ? string.Empty : customerGroup.Code,
            CustomerGroupName = customerGroup is null ? string.Empty : customerGroup.Name,
            CustomerGroupAddress = customerGroup is null ? null : customerGroup.Address,
            CustomerGroupPayMode = customerGroup is null ? null : customerGroup.PayMode,
            Qty = orders.Sum(x => x.Qty),
            Money = orders.Sum(x => x.Money),
            CreationTime = orders.Max(x => x.CreationTime),
        };

        List<long> orderIds = orders.Select(x => x.Id).ToList();
        List<StatementItemBillDto> statementItems = await _context
            .LeaveWarehouseOrderItemExpandedSummary.Where(x =>
                orderIds.Contains(x.LeaveWarehouseOrder.Id)
            )
            .OrderBy(x => x.LeaveWarehouseOrder.Number)
            .ThenBy(x => x.LeaveWarehouseOrderItem.Id)
            .ProjectToType<StatementItemBillDto>()
            .ToListAsync(cancellationToken);

        bill.StatementItems = statementItems;
        return bill;
    }

    /// <summary>
    /// 分页查询出仓单项
    /// </summary>
    /// <param name="query">查询条件</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>分页结果</returns>
    public async Task<PagedResultDto<LeaveWarehouseOrderItemExpandedDto>> GetPageItemsAsync(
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
