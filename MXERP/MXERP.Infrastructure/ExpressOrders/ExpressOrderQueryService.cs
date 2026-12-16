using Mapster;
using Microsoft.EntityFrameworkCore;
using MXERP.Application.ExpressOrders.Queries;
using MXERP.Application.Summarys;
using MXERP.Domain.ExpressOrders;
using Snow.Application.Dtos;
using Snow.DependencyInjection;
using Snow.Domain.Repositories;
using MXERP.Infrastructure.EFCore;

namespace MXERP.Infrastructure.ExpressOrders;

/// <summary>
/// 快递单查询服务
/// </summary>
/// <remarks>
/// 对应 Java 侧 ExpressOrderQueryServiceImpl + ExpressOrderQueryMapper.xml。
/// 详情/按单号查询带出快递单项(Java 用嵌套 select), 分页不返回子项。
/// Java 的 XML 手写 IsDeleted = 0, C# 由全局软删过滤器负责。
/// </remarks>
[ScopedService]
public sealed class ExpressOrderQueryService : IExpressOrderQueryService
{
    private readonly MXERPReadOnlyDbContext _context;

    /// <summary>
    /// 构造器
    /// </summary>
    public ExpressOrderQueryService(MXERPReadOnlyDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<ExpressOrderDto?> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await _context.ExpressOrder
            .Where(x => x.Id == id)
            .ProjectToType<ExpressOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ExpressOrderDto?> GetByNumberAsync(string number, CancellationToken cancellationToken = default)
    {
        return await _context.ExpressOrder
            .Where(x => x.Number == number)
            .ProjectToType<ExpressOrderDto>()
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<ExpressOrderDto>> GetPageAsync(GetPageExpressOrdersQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        IQueryable<ExpressOrder> queryable = _context.ExpressOrder
            .WhereIf(!query.Number.IsNullOrWhiteSpace(), x => x.Number.Contains(query.Number!))
            .WhereIf(!query.CustomerCode.IsNullOrWhiteSpace(), x => x.CustomerCode.Contains(query.CustomerCode!));

        int totalCount = await queryable.CountAsync(cancellationToken);

        List<ExpressOrderDto> items = await queryable
            .OrderByDescending(x => x.CreationTime)
            .ThenByDescending(x => x.Id)
            .PageBy(query)
            .ProjectToType<ExpressOrderDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<ExpressOrderDto>(totalCount, items);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<ExpressOrderItemQueryDto>> GetPageItemsAsync(GetPageExpressOrderItemsQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        // 过滤条件与 Java 侧 Mapper 一一对应 —— number/customerCode 走快递单, 其余走快递单项
        IQueryable<ExpressOrderItemSummary> queryable = _context.ExpressOrderItemSummary
            .Where(x => x.ExpressOrderItem != null)
            .WhereIf(!query.Number.IsNullOrWhiteSpace(), x => x.ExpressOrder.Number.Contains(query.Number!))
            .WhereIf(!query.CustomerCode.IsNullOrWhiteSpace(), x => x.ExpressOrder.CustomerCode.Contains(query.CustomerCode!))
            .WhereIf(!query.Grid.IsNullOrWhiteSpace(), x => x.ExpressOrderItem!.Grid.Contains(query.Grid!))
            .WhereIf(!query.OrderNumber.IsNullOrWhiteSpace(), x => x.ExpressOrderItem!.OrderNumber.Contains(query.OrderNumber!))
            .WhereIf(!query.CustomerPONumber.IsNullOrWhiteSpace(), x => x.ExpressOrderItem!.CustomerPONumber.Contains(query.CustomerPONumber!))
            .WhereIf(!query.LensName.IsNullOrWhiteSpace(), x => x.ExpressOrderItem!.LensName.Contains(query.LensName!));

        // 总数要在分页之前取
        int totalCount = await queryable.CountAsync(cancellationToken);

        // 排序与 Java 侧一致: ORDER BY eo.CreationTime DESC
        List<ExpressOrderItemQueryDto> list = await queryable
            .OrderByDescending(x => x.ExpressOrder.CreationTime)
            .PageBy(query)
            .ProjectToType<ExpressOrderItemQueryDto>()
            .ToListAsync(cancellationToken);

        return new PagedResultDto<ExpressOrderItemQueryDto>(totalCount, list);
    }

    /// <inheritdoc />
    public async Task<List<string>> GetNumbersByCustomerPONumberAsync(string customerPONumber, CancellationToken cancellationToken = default)
    {
        return await _context.ExpressOrder
            .Where(order => order.ExpressOrderItems.Any(item => item.CustomerPONumber == customerPONumber))
            .Select(order => order.Number)
            .Distinct()
            .OrderBy(number => number)
            .ToListAsync(cancellationToken);
    }
}
